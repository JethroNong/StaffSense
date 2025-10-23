using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class JobRoleEntity
{
    public int Id { get; set; }

    [Required]
    [MaxLength(64)]
    public string TenantId { get; set; } = string.Empty;

    [Required]
    [MaxLength(64)]
    public string RoleId { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(128)]
    public string Department { get; set; } = string.Empty;

    [MaxLength(256)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(64)]
    public string RiskTier { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<JobRoleComplianceRequirementEntity> Requirements { get; set; }
        = new List<JobRoleComplianceRequirementEntity>();

    public ICollection<EmployeeEntity> Employees { get; set; }
        = new List<EmployeeEntity>();
}
