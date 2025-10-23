using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class MasterDocumentVersion
{
    public int Id { get; set; }

    public int MasterDocumentId { get; set; }

    public string Status { get; set; } = null!;

    public string Stage { get; set; } = null!;

    public string UploadedBy { get; set; } = null!;

    public DateTime UploadedAtUtc { get; set; }

    public string StoredFileName { get; set; } = null!;

    public string OriginalFileName { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public long FileSizeBytes { get; set; }

    public string FileChecksum { get; set; } = null!;

    public string? ChangeSummary { get; set; }

    public DateTime? ApprovedAtUtc { get; set; }

    public string? ApprovedBySummary { get; set; }

    public bool ControlledCopyGenerated { get; set; }

    public DateTime? ControlledCopyGeneratedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public string DiffSummaryJson { get; set; } = null!;

    public DateOnly? EffectiveDate { get; set; }

    public DateOnly? NextReviewDate { get; set; }

    public string? OcrTextLocation { get; set; }

    public string? ReasonForChange { get; set; }

    public DateTime? ReviewCompletedAtUtc { get; set; }

    public string? ReviewerSummary { get; set; }

    public string? SourceLocation { get; set; }

    public int? SupersedesVersionId { get; set; }

    public string TrainingCurriculumJson { get; set; } = null!;

    public bool TrainingRequired { get; set; }

    public string VersionLabel { get; set; } = null!;

    public virtual ICollection<MasterDocumentVersion> InverseSupersedesVersion { get; set; } = new List<MasterDocumentVersion>();

    public virtual MasterDocument MasterDocument { get; set; } = null!;

    public virtual ICollection<MasterDocumentApprovalRecord> MasterDocumentApprovalRecords { get; set; } = new List<MasterDocumentApprovalRecord>();

    public virtual ICollection<MasterDocumentAuditEntry> MasterDocumentAuditEntries { get; set; } = new List<MasterDocumentAuditEntry>();

    public virtual MasterDocumentConformanceReport? MasterDocumentConformanceReport { get; set; }

    public virtual ICollection<MasterDocumentDistributionLog> MasterDocumentDistributionLogs { get; set; } = new List<MasterDocumentDistributionLog>();

    public virtual ICollection<MasterDocumentFile> MasterDocumentFiles { get; set; } = new List<MasterDocumentFile>();

    public virtual ICollection<MasterDocumentNotification> MasterDocumentNotifications { get; set; } = new List<MasterDocumentNotification>();

    public virtual ICollection<MasterDocumentQualityChecklist> MasterDocumentQualityChecklists { get; set; } = new List<MasterDocumentQualityChecklist>();

    public virtual ICollection<MasterDocumentRelevanceLink> MasterDocumentRelevanceLinks { get; set; } = new List<MasterDocumentRelevanceLink>();

    public virtual ICollection<MasterDocumentTask> MasterDocumentTasks { get; set; } = new List<MasterDocumentTask>();

    public virtual ICollection<MasterDocumentTrainingAssignment> MasterDocumentTrainingAssignments { get; set; } = new List<MasterDocumentTrainingAssignment>();

    public virtual ICollection<MasterDocument> MasterDocuments { get; set; } = new List<MasterDocument>();

    public virtual MasterDocumentVersion? SupersedesVersion { get; set; }
}
