using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using StaffSense.Web.Models;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Leave;

public class IndexModel : PageModel
{
    private readonly ILeaveRequestEvaluator _evaluator;
    private readonly IDemoUserContext _userContext;

    public IndexModel(ILeaveRequestEvaluator evaluator, IDemoUserContext userContext)
    {
        _evaluator = evaluator;
        _userContext = userContext;
    }

    [TempData]
    public string? AccessMessage { get; set; }

    public DemoUser? CurrentUser { get; private set; }

    public bool IsManagerOrAdmin => CurrentUser?.IsAdmin == true || CurrentUser?.IsManager == true;

    public bool IsEmployeeOnly => CurrentUser?.IsEmployee == true && !IsManagerOrAdmin;

    public bool ShowAdvancedControls => IsManagerOrAdmin;

    [BindProperty]
    public LeaveRequestForm Form { get; set; } = new();

    [BindProperty]
    public ScenarioOptions Scenario { get; set; } = new();

    [BindProperty]
    public string CustomAlert { get; set; } = string.Empty;

    [BindProperty]
    public bool EnableDebugPayload { get; set; }

    [BindProperty]
    public decimal CapacityThreshold { get; set; } = 75;

    [BindProperty]
    public bool EnableParallelScenario { get; set; }

    [BindProperty]
    public ScenarioOptions ParallelScenario { get; set; } = new();

    [BindProperty]
    public string ParallelCustomAlert { get; set; } = string.Empty;

    [BindProperty]
    public decimal ParallelCapacityThreshold { get; set; } = 70;

    public IReadOnlyCollection<EmployeeProfileSnapshot> Employees { get; private set; } = Array.Empty<EmployeeProfileSnapshot>();

    public IReadOnlyCollection<LeaveBalanceSummary> Balances { get; private set; } = Array.Empty<LeaveBalanceSummary>();

    public IReadOnlyCollection<LeaveCalendarEvent> TeamCalendar { get; private set; } = Array.Empty<LeaveCalendarEvent>();

    public IReadOnlyCollection<LeaveRequestRecord> Requests { get; private set; } = Array.Empty<LeaveRequestRecord>();

    public LeaveEvaluationResult? Evaluation { get; private set; }

    public LeaveEvaluationResult? ParallelEvaluation { get; private set; }

    public bool Submitted { get; private set; }

    public IEnumerable<SelectListItem> EmployeeOptions => Employees
        .Select(e => new SelectListItem($"{e.EmployeeName} ({e.EmployeeId})", e.EmployeeId, e.EmployeeId.Equals(Form.EmployeeId, StringComparison.OrdinalIgnoreCase)));

    public IActionResult OnGet(string? employeeId = null)
    {
        if (!EnsureLoggedIn(out var redirect))
        {
            return redirect!;
        }

        LoadEmployees();
        InitializeForm(employeeId);
        LoadReferenceData(Form.EmployeeId);
        ApplyRoleConstraints();
        Requests = _evaluator.GetRequests();
        Evaluation = null;
        ParallelEvaluation = null;
        Submitted = false;
        return Page();
    }

    public IActionResult OnPostEvaluate()
    {
        if (!EnsureLoggedIn(out var redirect))
        {
            return redirect!;
        }

        LoadEmployees();
        SyncEmployeeName();

        if (!ModelState.IsValid)
        {
            LoadReferenceData(Form.EmployeeId);
            ApplyRoleConstraints();
            Requests = _evaluator.GetRequests();
            return Page();
        }

        Scenario ??= new ScenarioOptions();
        Scenario.ManualAlerts = string.IsNullOrWhiteSpace(CustomAlert)
            ? Array.Empty<string>()
            : new[] { CustomAlert.Trim() };
        Scenario.OverrideCapacityPercent = CapacityThreshold;

        ApplyRoleConstraints();

        var options = new RuleEngineOptions(
            PersistResult: true,
            OverrideCapacityThreshold: CapacityThreshold,
            EnablePayloadDump: EnableDebugPayload,
            EnableParallelScenario: EnableParallelScenario);

        ParallelEvaluation = null;
        ScenarioOptions? effectiveParallelScenario = null;

        if (EnableParallelScenario)
        {
            ParallelScenario ??= new ScenarioOptions();
            ParallelScenario.ManualAlerts = string.IsNullOrWhiteSpace(ParallelCustomAlert)
                ? Array.Empty<string>()
                : new[] { ParallelCustomAlert.Trim() };
            ParallelScenario.OverrideCapacityPercent = ParallelCapacityThreshold;
            ParallelScenario.OverrideRemainingBalance ??= Scenario.OverrideRemainingBalance;
            effectiveParallelScenario = ParallelScenario;
        }

        Evaluation = _evaluator.Evaluate(Form.ToInput(), Scenario, options, out var parallel, effectiveParallelScenario);
        ParallelEvaluation = parallel;

        Submitted = true;
        LoadReferenceData(Form.EmployeeId);
        ApplyRoleConstraints();
        Requests = _evaluator.GetRequests();
        return Page();
    }

    public IActionResult OnPostEvidence(Guid requestId)
    {
        if (!EnsureLoggedIn(out var redirect))
        {
            return redirect!;
        }

        var request = _evaluator.GetRequests().FirstOrDefault(r => r.Id == requestId);
        if (request is null)
        {
            return RedirectToPage();
        }

        var builder = new StringBuilder();
        builder.AppendLine($"Evidence Pack for {request.Input.EmployeeName} ({request.Input.EmployeeId})");
        builder.AppendLine(new string('-', 60));
        builder.AppendLine($"Requested: {request.Input.StartDate:yyyy-MM-dd} to {request.Input.EndDate:yyyy-MM-dd} ({request.Evaluation.RequestedDays} business day(s))");
        builder.AppendLine($"Leave type: {request.Input.LeaveType}");
        builder.AppendLine($"Decision: {request.Status}");
        builder.AppendLine($"Rationale: {request.Evaluation.Rationale}");
        builder.AppendLine();
        builder.AppendLine("Scenario Controls:");
        builder.AppendLine($"  Remaining override: {(request.Scenario.OverrideRemainingBalance?.ToString() ?? "Dataset default")}");
        builder.AppendLine($"  Capacity threshold: {request.Evaluation.CapacityThreshold}");
        builder.AppendLine($"  Max auto-approval days: {request.Scenario.MaxAutoApprovalDays}");
        builder.AppendLine($"  Force manager review: {request.Scenario.ForceManagerReview}");
        builder.AppendLine($"  Simulate capacity conflict: {request.Scenario.SimulateCapacityConflict}");
        builder.AppendLine();
        builder.AppendLine("Rule Engine Alerts:");
        foreach (var alert in request.Evaluation.Alerts)
        {
            builder.AppendLine($"  - {alert}");
        }
        builder.AppendLine();
        builder.AppendLine("Audit Trail:");
        foreach (var entry in request.AuditTrail ?? Array.Empty<AuditEntry>())
        {
            builder.AppendLine($"  [{entry.TimestampUtc:yyyy-MM-dd HH:mm:ss} UTC] {entry.Source}: {entry.Action} - {entry.Details}");
        }

        var bytes = Encoding.UTF8.GetBytes(builder.ToString());
        var fileName = $"evidence-pack-{request.Id}.txt";
        return File(bytes, "text/plain", fileName);
    }

    private bool EnsureLoggedIn(out IActionResult? redirect)
    {
        CurrentUser = _userContext.GetCurrentUser();
        if (CurrentUser is null)
        {
            redirect = RedirectToPage("/Login/Index", new { returnUrl = Url.Page("/Leave/Index") });
            return false;
        }

        redirect = null;
        return true;
    }

    private void LoadEmployees()
    {
        Employees = _evaluator.GetEmployees();
    }

    private void InitializeForm(string? employeeId)
    {
        if (!Employees.Any())
        {
            return;
        }

        var selected = !string.IsNullOrWhiteSpace(employeeId)
            ? Employees.FirstOrDefault(e => e.EmployeeId.Equals(employeeId, StringComparison.OrdinalIgnoreCase))
            : Employees.First();

        selected ??= Employees.First();

        Form.EmployeeId = selected.EmployeeId;
        Form.EmployeeName = selected.EmployeeName;

        Scenario ??= new ScenarioOptions();
        ParallelScenario ??= new ScenarioOptions();
    }

    private void LoadReferenceData(string employeeId)
    {
        Balances = _evaluator.GetLeaveBalances(employeeId);
        TeamCalendar = _evaluator.GetTeamCalendar(employeeId);
    }

    private void SyncEmployeeName()
    {
        var profile = Employees.FirstOrDefault(e => e.EmployeeId.Equals(Form.EmployeeId, StringComparison.OrdinalIgnoreCase));
        if (profile is not null)
        {
            Form.EmployeeName = profile.EmployeeName;
        }
    }

    private void ApplyRoleConstraints()
    {
        Scenario ??= new ScenarioOptions();
        if (Scenario.MaxAutoApprovalDays <= 0)
        {
            Scenario.MaxAutoApprovalDays = 5;
        }

        ParallelScenario ??= new ScenarioOptions();
        if (ParallelScenario.MaxAutoApprovalDays <= 0)
        {
            ParallelScenario.MaxAutoApprovalDays = Scenario.MaxAutoApprovalDays;
        }

        if (IsEmployeeOnly)
        {
            CustomAlert = string.Empty;
            Scenario.ManualAlerts = Array.Empty<string>();
            Scenario.OverrideRemainingBalance = null;
            Scenario.SimulateCapacityConflict = false;
            Scenario.OverrideCapacityPercent = CapacityThreshold;
            EnableDebugPayload = false;
            EnableParallelScenario = false;
            CapacityThreshold = 75;
            ParallelCapacityThreshold = CapacityThreshold;
            ParallelCustomAlert = string.Empty;
            ParallelScenario = new ScenarioOptions
            {
                MaxAutoApprovalDays = Scenario.MaxAutoApprovalDays,
                OverrideRemainingBalance = null,
                SimulateCapacityConflict = false,
                ForceManagerReview = Scenario.ForceManagerReview,
                OverrideCapacityPercent = CapacityThreshold
            };
        }
    }
}
