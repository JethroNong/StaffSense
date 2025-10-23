using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class LeaveBalance
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public int LeaveType { get; set; }

    public decimal TotalAllocated { get; set; }

    public decimal Used { get; set; }

    public decimal Pending { get; set; }

    public decimal Remaining { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public virtual Employee Employee { get; set; } = null!;
}
