using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class JobRole
{
    public int Id { get; set; }

    public string TenantId { get; set; } = null!;

    public string RoleId { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Department { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string RiskTier { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public virtual ICollection<JobRoleComplianceRequirement> JobRoleComplianceRequirements { get; set; } = new List<JobRoleComplianceRequirement>();
}
