using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class LeaveRequest
{
    public Guid Id { get; set; }

    public string TenantId { get; set; } = null!;

    public int EmployeeId { get; set; }

    public int LeaveType { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public string Notes { get; set; } = null!;

    public DateTime SubmittedAtUtc { get; set; }

    public decimal RequestedDays { get; set; }

    public decimal RemainingBalance { get; set; }

    public bool IsAutoApproved { get; set; }

    public bool RequiresManagerReview { get; set; }

    public string Decision { get; set; } = null!;

    public string Rationale { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string? ManagerDecision { get; set; }

    public string? ManagerNotes { get; set; }

    public DateTime? ResolvedAtUtc { get; set; }

    public decimal CapacityThreshold { get; set; }

    public decimal CalculatedCapacityPercent { get; set; }

    public string? DebugPayload { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual ICollection<LeaveRequestAlert> LeaveRequestAlerts { get; set; } = new List<LeaveRequestAlert>();

    public virtual ICollection<LeaveRequestAuditTrail> LeaveRequestAuditTrails { get; set; } = new List<LeaveRequestAuditTrail>();

    public virtual ICollection<LeaveRequestScenario> LeaveRequestScenarios { get; set; } = new List<LeaveRequestScenario>();

    public virtual ICollection<TeamCalendarEntry> TeamCalendarEntries { get; set; } = new List<TeamCalendarEntry>();
}
