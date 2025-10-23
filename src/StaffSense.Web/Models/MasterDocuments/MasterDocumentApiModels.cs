using System.ComponentModel.DataAnnotations;
using StaffSense.Web.Models.MasterDocuments;

namespace StaffSense.Web.Models.MasterDocuments;

public sealed class MasterDocumentUploadDto
{
    [Required]
    public string DocumentKey { get; set; } = string.Empty;

    [Required]
    public string DocNumber { get; set; } = string.Empty;

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Type { get; set; } = "SOP";

    [Required]
    public string Owner { get; set; } = string.Empty;

    [Required]
    public string Department { get; set; } = string.Empty;

    [Required]
    public string Location { get; set; } = string.Empty;

    public bool TrainingRequired { get; set; } = true;

    [Range(1, 60)]
    public int ReviewCycleMonths { get; set; } = 12;

    public string InitialVersionLabel { get; set; } = "v1.0";

    public MasterDocumentWorkflowStage InitialStage { get; set; } = MasterDocumentWorkflowStage.Quarantine;

    public string? ChangeSummary { get; set; }
        = null;

    public string[] Tags { get; set; } = Array.Empty<string>();

    public IList<MasterDocumentChecklistDto> Checklist { get; set; } = new List<MasterDocumentChecklistDto>();

    public IList<MasterDocumentReferenceDto> References { get; set; } = new List<MasterDocumentReferenceDto>();

    public IList<MasterDocumentRelevanceDto> Relevance { get; set; } = new List<MasterDocumentRelevanceDto>();

    [Required]
    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = "application/octet-stream";

    [Required]
    public string Base64Content { get; set; } = string.Empty;
}

public sealed class MasterDocumentChecklistDto
{
    public string ChecklistName { get; set; } = "General";
    public string Category { get; set; } = "General";
    public string Item { get; set; } = string.Empty;
    public bool IsMandatory { get; set; } = true;
    public string? RequiredRole { get; set; }
        = null;
    public MasterDocumentTaskSeverity Severity { get; set; } = MasterDocumentTaskSeverity.Medium;
    public int Sequence { get; set; } = 0;
    public string? Notes { get; set; }
        = null;
}

public sealed class MasterDocumentReferenceDto
{
    public string SourceName { get; set; } = string.Empty;
    public string ReferenceType { get; set; } = "External";
    public string? ReferenceUri { get; set; }
        = null;
    public ReferenceVerificationStatus VerificationStatus { get; set; } = ReferenceVerificationStatus.Pending;
    public DateOnly? ValidThrough { get; set; }
        = null;
    public string? Notes { get; set; }
        = null;
    public int BacklinkCount { get; set; } = 0;
    public string LinkMetadataJson { get; set; } = "{}";
}

public sealed class MasterDocumentRelevanceDto
{
    public string LinkType { get; set; } = "Process";
    public string TargetId { get; set; } = string.Empty;
    public string TargetDisplay { get; set; } = string.Empty;
    public int BacklinkCount { get; set; } = 0;
    public string AccessScope { get; set; } = "Global";
    public string MetadataJson { get; set; } = "{}";
    public int? VersionId { get; set; }
        = null;
}

public sealed class SubmitReviewRequest
{
    public int VersionId { get; set; }
    public string Actor { get; set; } = string.Empty;
}

public sealed class ApprovalRequest
{
    public int VersionId { get; set; }
    public string Role { get; set; } = string.Empty;
    public string Actor { get; set; } = string.Empty;
    public string? ActorId { get; set; }
        = null;
    public string ChecklistSnapshotJson { get; set; } = "{}";
    public string? Notes { get; set; }
        = null;
}

public sealed class PromoteRequest
{
    public int VersionId { get; set; }
    public DateOnly EffectiveDate { get; set; }
    public DateOnly NextReviewDate { get; set; }
    public string Actor { get; set; } = string.Empty;
}

public sealed class ArchiveRequest
{
    public string Reason { get; set; } = string.Empty;
    public string Actor { get; set; } = string.Empty;
}

public sealed class AnalysisRequest
{
    public int VersionId { get; set; }
}

public sealed class RelevanceLinkRequest
{
    public int? VersionId { get; set; }
    public string LinkType { get; set; } = "Process";
    public string TargetId { get; set; } = string.Empty;
    public string TargetDisplay { get; set; } = string.Empty;
    public int BacklinkCount { get; set; } = 0;
    public string AccessScope { get; set; } = "Global";
    public string MetadataJson { get; set; } = "{}";
}

public sealed class BulkUpdateManifestDto
{
    public IList<MasterDocumentMetadataPatchDto> Patches { get; set; } = new List<MasterDocumentMetadataPatchDto>();
}

public sealed class MasterDocumentMetadataPatchDto
{
    public int DocumentId { get; set; }
    public string? Owner { get; set; }
        = null;
    public string? Department { get; set; }
        = null;
    public DateOnly? NextReviewDate { get; set; }
        = null;
    public bool? TrainingRequired { get; set; }
        = null;
    public string[] Tags { get; set; } = Array.Empty<string>();
}
