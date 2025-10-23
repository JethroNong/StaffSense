namespace StaffSense.Web.Models.MasterDocuments;

public enum MasterDocumentStatus
{
    Uploaded,
    Draft,
    InReview,
    Approved,
    Master,
    Obsolete,
    Archived
}

public enum MasterDocumentWorkflowStage
{
    Uploaded,
    Quarantine,
    Draft,
    Review,
    Approval,
    Master,
    Archive
}

public enum MasterDocumentTaskStatus
{
    Open,
    InProgress,
    Resolved
}

public enum MasterDocumentTaskSeverity
{
    Low,
    Medium,
    High,
    Critical
}

public enum MasterDocumentConformanceStatus
{
    NeedsInfo,
    Conforms,
    FailedAnalysis
}

public enum ReferenceVerificationStatus
{
    Pending,
    Verified,
    Expired,
    Invalid
}

public sealed record MasterDocumentSummary(
    int DocumentId,
    string DocumentKey,
    string DocNumber,
    string Title,
    string Type,
    MasterDocumentStatus Status,
    string Owner,
    string Department,
    DateTime UpdatedAtUtc,
    string CurrentVersion,
    DateOnly? EffectiveDate,
    DateOnly? NextReviewDate,
    bool TrainingRequired,
    int OutstandingChecklistItems,
    int PendingTasks,
    int ExternalReferenceCount,
    int ExternalReferenceAlerts
);

public sealed record DashboardKpiSummary(
    int ActiveDocuments,
    int PendingReviews,
    int PendingApprovals,
    int ExpiringSoon,
    int UpcomingTraining,
    decimal AverageConformanceScore,
    int ExternalReferenceAlerts
);

public sealed record MasterDocumentDashboard(
    DateTime GeneratedAtUtc,
    DashboardKpiSummary Kpis,
    IReadOnlyCollection<MasterDocumentSummary> Documents
);

public sealed record MasterDocumentDetail(
    MasterDocumentSummary Summary,
    IReadOnlyCollection<MasterDocumentVersionDetail> Versions,
    IReadOnlyCollection<MasterDocumentReferenceInfo> References,
    IReadOnlyCollection<MasterDocumentAuditRecord> AuditTrail,
    IReadOnlyCollection<MasterDocumentRelevanceLink> Relevance,
    IReadOnlyCollection<MasterDocumentDistributionInfo> Distributions,
    IReadOnlyCollection<MasterDocumentTrainingAssignmentInfo> TrainingAssignments
);

public sealed record MasterDocumentVersionDetail(
    int VersionId,
    string VersionLabel,
    MasterDocumentWorkflowStage Stage,
    MasterDocumentStatus Status,
    string UploadedBy,
    DateTime UploadedAtUtc,
    DateOnly? EffectiveDate,
    DateOnly? NextReviewDate,
    string? ReasonForChange,
    string? ChangeSummary,
    string FileName,
    string ContentType,
    long FileSizeBytes,
    string FileChecksum,
    IReadOnlyCollection<string> DiffHighlights,
    bool ControlledCopyGenerated,
    DateTime? ControlledCopyGeneratedAtUtc,
    MasterDocumentConformanceSnapshot Conformance,
    IReadOnlyCollection<MasterDocumentChecklistItem> ChecklistItems,
    IReadOnlyCollection<MasterDocumentTaskItem> Tasks,
    IReadOnlyCollection<MasterDocumentApprovalInfo> Approvals,
    IReadOnlyCollection<MasterDocumentFileInfo> Files,
    IReadOnlyCollection<MasterDocumentRelevanceLink> RelevanceLinks
);

public sealed record MasterDocumentChecklistItem(
    int ChecklistId,
    string ChecklistName,
    string Category,
    string Item,
    bool IsMandatory,
    string? RequiredRole,
    string Severity,
    int Sequence,
    bool IsCompleted,
    string? CompletedBy,
    DateTime? CompletedAtUtc,
    string? Notes
);

public sealed record MasterDocumentTaskItem(
    int TaskId,
    string Description,
    string Category,
    MasterDocumentTaskSeverity Severity,
    MasterDocumentTaskStatus Status,
    string AssignedRole,
    DateTime? DueDateUtc,
    DateTime? ResolvedAtUtc,
    string? ResolvedBy,
    string? ResolutionNotes
);

public sealed record MasterDocumentApprovalInfo(
    int ApprovalId,
    string Role,
    string UserName,
    string? UserId,
    DateTime SignedAtUtc,
    string SignatureEnvelopeId,
    string ChecklistSnapshot,
    string? Notes
);

public sealed record MasterDocumentFileInfo(
    int FileId,
    string StorageProvider,
    string StorageKey,
    string MimeType,
    long FileSizeBytes,
    int? PageCount,
    bool IsOcrAble,
    string VirusScanStatus,
    string Checksum,
    string? Notes
);

public sealed record MasterDocumentConformanceSnapshot(
    MasterDocumentConformanceStatus Status,
    decimal Score,
    string Classification,
    string RegulatoryStandard,
    DateTime AnalyzedAtUtc,
    IReadOnlyCollection<string> StructuralFindings,
    IReadOnlyCollection<string> FormattingFindings,
    IReadOnlyCollection<string> RegulatoryFindings,
    IReadOnlyCollection<string> SuggestedFixes
);

public sealed record MasterDocumentRelevanceLink(
    int LinkId,
    string LinkType,
    string TargetId,
    string TargetDisplay,
    int BacklinkCount,
    string AccessScope,
    string MetadataJson
);

public sealed record MasterDocumentReferenceInfo(
    int ReferenceId,
    string SourceName,
    string ReferenceType,
    string? ReferenceUri,
    ReferenceVerificationStatus VerificationStatus,
    DateOnly? ValidFrom,
    DateOnly? ValidThrough,
    string? LastVerifiedBy,
    DateTime? LastVerifiedAtUtc,
    string? Notes,
    int BacklinkCount,
    string LinkMetadataJson
);

public sealed record MasterDocumentDistributionInfo(
    int DistributionId,
    string RecipientType,
    string RecipientReference,
    string Channel,
    string WatermarkToken,
    DateTime DistributedAtUtc,
    string? Notes
);

public sealed record MasterDocumentTemplateSummary(
    int TemplateId,
    string TemplateKey,
    string Name,
    string DocumentType,
    string VersionLabel,
    string LifecycleStage,
    bool RequiresApproval,
    bool Locked,
    string StorageProvider,
    string StorageKey,
    string ContentType,
    long FileSizeBytes,
    DateTime UpdatedAtUtc,
    IReadOnlyCollection<string> Tags
);

public sealed record MasterDocumentTemplateDownload(
    System.IO.Stream Content,
    string FileName,
    string ContentType
);

public sealed record MasterDocumentAutomationRuleSummary(
    int RuleId,
    string RuleKey,
    string Name,
    string RuleType,
    string Trigger,
    string AppliesTo,
    string Severity,
    bool RequiresApproval,
    bool Enabled,
    string Description,
    DateTime UpdatedAtUtc
);

public sealed record MasterDocumentAnalyticsSnapshot(
    DateTime GeneratedAtUtc,
    int TotalDocuments,
    int ActiveMasters,
    int PendingDrafts,
    int PendingReviews,
    int PendingApprovals,
    int Archived,
    int ExpiringWithinThirtyDays,
    decimal AverageCycleTimeDays,
    int TrainingAssignmentsOutstanding,
    int ReferenceAlerts,
    IReadOnlyCollection<MasterDocumentTypeBreakdown> TypeBreakdown,
    IReadOnlyCollection<MasterDocumentWorkflowMetric> WorkflowMetrics
);

public sealed record MasterDocumentTypeBreakdown(
    string DocumentType,
    int Count,
    decimal Percentage
);

public sealed record MasterDocumentWorkflowMetric(
    string Stage,
    int Count
);

public sealed record MasterDocumentTrainingAssignmentInfo(
    int AssignmentId,
    string CurriculumId,
    string AssignedDepartment,
    string AssignedRole,
    DateTime? DueDateUtc,
    DateTime? CompletedAtUtc,
    string? CompletedBy,
    string? Notes
);

public sealed record MasterDocumentAuditRecord(
    int AuditId,
    string Action,
    string Actor,
    string? Channel,
    DateTime TimestampUtc,
    string? Notes,
    string? CorrelationId,
    string MetadataJson,
    string EntryHash,
    string? PreviousHash
);

public sealed record MasterDocumentIngestionRequest(
    string DocumentKey,
    string DocNumber,
    string Title,
    string Type,
    string Owner,
    string Department,
    string Location,
    bool TrainingRequired,
    int ReviewCycleMonths,
    string? InitialVersionLabel,
    string? ChangeSummary,
    MasterDocumentWorkflowStage InitialStage,
    IReadOnlyCollection<MasterDocumentChecklistInput> Checklist,
    IReadOnlyCollection<MasterDocumentReferenceInput> References,
    IReadOnlyCollection<MasterDocumentRelevanceInput> Relevance,
    IReadOnlyCollection<string> Tags
);

public sealed record MasterDocumentChecklistInput(
    string ChecklistName,
    string Category,
    string Item,
    bool IsMandatory,
    string? RequiredRole,
    MasterDocumentTaskSeverity Severity,
    int Sequence,
    string? Notes
);

public sealed record MasterDocumentReferenceInput(
    string SourceName,
    string ReferenceType,
    string? ReferenceUri,
    ReferenceVerificationStatus VerificationStatus,
    DateOnly? ValidThrough,
    string? Notes,
    int BacklinkCount,
    string LinkMetadataJson
);

public sealed record MasterDocumentRelevanceInput(
    string LinkType,
    string TargetId,
    string TargetDisplay,
    int BacklinkCount,
    string AccessScope,
    string MetadataJson
);

public sealed record MasterDocumentIngestionResult(
    bool Succeeded,
    int DocumentId,
    int VersionId
);





