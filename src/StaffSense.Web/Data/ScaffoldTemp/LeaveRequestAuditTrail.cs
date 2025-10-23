using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class LeaveRequestAuditTrail
{
    public int Id { get; set; }

    public Guid LeaveRequestId { get; set; }

    public DateTime TimestampUtc { get; set; }

    public string Source { get; set; } = null!;

    public string Action { get; set; } = null!;

    public string Details { get; set; } = null!;

    public virtual LeaveRequest LeaveRequest { get; set; } = null!;
}
