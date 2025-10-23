using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class TeamCalendarEntry
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public int LeaveType { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public string DisplayName { get; set; } = null!;

    public Guid? LeaveRequestId { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual LeaveRequest? LeaveRequest { get; set; }
}
