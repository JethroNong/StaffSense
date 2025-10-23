using StaffSense.Web.Services;

namespace StaffSense.Web.Models;

public sealed class ScenarioOptions
{
    public decimal? OverrideRemainingBalance { get; set; }

    public bool SimulateCapacityConflict { get; set; }

    public bool ForceManagerReview { get; set; }

    public decimal MaxAutoApprovalDays { get; set; } = 5;

    public decimal? OverrideCapacityPercent { get; set; }

    public string[] ManualAlerts { get; set; } = Array.Empty<string>();
}

public sealed record LeaveRequestRecord(
    Guid Id,
    LeaveRequestInput Input,
    LeaveEvaluationResult Evaluation,
    DateTime SubmittedAtUtc,
    ScenarioOptions Scenario,
    RuleEngineOptions Options,
    string Status,
    string? ManagerDecision,
    string? ManagerNotes,
    DateTime? ResolvedAtUtc,
    LeaveEvaluationResult? ParallelEvaluation = null,
    ScenarioOptions? ParallelScenario = null,
    IReadOnlyCollection<AuditEntry>? AuditTrail = null
);
