using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class MasterDocumentFileEntity
{
    public int Id { get; set; }

    [Required]
    public int MasterDocumentVersionId { get; set; }

    public MasterDocumentVersionEntity MasterDocumentVersion { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    public string StorageProvider { get; set; } = "Local";

    [Required]
    [MaxLength(512)]
    public string StorageKey { get; set; } = string.Empty;

    [MaxLength(128)]
    public string MimeType { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; } = 0;

    public int? PageCount { get; set; } = null;

    public bool IsOcrAble { get; set; } = false;

    [MaxLength(64)]
    public string VirusScanStatus { get; set; } = "Pending";

    [MaxLength(128)]
    public string Checksum { get; set; } = string.Empty;

    [MaxLength(512)]
    public string? Notes { get; set; } = null;
}
