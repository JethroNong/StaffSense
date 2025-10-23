using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class MasterDocument
{
    public int Id { get; set; }

    public string TenantId { get; set; } = null!;

    public string DocumentKey { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string UpdatedBy { get; set; } = null!;

    public string Owner { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string Type { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public DateOnly? NextReviewDate { get; set; }

    public int? CurrentVersionId { get; set; }

    public string? ArchiveReason { get; set; }

    public DateTime? ArchivedAtUtc { get; set; }

    public string? ArchivedBy { get; set; }

    public string CreatedBy { get; set; } = null!;

    public string Department { get; set; } = null!;

    public string DocNumber { get; set; } = null!;

    public string Location { get; set; } = null!;

    public string MetadataJson { get; set; } = null!;

    public string OwnerContact { get; set; } = null!;

    public int ReviewCycleMonths { get; set; }

    public string TagsJson { get; set; } = null!;

    public bool TrainingRequired { get; set; }

    public virtual MasterDocumentVersion? CurrentVersion { get; set; }

    public virtual ICollection<MasterDocumentAuditEntry> MasterDocumentAuditEntries { get; set; } = new List<MasterDocumentAuditEntry>();

    public virtual ICollection<MasterDocumentDistributionLog> MasterDocumentDistributionLogs { get; set; } = new List<MasterDocumentDistributionLog>();

    public virtual ICollection<MasterDocumentNotification> MasterDocumentNotifications { get; set; } = new List<MasterDocumentNotification>();

    public virtual ICollection<MasterDocumentReference> MasterDocumentReferences { get; set; } = new List<MasterDocumentReference>();

    public virtual ICollection<MasterDocumentRelevanceLink> MasterDocumentRelevanceLinks { get; set; } = new List<MasterDocumentRelevanceLink>();

    public virtual ICollection<MasterDocumentTrainingAssignment> MasterDocumentTrainingAssignments { get; set; } = new List<MasterDocumentTrainingAssignment>();

    public virtual ICollection<MasterDocumentVersion> MasterDocumentVersions { get; set; } = new List<MasterDocumentVersion>();
}
