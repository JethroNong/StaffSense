using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class JobRoleComplianceRequirement
{
    public int Id { get; set; }

    public int JobRoleId { get; set; }

    public string Document { get; set; } = null!;

    public string Category { get; set; } = null!;

    public int Importance { get; set; }

    public string Notes { get; set; } = null!;

    public int ReminderLeadDays { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public virtual JobRole JobRole { get; set; } = null!;
}
