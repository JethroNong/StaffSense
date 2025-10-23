using StaffSense.Web.Models;

namespace StaffSense.Web.Services;

public sealed record RuleEngineOptions(
    bool PersistResult = true,
    decimal? OverrideCapacityThreshold = null,
    bool EnablePayloadDump = false,
    bool EnableParallelScenario = false
);

public interface ILeaveRequestEvaluator
{
    IReadOnlyCollection<EmployeeProfileSnapshot> GetEmployees();
    IReadOnlyCollection<LeaveBalanceSummary> GetLeaveBalances(string employeeId);
    IReadOnlyCollection<LeaveCalendarEvent> GetTeamCalendar(string employeeId);
    LeaveEvaluationResult Evaluate(LeaveRequestInput input, ScenarioOptions scenario, RuleEngineOptions? options, out LeaveEvaluationResult? parallelEvaluation, ScenarioOptions? parallelScenario = null);
    IReadOnlyCollection<LeaveRequestRecord> GetRequests();
    void RecordManagerDecision(Guid requestId, string decision, string? notes = null);
}
