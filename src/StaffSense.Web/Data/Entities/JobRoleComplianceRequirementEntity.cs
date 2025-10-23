using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class JobRoleComplianceRequirementEntity
{
    public int Id { get; set; }

    [Required]
    public int JobRoleId { get; set; }

    public JobRoleEntity JobRole { get; set; } = null!;

    [Required]
    [MaxLength(128)]
    public string Document { get; set; } = string.Empty;

    [MaxLength(64)]
    public string Category { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Importance { get; set; } = 1;

    [MaxLength(256)]
    public string Notes { get; set; } = string.Empty;

    public int ReminderLeadDays { get; set; } = 30;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
