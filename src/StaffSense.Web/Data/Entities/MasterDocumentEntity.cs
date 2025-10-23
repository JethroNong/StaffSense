using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class MasterDocumentEntity
{
    public int Id { get; set; }

    [Required]
    [MaxLength(64)]
    public string TenantId { get; set; } = string.Empty;

    [Required]
    [MaxLength(64)]
    public string DocumentKey { get; set; } = string.Empty;

    [Required]
    [MaxLength(64)]
    public string DocNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(256)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(64)]
    public string Type { get; set; } = "SOP";

    [Required]
    [MaxLength(32)]
    public string Status { get; set; } = "Uploaded";

    [MaxLength(128)]
    public string Owner { get; set; } = string.Empty;

    [MaxLength(128)]
    public string OwnerContact { get; set; } = string.Empty;

    [MaxLength(128)]
    public string Department { get; set; } = string.Empty;

    [MaxLength(256)]
    public string Location { get; set; } = string.Empty;

    public int ReviewCycleMonths { get; set; } = 12;

    public bool TrainingRequired { get; set; } = false;

    [MaxLength(512)]
    public string TagsJson { get; set; } = "[]";

    [MaxLength(2048)]
    public string MetadataJson { get; set; } = "{}";

    [MaxLength(128)]
    public string CreatedBy { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(128)]
    public string UpdatedBy { get; set; } = string.Empty;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateOnly? NextReviewDate { get; set; } = null;

    [MaxLength(128)]
    public string? ArchivedBy { get; set; } = null;

    public DateTime? ArchivedAtUtc { get; set; } = null;

    [MaxLength(256)]
    public string? ArchiveReason { get; set; } = null;

    public int? CurrentVersionId { get; set; } = null;

    public MasterDocumentVersionEntity? CurrentVersion { get; set; } = null;

    public ICollection<MasterDocumentVersionEntity> Versions { get; set; } = new List<MasterDocumentVersionEntity>();

    public ICollection<MasterDocumentReferenceEntity> References { get; set; } = new List<MasterDocumentReferenceEntity>();

    public ICollection<MasterDocumentAuditEntryEntity> AuditTrail { get; set; } = new List<MasterDocumentAuditEntryEntity>();

    public ICollection<MasterDocumentRelevanceLinkEntity> RelevanceLinks { get; set; } = new List<MasterDocumentRelevanceLinkEntity>();

    public ICollection<MasterDocumentTrainingAssignmentEntity> TrainingAssignments { get; set; } = new List<MasterDocumentTrainingAssignmentEntity>();

    public ICollection<MasterDocumentDistributionLogEntity> DistributionLogs { get; set; } = new List<MasterDocumentDistributionLogEntity>();
}
