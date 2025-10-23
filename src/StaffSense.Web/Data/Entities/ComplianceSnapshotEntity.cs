using System.ComponentModel.DataAnnotations;
using StaffSense.Web.Models;

namespace StaffSense.Web.Data.Entities;

public class ComplianceSnapshotEntity
{
    public int Id { get; set; }

    [Required]
    public int EmployeeId { get; set; }

    public EmployeeEntity Employee { get; set; } = null!;

    [Required]
    [MaxLength(128)]
    public string Document { get; set; } = string.Empty;

    [MaxLength(64)]
    public string Category { get; set; } = string.Empty;

    [MaxLength(128)]
    public string IssuedBy { get; set; } = string.Empty;

    public DateOnly? IssuedDate { get; set; }

    [MaxLength(64)]
    public string ReferenceNumber { get; set; } = string.Empty;

    public int Importance { get; set; }

    public ComplianceStatus Status { get; set; } = ComplianceStatus.Valid;

    public DateOnly? ExpiryDate { get; set; }

    [MaxLength(256)]
    public string Notes { get; set; } = string.Empty;

    [MaxLength(260)]
    public string StoredFileName { get; set; } = string.Empty;

    [MaxLength(32)]
    public string StorageProvider { get; set; } = ComplianceDocumentProviders.Local;

    [MaxLength(128)]
    public string DocumentChecksum { get; set; } = string.Empty;

    [MaxLength(260)]
    public string OriginalFileName { get; set; } = string.Empty;

    [MaxLength(128)]
    public string ContentType { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }

    public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime CapturedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? LastRemindedAtUtc { get; set; }
}
