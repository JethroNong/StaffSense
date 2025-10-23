using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using StaffSense.Web.Data;
using StaffSense.Web.Data.Entities;
using StaffSense.Web.Models;

namespace StaffSense.Web.Services;

public sealed class DemoLeaveRequestEvaluator : ILeaveRequestEvaluator
{
    private const string DefaultTenantId = "demo";

    private readonly IDemoDataProvider _dataProvider;
    private readonly StaffSenseDbContext _dbContext;

    public DemoLeaveRequestEvaluator(IDemoDataProvider dataProvider, StaffSenseDbContext dbContext)
    {
        _dataProvider = dataProvider;
        _dbContext = dbContext;
    }

    public IReadOnlyCollection<EmployeeProfileSnapshot> GetEmployees()
        => _dataProvider.GetSnapshot().Employees;

    public IReadOnlyCollection<LeaveBalanceSummary> GetLeaveBalances(string employeeId)
    {
        var snapshot = _dataProvider.GetSnapshot();
        return snapshot.Employees.FirstOrDefault(e => e.EmployeeId.Equals(employeeId, StringComparison.OrdinalIgnoreCase))?.Balances
               ?? Array.Empty<LeaveBalanceSummary>();
    }

    public IReadOnlyCollection<LeaveCalendarEvent> GetTeamCalendar(string employeeId)
    {
        var snapshot = _dataProvider.GetSnapshot();
        return snapshot.Employees.FirstOrDefault(e => e.EmployeeId.Equals(employeeId, StringComparison.OrdinalIgnoreCase))?.TeamCalendar
               ?? Array.Empty<LeaveCalendarEvent>();
    }

    public IReadOnlyCollection<LeaveRequestRecord> GetRequests()
    {
        var requests = _dbContext.LeaveRequests
            .AsNoTracking()
            .Include(r => r.Employee)
            .Include(r => r.Alerts)
            .Include(r => r.AuditTrail)
            .Include(r => r.Scenarios)
            .OrderByDescending(r => r.SubmittedAtUtc)
            .ToArray();

        return requests.Select(MapToRecord).ToArray();
    }

    public LeaveEvaluationResult Evaluate(
        LeaveRequestInput input,
        ScenarioOptions scenario,
        RuleEngineOptions? options,
        out LeaveEvaluationResult? parallelEvaluation,
        ScenarioOptions? parallelScenario)
    {
        options ??= new RuleEngineOptions();
        scenario ??= new ScenarioOptions();

        var employee = _dbContext.Employees
            .Include(e => e.LeaveBalances)
            .FirstOrDefault(e => e.EmployeeId == input.EmployeeId && e.TenantId == DefaultTenantId);

        if (employee is null)
        {
            employee = _dbContext.Employees
                .Include(e => e.LeaveBalances)
                .OrderBy(e => e.EmployeeName)
                .First();

            input = input with
            {
                EmployeeId = employee.EmployeeId,
                EmployeeName = employee.EmployeeName
            };
        }

        var balance = employee.LeaveBalances.FirstOrDefault(b => b.LeaveType == input.LeaveType)
                      ?? new LeaveBalanceEntity { LeaveType = input.LeaveType };

        var requestedDays = CalculateBusinessDays(input.StartDate, input.EndDate);
        var alerts = new List<string>();

        if (requestedDays <= 0)
        {
            alerts.Add("End date must be on or after the start date.");
        }

        var overrideRemaining = scenario.OverrideRemainingBalance ?? balance.Remaining;
        var remainingAfterRequest = overrideRemaining - requestedDays;
        if (remainingAfterRequest < 0)
        {
            alerts.Add("Insufficient balance for the selected leave type.");
        }

        var maxAutoApprovalDays = scenario.MaxAutoApprovalDays > 0 ? scenario.MaxAutoApprovalDays : 5;
        if (requestedDays > maxAutoApprovalDays)
        {
            alerts.Add($"Requests longer than {maxAutoApprovalDays} business day(s) require manager review.");
        }

        if (scenario.ForceManagerReview)
        {
            alerts.Add("Manual escalation triggered by demo toggle.");
        }

        if (scenario.ManualAlerts?.Length > 0)
        {
            alerts.AddRange(scenario.ManualAlerts.Where(a => !string.IsNullOrWhiteSpace(a))!);
        }

        var capacityThreshold = scenario.OverrideCapacityPercent ?? options.OverrideCapacityThreshold ?? 75m;
        var calculatedCapacity = scenario.SimulateCapacityConflict
            ? Math.Max(0, capacityThreshold - 25m)
            : Math.Min(100, capacityThreshold + 8m);

        if (calculatedCapacity < capacityThreshold)
        {
            alerts.Add($"Capacity would fall to {calculatedCapacity:0.#}% (threshold {capacityThreshold:0.#}%).");
        }

        var requiresReview = alerts.Any();

        var debugObject = new
        {
            Input = input,
            Scenario = scenario,
            RequestedDays = requestedDays,
            Balances = new
            {
                RemainingBefore = balance.Remaining,
                RemainingOverride = overrideRemaining,
                RemainingAfter = Math.Max(0, remainingAfterRequest)
            },
            Capacity = new
            {
                Threshold = capacityThreshold,
                Calculated = calculatedCapacity,
                ConflictSimulated = scenario.SimulateCapacityConflict
            },
            Alerts = alerts
        };

        var debugPayload = options.EnablePayloadDump
            ? JsonSerializer.Serialize(debugObject, new JsonSerializerOptions { WriteIndented = true })
            : null;

        var primaryEvaluation = new LeaveEvaluationResult(
            IsAutoApproved: !requiresReview,
            Decision: requiresReview ? "Pending manager review" : "Auto-approved",
            Rationale: requiresReview ? string.Join(" \u2022 ", alerts) : "All automated checks passed.",
            RequestedDays: requestedDays,
            RemainingBalance: Math.Max(0, remainingAfterRequest),
            RequiresManagerReview: requiresReview,
            Alerts: alerts.Distinct(StringComparer.OrdinalIgnoreCase).ToArray(),
            CapacityThreshold: capacityThreshold,
            CalculatedCapacityPercent: calculatedCapacity,
            DebugPayload: debugPayload);

        parallelEvaluation = null;
        if (options.EnableParallelScenario && parallelScenario is not null)
        {
            var comparisonScenario = new ScenarioOptions
            {
                OverrideRemainingBalance = parallelScenario.OverrideRemainingBalance,
                SimulateCapacityConflict = parallelScenario.SimulateCapacityConflict,
                ForceManagerReview = parallelScenario.ForceManagerReview,
                MaxAutoApprovalDays = parallelScenario.MaxAutoApprovalDays,
                OverrideCapacityPercent = parallelScenario.OverrideCapacityPercent,
                ManualAlerts = parallelScenario.ManualAlerts?.Where(a => !string.IsNullOrWhiteSpace(a)).ToArray() ?? Array.Empty<string>()
            };

            parallelEvaluation = Evaluate(
                input,
                comparisonScenario,
                options with { PersistResult = false, EnablePayloadDump = false, EnableParallelScenario = false },
                out _,
                null);
        }

        if (options.PersistResult)
        {
            StoreRequest(input, scenario, primaryEvaluation, options, parallelScenario, parallelEvaluation, debugObject, employee);
        }

        return primaryEvaluation;
    }

    public void RecordManagerDecision(Guid requestId, string decision, string? notes = null)
    {
        var request = _dbContext.LeaveRequests
            .Include(r => r.AuditTrail)
            .FirstOrDefault(r => r.Id == requestId);

        if (request is null)
        {
            return;
        }

        var now = DateTime.UtcNow;
        request.Status = decision;
        request.ManagerDecision = decision;
        request.ManagerNotes = notes;
        request.ResolvedAtUtc = now;

        request.AuditTrail.Add(new LeaveRequestAuditEntryEntity
        {
            TimestampUtc = now,
            Source = "Manager",
            Action = decision,
            Details = string.IsNullOrWhiteSpace(notes) ? "-" : notes
        });

        _dbContext.SaveChanges();
    }

    private void StoreRequest(
        LeaveRequestInput input,
        ScenarioOptions scenario,
        LeaveEvaluationResult evaluation,
        RuleEngineOptions options,
        ScenarioOptions? parallelScenario,
        LeaveEvaluationResult? parallelEvaluation,
        object debugObject,
        EmployeeEntity employee)
    {
        var requestEntity = new LeaveRequestEntity
        {
            Id = Guid.NewGuid(),
            TenantId = DefaultTenantId,
            EmployeeId = employee.Id,
            LeaveType = input.LeaveType,
            StartDate = input.StartDate,
            EndDate = input.EndDate,
            Notes = input.Notes ?? string.Empty,
            SubmittedAtUtc = DateTime.UtcNow,
            RequestedDays = evaluation.RequestedDays,
            RemainingBalance = evaluation.RemainingBalance,
            IsAutoApproved = evaluation.IsAutoApproved,
            RequiresManagerReview = evaluation.RequiresManagerReview,
            Decision = evaluation.Decision,
            Rationale = evaluation.Rationale,
            Status = evaluation.IsAutoApproved ? "Auto-approved" : "Pending manager review",
            ManagerDecision = evaluation.IsAutoApproved ? "System auto-approved" : null,
            ManagerNotes = null,
            ResolvedAtUtc = evaluation.IsAutoApproved ? DateTime.UtcNow : null,
            CapacityThreshold = evaluation.CapacityThreshold,
            CalculatedCapacityPercent = evaluation.CalculatedCapacityPercent,
            DebugPayload = evaluation.DebugPayload
        };

        requestEntity.AuditTrail.Add(new LeaveRequestAuditEntryEntity
        {
            TimestampUtc = DateTime.UtcNow,
            Source = "Rule Engine",
            Action = evaluation.IsAutoApproved ? "Auto-approved" : "Requires review",
            Details = evaluation.Rationale
        });

        if (parallelEvaluation is not null)
        {
            requestEntity.AuditTrail.Add(new LeaveRequestAuditEntryEntity
            {
                TimestampUtc = DateTime.UtcNow,
                Source = "Rule Engine",
                Action = "Parallel scenario evaluated",
                Details = parallelEvaluation.Rationale
            });
        }

        if (options.EnablePayloadDump)
        {
            requestEntity.AuditTrail.Add(new LeaveRequestAuditEntryEntity
            {
                TimestampUtc = DateTime.UtcNow,
                Source = "Rule Engine",
                Action = "Payload snapshot",
                Details = JsonSerializer.Serialize(debugObject)
            });
        }

        foreach (var alert in evaluation.Alerts)
        {
            requestEntity.Alerts.Add(new LeaveRequestAlertEntity
            {
                Channel = LeaveRequestAlertChannel.Primary,
                Message = alert
            });
        }

        if (parallelEvaluation is not null)
        {
            foreach (var alert in parallelEvaluation.Alerts)
            {
                requestEntity.Alerts.Add(new LeaveRequestAlertEntity
                {
                    Channel = LeaveRequestAlertChannel.Parallel,
                    Message = alert
                });
            }
        }

        requestEntity.Scenarios.Add(new LeaveRequestScenarioEntity
        {
            Kind = LeaveRequestScenarioKind.Primary,
            OverrideRemainingBalance = scenario.OverrideRemainingBalance,
            SimulateCapacityConflict = scenario.SimulateCapacityConflict,
            ForceManagerReview = scenario.ForceManagerReview,
            MaxAutoApprovalDays = scenario.MaxAutoApprovalDays,
            OverrideCapacityPercent = scenario.OverrideCapacityPercent,
            ManualAlertsJson = JsonSerializer.Serialize(scenario.ManualAlerts ?? Array.Empty<string>())
        });

        if (parallelScenario is not null)
        {
            requestEntity.Scenarios.Add(new LeaveRequestScenarioEntity
            {
                Kind = LeaveRequestScenarioKind.Parallel,
                OverrideRemainingBalance = parallelScenario.OverrideRemainingBalance,
                SimulateCapacityConflict = parallelScenario.SimulateCapacityConflict,
                ForceManagerReview = parallelScenario.ForceManagerReview,
                MaxAutoApprovalDays = parallelScenario.MaxAutoApprovalDays,
                OverrideCapacityPercent = parallelScenario.OverrideCapacityPercent,
                ManualAlertsJson = JsonSerializer.Serialize(parallelScenario.ManualAlerts ?? Array.Empty<string>())
            });
        }

        _dbContext.LeaveRequests.Add(requestEntity);
        _dbContext.SaveChanges();
    }

    private static LeaveRequestRecord MapToRecord(LeaveRequestEntity entity)
    {
        var input = new LeaveRequestInput
        {
            EmployeeId = entity.Employee.EmployeeId,
            EmployeeName = entity.Employee.EmployeeName,
            LeaveType = entity.LeaveType,
            StartDate = entity.StartDate,
            EndDate = entity.EndDate,
            Notes = entity.Notes
        };

        var evaluation = new LeaveEvaluationResult(
            entity.IsAutoApproved,
            entity.Decision,
            entity.Rationale,
            entity.RequestedDays,
            entity.RemainingBalance,
            entity.RequiresManagerReview,
            entity.Alerts.Where(a => a.Channel == LeaveRequestAlertChannel.Primary).Select(a => a.Message).ToArray(),
            entity.CapacityThreshold,
            entity.CalculatedCapacityPercent,
            entity.DebugPayload);

        var scenarioEntity = entity.Scenarios.FirstOrDefault(s => s.Kind == LeaveRequestScenarioKind.Primary);
        var scenario = scenarioEntity is null
            ? new ScenarioOptions()
            : new ScenarioOptions
            {
                OverrideRemainingBalance = scenarioEntity.OverrideRemainingBalance,
                SimulateCapacityConflict = scenarioEntity.SimulateCapacityConflict,
                ForceManagerReview = scenarioEntity.ForceManagerReview,
                MaxAutoApprovalDays = scenarioEntity.MaxAutoApprovalDays,
                OverrideCapacityPercent = scenarioEntity.OverrideCapacityPercent,
                ManualAlerts = DeserializeAlerts(scenarioEntity.ManualAlertsJson)
            };

        var auditTrail = entity.AuditTrail
            .OrderBy(a => a.TimestampUtc)
            .Select(a => new AuditEntry(a.TimestampUtc, a.Source, a.Action, a.Details))
            .ToArray();

        LeaveEvaluationResult? parallelEvaluation = null;
        ScenarioOptions? parallelScenario = null;

        var parallelScenarioEntity = entity.Scenarios.FirstOrDefault(s => s.Kind == LeaveRequestScenarioKind.Parallel);
        if (parallelScenarioEntity is not null)
        {
            parallelScenario = new ScenarioOptions
            {
                OverrideRemainingBalance = parallelScenarioEntity.OverrideRemainingBalance,
                SimulateCapacityConflict = parallelScenarioEntity.SimulateCapacityConflict,
                ForceManagerReview = parallelScenarioEntity.ForceManagerReview,
                MaxAutoApprovalDays = parallelScenarioEntity.MaxAutoApprovalDays,
                OverrideCapacityPercent = parallelScenarioEntity.OverrideCapacityPercent,
                ManualAlerts = DeserializeAlerts(parallelScenarioEntity.ManualAlertsJson)
            };

            var parallelAlerts = entity.Alerts
                .Where(a => a.Channel == LeaveRequestAlertChannel.Parallel)
                .Select(a => a.Message)
                .ToArray();

            if (parallelAlerts.Length > 0)
            {
                parallelEvaluation = new LeaveEvaluationResult(
                    false,
                    "Parallel scenario",
                    string.Join(" \u2022 ", parallelAlerts),
                    entity.RequestedDays,
                    entity.RemainingBalance,
                    true,
                    parallelAlerts,
                    entity.CapacityThreshold,
                    entity.CalculatedCapacityPercent,
                    null);
            }
        }

        return new LeaveRequestRecord(
            entity.Id,
            input,
            evaluation,
            entity.SubmittedAtUtc,
            scenario,
            new RuleEngineOptions(),
            entity.Status,
            entity.ManagerDecision,
            entity.ManagerNotes,
            entity.ResolvedAtUtc,
            parallelEvaluation,
            parallelScenario,
            auditTrail);
    }

    private static string[] DeserializeAlerts(string? manualAlertsJson)
    {
        if (string.IsNullOrWhiteSpace(manualAlertsJson))
        {
            return Array.Empty<string>();
        }

        try
        {
            return JsonSerializer.Deserialize<string[]>(manualAlertsJson) ?? Array.Empty<string>();
        }
        catch
        {
            return Array.Empty<string>();
        }
    }

    private static decimal CalculateBusinessDays(DateOnly start, DateOnly end)
    {
        if (end < start)
        {
            return 0;
        }

        decimal businessDays = 0;
        for (var date = start; date <= end; date = date.AddDays(1))
        {
            if (date.DayOfWeek is not DayOfWeek.Saturday and not DayOfWeek.Sunday)
            {
                businessDays++;
            }
        }

        return businessDays;
    }
}
