using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class MasterDocumentTemplateEntity
{
    public int Id { get; set; }

    [Required]
    [MaxLength(64)]
    public string TenantId { get; set; } = string.Empty;

    [Required]
    [MaxLength(64)]
    public string TemplateKey { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(64)]
    public string DocumentType { get; set; } = string.Empty;

    [MaxLength(256)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(16)]
    public string VersionLabel { get; set; } = "v1.0";

    [MaxLength(64)]
    public string LifecycleStage { get; set; } = "Approved";

    [MaxLength(128)]
    public string StorageProvider { get; set; } = string.Empty;

    [MaxLength(260)]
    public string StorageKey { get; set; } = string.Empty;

    [MaxLength(128)]
    public string ContentType { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }

    [MaxLength(128)]
    public string Hash { get; set; } = string.Empty;

    public bool RequiresApproval { get; set; }

    public bool Locked { get; set; }

    [MaxLength(512)]
    public string TagsJson { get; set; } = "[]";

    [MaxLength(1024)]
    public string MetadataJson { get; set; } = "{}";

    [MaxLength(128)]
    public string CreatedBy { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(128)]
    public string UpdatedBy { get; set; } = string.Empty;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
