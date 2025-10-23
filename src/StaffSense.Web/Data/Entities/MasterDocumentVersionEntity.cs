using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class MasterDocumentVersionEntity
{
    public int Id { get; set; }

    [Required]
    public int MasterDocumentId { get; set; }

    public MasterDocumentEntity MasterDocument { get; set; } = null!;

    [Required]
    [MaxLength(16)]
    public string VersionLabel { get; set; } = "v1.0";

    [MaxLength(32)]
    public string Stage { get; set; } = "Draft";

    [MaxLength(32)]
    public string Status { get; set; } = "Uploaded";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateOnly? EffectiveDate { get; set; } = null;

    public DateOnly? NextReviewDate { get; set; } = null;

    public int? SupersedesVersionId { get; set; } = null;

    public MasterDocumentVersionEntity? SupersedesVersion { get; set; } = null;

    public ICollection<MasterDocumentVersionEntity> SupersededBy { get; set; } = new List<MasterDocumentVersionEntity>();

    [MaxLength(512)]
    public string? ReasonForChange { get; set; } = null;

    [MaxLength(128)]
    public string UploadedBy { get; set; } = string.Empty;

    public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(260)]
    public string StoredFileName { get; set; } = string.Empty;

    [MaxLength(260)]
    public string OriginalFileName { get; set; } = string.Empty;

    [MaxLength(128)]
    public string ContentType { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; } = 0;

    [MaxLength(128)]
    public string FileChecksum { get; set; } = string.Empty;

    [MaxLength(512)]
    public string? SourceLocation { get; set; } = null;

    [MaxLength(512)]
    public string? OcrTextLocation { get; set; } = null;

    public bool TrainingRequired { get; set; } = false;

    [MaxLength(512)]
    public string TrainingCurriculumJson { get; set; } = "[]";

    [MaxLength(512)]
    public string? ChangeSummary { get; set; } = null;

    [MaxLength(1024)]
    public string DiffSummaryJson { get; set; } = "[]";

    [MaxLength(256)]
    public string? ReviewerSummary { get; set; } = null;

    public DateTime? ReviewCompletedAtUtc { get; set; } = null;

    [MaxLength(256)]
    public string? ApprovedBySummary { get; set; } = null;

    public DateTime? ApprovedAtUtc { get; set; } = null;

    public bool ControlledCopyGenerated { get; set; } = false;

    public DateTime? ControlledCopyGeneratedAtUtc { get; set; } = null;

    public ICollection<MasterDocumentQualityChecklistEntity> QualityChecklist { get; set; } = new List<MasterDocumentQualityChecklistEntity>();

    public ICollection<MasterDocumentAuditEntryEntity> AuditTrail { get; set; } = new List<MasterDocumentAuditEntryEntity>();

    public ICollection<MasterDocumentTaskEntity> Tasks { get; set; } = new List<MasterDocumentTaskEntity>();

    public ICollection<MasterDocumentApprovalRecordEntity> Approvals { get; set; } = new List<MasterDocumentApprovalRecordEntity>();

    public MasterDocumentConformanceReportEntity? ConformanceReport { get; set; } = null;

    public ICollection<MasterDocumentFileEntity> Files { get; set; } = new List<MasterDocumentFileEntity>();

    public ICollection<MasterDocumentRelevanceLinkEntity> RelevanceLinks { get; set; } = new List<MasterDocumentRelevanceLinkEntity>();
}
