using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class LeaveRequestAlert
{
    public int Id { get; set; }

    public Guid LeaveRequestId { get; set; }

    public int Channel { get; set; }

    public string Message { get; set; } = null!;

    public virtual LeaveRequest LeaveRequest { get; set; } = null!;
}
