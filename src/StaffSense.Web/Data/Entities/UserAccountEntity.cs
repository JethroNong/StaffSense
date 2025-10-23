using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class UserAccountEntity
{
    public int Id { get; set; }

    [Required]
    [MaxLength(64)]
    public string TenantId { get; set; } = string.Empty;

    [Required]
    [MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(256)]
    public string NormalizedEmail { get; set; } = string.Empty;

    [MaxLength(100)]
    public string DisplayName { get; set; } = string.Empty;

    [MaxLength(64)]
    public string Role { get; set; } = "Employee";

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
        = null;

    public DateTime? LastLoginAtUtc { get; set; }
        = null;
}
