using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class LeaveRequestScenario
{
    public int Id { get; set; }

    public Guid LeaveRequestId { get; set; }

    public int Kind { get; set; }

    public decimal? OverrideRemainingBalance { get; set; }

    public bool SimulateCapacityConflict { get; set; }

    public bool ForceManagerReview { get; set; }

    public decimal MaxAutoApprovalDays { get; set; }

    public decimal? OverrideCapacityPercent { get; set; }

    public string ManualAlertsJson { get; set; } = null!;

    public virtual LeaveRequest LeaveRequest { get; set; } = null!;
}
