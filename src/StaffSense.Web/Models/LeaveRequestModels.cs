namespace StaffSense.Web.Models;

public enum LeaveType
{
    Annual,
    Sick,
    Family,
    Unpaid
}

public sealed record LeaveRequestInput
{
    public string EmployeeId { get; init; } = string.Empty;
    public string EmployeeName { get; init; } = string.Empty;
    public LeaveType LeaveType { get; init; } = LeaveType.Annual;
    public DateOnly StartDate { get; init; }
        = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
    public DateOnly EndDate { get; init; }
        = DateOnly.FromDateTime(DateTime.Today.AddDays(2));
    public string Notes { get; init; } = string.Empty;
}

public sealed record LeaveEvaluationResult(
    bool IsAutoApproved,
    string Decision,
    string Rationale,
    decimal RequestedDays,
    decimal RemainingBalance,
    bool RequiresManagerReview,
    string[] Alerts,
    decimal CapacityThreshold,
    decimal CalculatedCapacityPercent,
    string? DebugPayload
);

public sealed record LeaveBalanceSummary(
    LeaveType LeaveType,
    decimal TotalAllocated,
    decimal Used,
    decimal Pending,
    decimal Remaining
);

public sealed record LeaveCalendarEvent(
    DateOnly StartDate,
    DateOnly EndDate,
    string EmployeeName,
    LeaveType LeaveType
);
