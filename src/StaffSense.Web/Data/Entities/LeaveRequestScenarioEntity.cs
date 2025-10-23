using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public enum LeaveRequestScenarioKind
{
    Primary = 0,
    Parallel = 1
}

public class LeaveRequestScenarioEntity
{
    public int Id { get; set; }

    public Guid LeaveRequestId { get; set; }

    public LeaveRequestEntity LeaveRequest { get; set; } = null!;

    public LeaveRequestScenarioKind Kind { get; set; } = LeaveRequestScenarioKind.Primary;

    public decimal? OverrideRemainingBalance { get; set; }

    public bool SimulateCapacityConflict { get; set; }

    public bool ForceManagerReview { get; set; }

    public decimal MaxAutoApprovalDays { get; set; }

    public decimal? OverrideCapacityPercent { get; set; }

    [MaxLength(1024)]
    public string ManualAlertsJson { get; set; } = "[]";
}
