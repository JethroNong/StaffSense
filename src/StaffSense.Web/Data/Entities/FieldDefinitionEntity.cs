using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class FieldDefinitionEntity
{
    public int Id { get; set; }

    [Required]
    [MaxLength(64)]
    public string TenantId { get; set; } = string.Empty;

    [Required]
    [MaxLength(64)]
    public string Module { get; set; } = string.Empty;

    [Required]
    [MaxLength(64)]
    public string FieldKey { get; set; } = string.Empty;

    [MaxLength(128)]
    public string Label { get; set; } = string.Empty;

    [MaxLength(32)]
    public string DataType { get; set; } = "text";

    public bool IsRequired { get; set; }

    public bool RequiresApproval { get; set; }

    [MaxLength(256)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(512)]
    public string ValidationRulesJson { get; set; } = "{}";

    [MaxLength(128)]
    public string CreatedBy { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<FieldOptionEntity> Options { get; set; } = new List<FieldOptionEntity>();
}
