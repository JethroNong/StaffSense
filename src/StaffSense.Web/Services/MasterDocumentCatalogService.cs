using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StaffSense.Web.Data;
using StaffSense.Web.Data.Entities;
using StaffSense.Web.Models.MasterDocuments;

namespace StaffSense.Web.Services;

public interface IMasterDocumentCatalogService
{
    Task<MasterDocumentDashboard> GetDashboardAsync(CancellationToken cancellationToken = default);
    Task<MasterDocumentDetail?> GetDocumentAsync(int documentId, CancellationToken cancellationToken = default);
    Task<MasterDocumentIngestionResult> IngestAsync(MasterDocumentIngestionRequest request, IFormFile file, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<MasterDocumentTemplateSummary>> ListTemplatesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<MasterDocumentAutomationRuleSummary>> ListAutomationRulesAsync(CancellationToken cancellationToken = default);
    Task<MasterDocumentAnalyticsSnapshot> GetAnalyticsAsync(CancellationToken cancellationToken = default);
    Task<MasterDocumentTemplateDownload?> DownloadTemplateAsync(int templateId, CancellationToken cancellationToken = default);
    Task<MasterDocumentVersionDetail?> TriggerAnalysisAsync(int documentId, int versionId, CancellationToken cancellationToken = default);
    Task<MasterDocumentVersionDetail?> SubmitForReviewAsync(int documentId, int versionId, string actor, CancellationToken cancellationToken = default);
    Task<MasterDocumentVersionDetail?> RecordApprovalAsync(int documentId, int versionId, string role, string actor, string? actorId, string checklistSnapshotJson, string? notes, CancellationToken cancellationToken = default);
    Task PromoteToMasterAsync(int documentId, int versionId, DateOnly effectiveDate, DateOnly nextReviewDate, string actor, CancellationToken cancellationToken = default);
    Task ArchiveDocumentAsync(int documentId, string reason, string actor, CancellationToken cancellationToken = default);
}

public sealed class MasterDocumentCatalogService : IMasterDocumentCatalogService
{
    private const string DefaultTenantId = "demo";
    private static readonly JsonSerializerOptions JsonSerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly StaffSenseDbContext _dbContext;
    private readonly IMasterDocumentStorage _storage;
    private readonly IMasterDocumentSeedAssetProvider _seedAssetProvider;
    private readonly ILogger<MasterDocumentCatalogService> _logger;
    private bool _seeded;

    public MasterDocumentCatalogService(
        StaffSenseDbContext dbContext,
        IMasterDocumentStorage storage,
        IMasterDocumentSeedAssetProvider seedAssetProvider,
        ILogger<MasterDocumentCatalogService> logger)
    {
        _dbContext = dbContext;
        _storage = storage;
        _seedAssetProvider = seedAssetProvider;
        _logger = logger;
    }

    public async Task<MasterDocumentDashboard> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        await EnsureSeedDataAsync(cancellationToken);

        var documents = await _dbContext.MasterDocuments
            .AsNoTracking()
            .Include(d => d.CurrentVersion)!
                .ThenInclude(v => v.QualityChecklist)
            .Include(d => d.CurrentVersion)!
                .ThenInclude(v => v.Tasks)
            .Include(d => d.CurrentVersion)!
                .ThenInclude(v => v.ConformanceReport)
            .Include(d => d.References)
            .Include(d => d.TrainingAssignments)
            .Where(d => d.TenantId == DefaultTenantId)
            .ToListAsync(cancellationToken);

        var summaries = documents
            .Select(BuildSummary)
            .OrderByDescending(s => s.UpdatedAtUtc)
            .ToArray();

        var kpis = BuildKpis(documents, summaries);
        return new MasterDocumentDashboard(DateTime.UtcNow, kpis, summaries);
    }
    public async Task<MasterDocumentDetail?> GetDocumentAsync(int documentId, CancellationToken cancellationToken = default)
    {
        await EnsureSeedDataAsync(cancellationToken);

        var entity = await _dbContext.MasterDocuments
            .AsNoTracking()
            .Include(d => d.Versions)
                .ThenInclude(v => v.QualityChecklist)
            .Include(d => d.Versions)
                .ThenInclude(v => v.Tasks)
            .Include(d => d.Versions)
                .ThenInclude(v => v.Approvals)
            .Include(d => d.Versions)
                .ThenInclude(v => v.Files)
            .Include(d => d.Versions)
                .ThenInclude(v => v.RelevanceLinks)
            .Include(d => d.Versions)
                .ThenInclude(v => v.ConformanceReport)
            .Include(d => d.References)
            .Include(d => d.RelevanceLinks)
            .Include(d => d.DistributionLogs)
            .Include(d => d.TrainingAssignments)
            .Include(d => d.AuditTrail)
            .FirstOrDefaultAsync(d => d.Id == documentId && d.TenantId == DefaultTenantId, cancellationToken);

        if (entity is null)
        {
            return null;
        }

        var summary = BuildSummary(entity);
        var versions = entity.Versions
            .OrderByDescending(v => v.CreatedAtUtc)
            .Select(BuildVersionDetail)
            .ToArray();

        var references = entity.References
            .OrderBy(r => r.SourceName)
            .Select(r => new MasterDocumentReferenceInfo(
                ReferenceId: r.Id,
                SourceName: r.SourceName,
                ReferenceType: r.ReferenceType,
                ReferenceUri: r.ReferenceUri,
                VerificationStatus: ParseReferenceStatus(r.VerificationStatus),
                ValidFrom: r.ValidFrom,
                ValidThrough: r.ValidThrough,
                LastVerifiedBy: r.LastVerifiedBy,
                LastVerifiedAtUtc: r.LastVerifiedAtUtc,
                Notes: r.Notes,
                BacklinkCount: r.BacklinkCount,
                LinkMetadataJson: r.LinkMetadataJson))
            .ToArray();

        var audit = entity.AuditTrail
            .OrderByDescending(a => a.TimestampUtc)
            .Select(a => new MasterDocumentAuditRecord(
                AuditId: a.Id,
                Action: a.Action,
                Actor: a.Actor,
                Channel: a.Channel,
                TimestampUtc: a.TimestampUtc,
                Notes: a.Notes,
                CorrelationId: a.CorrelationId,
                MetadataJson: a.MetadataJson,
                EntryHash: a.EntryHash,
                PreviousHash: a.PreviousHash))
            .ToArray();

        var relevance = entity.RelevanceLinks
            .OrderBy(r => r.LinkType)
            .ThenBy(r => r.TargetDisplay)
            .Select(r => new MasterDocumentRelevanceLink(
                LinkId: r.Id,
                LinkType: r.LinkType,
                TargetId: r.TargetId,
                TargetDisplay: r.TargetDisplay,
                BacklinkCount: r.BacklinkCount,
                AccessScope: r.AccessScope,
                MetadataJson: r.MetadataJson))
            .ToArray();

        var distributions = entity.DistributionLogs
            .OrderByDescending(d => d.DistributedAtUtc)
            .Select(d => new MasterDocumentDistributionInfo(
                DistributionId: d.Id,
                RecipientType: d.RecipientType,
                RecipientReference: d.RecipientReference,
                Channel: d.Channel,
                WatermarkToken: d.WatermarkToken,
                DistributedAtUtc: d.DistributedAtUtc,
                Notes: d.Notes))
            .ToArray();

        var training = entity.TrainingAssignments
            .OrderBy(t => t.DueDateUtc ?? DateTime.MaxValue)
            .Select(t => new MasterDocumentTrainingAssignmentInfo(
                AssignmentId: t.Id,
                CurriculumId: t.CurriculumId,
                AssignedDepartment: t.AssignedDepartment,
                AssignedRole: t.AssignedRole,
                DueDateUtc: t.DueDateUtc,
                CompletedAtUtc: t.CompletedAtUtc,
                CompletedBy: t.CompletedBy,
                Notes: t.Notes))
            .ToArray();

        return new MasterDocumentDetail(summary, versions, references, audit, relevance, distributions, training);
    }
    public async Task<MasterDocumentIngestionResult> IngestAsync(MasterDocumentIngestionRequest request, IFormFile file, CancellationToken cancellationToken = default)
    {
        await EnsureSeedDataAsync(cancellationToken);

        if (file is null)
        {
            throw new ArgumentNullException(nameof(file));
        }

        var storedFile = await _storage.SaveAsync(request.DocumentKey, file, cancellationToken);
        var now = DateTime.UtcNow;
        var versionLabel = string.IsNullOrWhiteSpace(request.InitialVersionLabel) ? "v1.0" : request.InitialVersionLabel!;
        var status = ResolveStatus(request.InitialStage);

        var document = new MasterDocumentEntity
        {
            TenantId = DefaultTenantId,
            DocumentKey = request.DocumentKey,
            DocNumber = request.DocNumber,
            Title = request.Title,
            Type = request.Type,
            Status = status.ToString(),
            Owner = request.Owner,
            OwnerContact = request.Owner,
            Department = request.Department,
            Location = request.Location,
            ReviewCycleMonths = request.ReviewCycleMonths,
            TrainingRequired = request.TrainingRequired,
            TagsJson = JsonSerializer.Serialize(request.Tags ?? Array.Empty<string>(), JsonSerializerOptions),
            MetadataJson = JsonSerializer.Serialize(new
            {
                request.InitialStage,
                request.ChangeSummary
            }, JsonSerializerOptions),
            CreatedBy = request.Owner,
            CreatedAtUtc = now,
            UpdatedBy = request.Owner,
            UpdatedAtUtc = now,
            NextReviewDate = DateOnly.FromDateTime(now.AddMonths(request.ReviewCycleMonths))
        };

        var version = new MasterDocumentVersionEntity
        {
            MasterDocument = document,
            VersionLabel = versionLabel,
            Stage = request.InitialStage.ToString(),
            Status = status.ToString(),
            UploadedBy = request.Owner,
            UploadedAtUtc = now,
            StoredFileName = storedFile.StorageKey,
            OriginalFileName = storedFile.OriginalFileName,
            ContentType = storedFile.ContentType,
            FileSizeBytes = storedFile.FileSizeBytes,
            FileChecksum = storedFile.Checksum,
            TrainingRequired = request.TrainingRequired,
            ChangeSummary = request.ChangeSummary,
            DiffSummaryJson = JsonSerializer.Serialize(Array.Empty<string>(), JsonSerializerOptions),
            ReviewerSummary = null,
            ApprovedBySummary = null,
            ControlledCopyGenerated = false
        };

        version.Files.Add(new MasterDocumentFileEntity
        {
            StorageProvider = "Local",
            StorageKey = storedFile.StorageKey,
            MimeType = storedFile.ContentType,
            FileSizeBytes = storedFile.FileSizeBytes,
            PageCount = storedFile.PageCount,
            IsOcrAble = storedFile.IsOcrAble,
            VirusScanStatus = "Pending",
            Checksum = storedFile.Checksum
        });
        foreach (var checklist in request.Checklist)
        {
            version.QualityChecklist.Add(new MasterDocumentQualityChecklistEntity
            {
                ChecklistName = checklist.ChecklistName,
                Category = checklist.Category,
                Item = checklist.Item,
                IsMandatory = checklist.IsMandatory,
                RequiredRole = checklist.RequiredRole,
                Severity = checklist.Severity.ToString(),
                Sequence = checklist.Sequence,
                Notes = checklist.Notes
            });

            if (checklist.IsMandatory)
            {
                version.Tasks.Add(new MasterDocumentTaskEntity
                {
                    Description = $"Complete checklist item: {checklist.Item}",
                    Category = checklist.Category,
                    Severity = checklist.Severity.ToString(),
                    AssignedRole = string.IsNullOrWhiteSpace(checklist.RequiredRole) ? "Owner" : checklist.RequiredRole!,
                    Status = MasterDocumentTaskStatus.Open.ToString()
                });
            }
        }

        foreach (var reference in request.References)
        {
            document.References.Add(new MasterDocumentReferenceEntity
            {
                SourceName = reference.SourceName,
                ReferenceType = reference.ReferenceType,
                ReferenceUri = reference.ReferenceUri,
                VerificationStatus = reference.VerificationStatus.ToString(),
                ValidThrough = reference.ValidThrough,
                BacklinkCount = reference.BacklinkCount,
                LinkMetadataJson = reference.LinkMetadataJson
            });
        }

        foreach (var link in request.Relevance)
        {
            var entity = new MasterDocumentRelevanceLinkEntity
            {
                MasterDocument = document,
                MasterDocumentVersion = version,
                LinkType = link.LinkType,
                TargetId = link.TargetId,
                TargetDisplay = link.TargetDisplay,
                BacklinkCount = link.BacklinkCount,
                AccessScope = link.AccessScope,
                MetadataJson = link.MetadataJson
            };

            document.RelevanceLinks.Add(entity);
            version.RelevanceLinks.Add(entity);
        }

        version.ConformanceReport = new MasterDocumentConformanceReportEntity
        {
            Score = 0,
            Classification = request.Type,
            RegulatoryStandard = "SAHPRA",
            Status = MasterDocumentConformanceStatus.NeedsInfo.ToString(),
            StructuralFindingsJson = JsonSerializer.Serialize(new[] { "Pending automated conformance analysis" }, JsonSerializerOptions),
            FormattingFindingsJson = JsonSerializer.Serialize(Array.Empty<string>(), JsonSerializerOptions),
            RegulatoryFindingsJson = JsonSerializer.Serialize(Array.Empty<string>(), JsonSerializerOptions),
            SuggestedFixesJson = JsonSerializer.Serialize(new[] { "Complete gap analysis checklist" }, JsonSerializerOptions),
            AnalyzedAtUtc = now
        };

        var audit = new MasterDocumentAuditEntryEntity
        {
            MasterDocument = document,
            MasterDocumentVersion = version,
            Action = "Uploaded",
            Actor = request.Owner,
            Channel = "Manual",
            TimestampUtc = now,
            Notes = "Initial upload",
            MetadataJson = JsonSerializer.Serialize(new
            {
                request.DocNumber,
                request.Type,
                request.Owner
            }, JsonSerializerOptions)
        };
        audit.EntryHash = ComputeAuditHash(audit, null);
        document.AuditTrail.Add(audit);

        _dbContext.MasterDocuments.Add(document);
        await _dbContext.SaveChangesAsync(cancellationToken);

        document.CurrentVersionId = version.Id;
        document.UpdatedAtUtc = now;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new MasterDocumentIngestionResult(true, document.Id, version.Id);
    }
    public async Task<IReadOnlyCollection<MasterDocumentTemplateSummary>> ListTemplatesAsync(CancellationToken cancellationToken = default)
    {
        await EnsureSeedDataAsync(cancellationToken);

        var templates = await _dbContext.MasterDocumentTemplates
            .AsNoTracking()
            .Where(t => t.TenantId == DefaultTenantId)
            .OrderBy(t => t.Name)
            .ToListAsync(cancellationToken);

        return templates
            .Select(t => new MasterDocumentTemplateSummary(
                t.Id,
                t.TemplateKey,
                t.Name,
                t.DocumentType,
                t.VersionLabel,
                t.LifecycleStage,
                t.RequiresApproval,
                t.Locked,
                t.StorageProvider,
                t.StorageKey,
                t.ContentType,
                t.FileSizeBytes,
                t.UpdatedAtUtc,
                DeserializeToArray(t.TagsJson)))
            .ToArray();
    }

    public async Task<IReadOnlyCollection<MasterDocumentAutomationRuleSummary>> ListAutomationRulesAsync(CancellationToken cancellationToken = default)
    {
        await EnsureSeedDataAsync(cancellationToken);

        var rules = await _dbContext.MasterDocumentAutomationRules
            .AsNoTracking()
            .Where(r => r.TenantId == DefaultTenantId)
            .OrderBy(r => r.RuleType)
            .ThenBy(r => r.Name)
            .ToListAsync(cancellationToken);

        return rules
            .Select(r => new MasterDocumentAutomationRuleSummary(
                r.Id,
                r.RuleKey,
                r.Name,
                r.RuleType,
                r.Trigger,
                r.AppliesTo,
                r.Severity,
                r.RequiresApproval,
                r.Enabled,
                r.Description,
                r.UpdatedAtUtc))
            .ToArray();
    }

    public async Task<MasterDocumentAnalyticsSnapshot> GetAnalyticsAsync(CancellationToken cancellationToken = default)
    {
        await EnsureSeedDataAsync(cancellationToken);

        var documents = await _dbContext.MasterDocuments
            .AsNoTracking()
            .Include(d => d.CurrentVersion)!
                .ThenInclude(v => v.Tasks)
            .Include(d => d.CurrentVersion)!
                .ThenInclude(v => v.Approvals)
            .Include(d => d.CurrentVersion)!
                .ThenInclude(v => v.ConformanceReport)
            .Include(d => d.References)
            .Include(d => d.TrainingAssignments)
            .Where(d => d.TenantId == DefaultTenantId)
            .ToListAsync(cancellationToken);

        var utcNow = DateTime.UtcNow;

        var totalDocuments = documents.Count;
        var activeMasters = documents.Count(d => ParseStatus(d.Status) == MasterDocumentStatus.Master);
        var pendingDrafts = documents.Count(d =>
        {
            var status = ParseStatus(d.Status);
            return status is MasterDocumentStatus.Uploaded or MasterDocumentStatus.Draft;
        });

        var pendingReviews = documents.Count(d =>
        {
            var version = d.CurrentVersion;
            if (version is null)
            {
                return false;
            }

            var stage = ParseStage(version.Stage);
            return stage == MasterDocumentWorkflowStage.Review;
        });

        var pendingApprovals = documents.Count(d =>
        {
            var version = d.CurrentVersion;
            if (version is null)
            {
                return false;
            }

            var status = ParseStatus(version.Status);
            if (status == MasterDocumentStatus.InReview)
            {
                return true;
            }

            var stage = ParseStage(version.Stage);
            if (stage == MasterDocumentWorkflowStage.Approval)
            {
                var approvalsCount = version.Approvals?.Count ?? 0;
                return approvalsCount < 2;
            }

            return false;
        });

        var archived = documents.Count(d =>
        {
            var status = ParseStatus(d.Status);
            return status is MasterDocumentStatus.Archived or MasterDocumentStatus.Obsolete;
        });

        var expiringWithinThirtyDays = documents.Count(d =>
        {
            if (d.NextReviewDate is null)
            {
                return false;
            }

            var reviewDate = DateTime.SpecifyKind(d.NextReviewDate.Value.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);
            return reviewDate <= utcNow.AddDays(30);
        });

        var trainingOutstanding = documents.Sum(d => d.TrainingAssignments.Count(t => t.CompletedAtUtc is null));

        var referenceAlerts = documents.Sum(d => d.References.Count(r =>
        {
            var status = ParseReferenceStatus(r.VerificationStatus);
            if (status != ReferenceVerificationStatus.Verified)
            {
                return true;
            }

            if (r.ValidThrough is { } validThrough)
            {
                var validDate = DateTime.SpecifyKind(validThrough.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);
                return validDate <= utcNow.AddDays(30);
            }

            return false;
        }));

        var cycleDurations = documents
            .Select(d =>
            {
                var version = d.CurrentVersion;
                if (version?.ApprovedAtUtc is { } approved)
                {
                    return (decimal?)(approved - d.CreatedAtUtc).TotalDays;
                }

                return null;
            })
            .Where(value => value.HasValue)
            .Select(value => value!.Value)
            .ToList();

        var averageCycleTimeDays = cycleDurations.Count > 0 ? Math.Round(cycleDurations.Average(), 1) : 0m;

        var typeBreakdown = documents
            .GroupBy(d => d.Type)
            .Select(group => new MasterDocumentTypeBreakdown(
                group.Key,
                group.Count(),
                totalDocuments == 0 ? 0 : Math.Round((decimal)group.Count() / totalDocuments * 100, 1)))
            .OrderByDescending(breakdown => breakdown.Count)
            .ToArray();

        var workflowMetrics = documents
            .GroupBy(d =>
            {
                var version = d.CurrentVersion;
                return version is null
                    ? MasterDocumentWorkflowStage.Draft.ToString()
                    : ParseStage(version.Stage).ToString();
            })
            .Select(group => new MasterDocumentWorkflowMetric(group.Key, group.Count()))
            .OrderByDescending(metric => metric.Count)
            .ToArray();

        return new MasterDocumentAnalyticsSnapshot(
            DateTime.UtcNow,
            totalDocuments,
            activeMasters,
            pendingDrafts,
            pendingReviews,
            pendingApprovals,
            archived,
            expiringWithinThirtyDays,
            averageCycleTimeDays,
            trainingOutstanding,
            referenceAlerts,
            typeBreakdown,
            workflowMetrics);
    }
    public async Task<MasterDocumentTemplateDownload?> DownloadTemplateAsync(int templateId, CancellationToken cancellationToken = default)
    {
        await EnsureSeedDataAsync(cancellationToken);

        var template = await _dbContext.MasterDocumentTemplates
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == templateId && t.TenantId == DefaultTenantId, cancellationToken);

        if (template is null)
        {
            return null;
        }

        var suggestedName = Path.GetFileName(template.StorageKey);
        if (string.IsNullOrWhiteSpace(suggestedName))
        {
            var extension = Path.GetExtension(template.StorageKey);
            suggestedName = string.IsNullOrWhiteSpace(extension)
                ? $"{template.TemplateKey}.dat"
                : $"{template.TemplateKey}{extension}";
        }

        if (string.Equals(template.StorageProvider, "Seed", StringComparison.OrdinalIgnoreCase))
        {
            var seedAsset = await _seedAssetProvider.TryGetTemplateAsync(template, suggestedName, cancellationToken);
            if (seedAsset is not null)
            {
                return new MasterDocumentTemplateDownload(seedAsset.Content, seedAsset.FileName, seedAsset.ContentType);
            }

            _logger.LogWarning("Seed template {TemplateKey} missing generated asset; falling back to placeholder stream.", template.TemplateKey);
            var placeholder = $"Template: {template.Name}{Environment.NewLine}Version: {template.VersionLabel}{Environment.NewLine}Generated: {DateTime.UtcNow:O}{Environment.NewLine}{Environment.NewLine}This demo export represents the controlled template metadata.";
            var bytes = Encoding.UTF8.GetBytes(placeholder);
            var stream = new MemoryStream(bytes, writable: false);
            return new MasterDocumentTemplateDownload(stream, suggestedName, "text/plain");
        }

        var storageStream = await _storage.OpenReadAsync(template.StorageKey, cancellationToken);
        if (storageStream is null)
        {
            return null;
        }

        var contentType = string.IsNullOrWhiteSpace(template.ContentType)
            ? "application/octet-stream"
            : template.ContentType;

        return new MasterDocumentTemplateDownload(storageStream, suggestedName, contentType);
    }
    public async Task<MasterDocumentVersionDetail?> TriggerAnalysisAsync(int documentId, int versionId, CancellationToken cancellationToken = default)
    {
        var version = await LoadVersionAsync(documentId, versionId, cancellationToken);
        if (version is null)
        {
            return null;
        }

        var findings = new List<string>();
        var formatting = new List<string>();
        var regulation = new List<string>();
        var fixes = new List<string>();

        if (!version.QualityChecklist.Any(c => c.IsMandatory))
        {
            findings.Add("Checklist has no mandatory items; consider adding at least one gating control");
            fixes.Add("Add mandatory checklist items based on SOP template");
        }

        if (string.IsNullOrWhiteSpace(version.ReviewerSummary))
        {
            findings.Add("Reviewer summary missing");
            fixes.Add("Provide reviewer notes prior to approval");
        }

        if (version.Files.All(f => !f.IsOcrAble))
        {
            formatting.Add("Primary file may require OCR for indexing");
        }

        version.ConformanceReport ??= new MasterDocumentConformanceReportEntity
        {
            MasterDocumentVersion = version
        };

        version.ConformanceReport.Score = findings.Count == 0 ? 96 : 72;
        version.ConformanceReport.Status = findings.Count == 0 ? MasterDocumentConformanceStatus.Conforms.ToString() : MasterDocumentConformanceStatus.NeedsInfo.ToString();
        version.ConformanceReport.StructuralFindingsJson = JsonSerializer.Serialize(findings, JsonSerializerOptions);
        version.ConformanceReport.FormattingFindingsJson = JsonSerializer.Serialize(formatting, JsonSerializerOptions);
        version.ConformanceReport.RegulatoryFindingsJson = JsonSerializer.Serialize(regulation, JsonSerializerOptions);
        version.ConformanceReport.SuggestedFixesJson = JsonSerializer.Serialize(fixes, JsonSerializerOptions);
        version.ConformanceReport.AnalyzedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return BuildVersionDetail(version);
    }

    public async Task<MasterDocumentVersionDetail?> SubmitForReviewAsync(int documentId, int versionId, string actor, CancellationToken cancellationToken = default)
    {
        var version = await LoadVersionAsync(documentId, versionId, cancellationToken);
        if (version is null)
        {
            return null;
        }

        version.Stage = MasterDocumentWorkflowStage.Review.ToString();
        version.Status = MasterDocumentStatus.InReview.ToString();
        version.ReviewerSummary = $"Submitted for review by {actor} on {DateTime.UtcNow:yyyy-MM-dd}";
        version.MasterDocument.Status = MasterDocumentStatus.InReview.ToString();
        version.MasterDocument.UpdatedAtUtc = DateTime.UtcNow;

        await AppendAuditAsync(version.MasterDocument, version, "SubmitReview", actor, cancellationToken, new { version.VersionLabel });
        await _dbContext.SaveChangesAsync(cancellationToken);
        return BuildVersionDetail(version);
    }

    public async Task<MasterDocumentVersionDetail?> RecordApprovalAsync(int documentId, int versionId, string role, string actor, string? actorId, string checklistSnapshotJson, string? notes, CancellationToken cancellationToken = default)
    {
        var version = await LoadVersionAsync(documentId, versionId, cancellationToken);
        if (version is null)
        {
            return null;
        }

        version.Approvals.Add(new MasterDocumentApprovalRecordEntity
        {
            Role = role,
            UserName = actor,
            UserId = actorId,
            SignedAtUtc = DateTime.UtcNow,
            SignatureEnvelopeId = Guid.NewGuid().ToString("N"),
            ChecklistSnapshotJson = checklistSnapshotJson,
            Notes = notes
        });

        if (role.Equals("Reviewer", StringComparison.OrdinalIgnoreCase))
        {
            version.ReviewerSummary = $"Reviewed by {actor} at {DateTime.UtcNow:O}";
            version.ReviewCompletedAtUtc = DateTime.UtcNow;
        }

        if (role.Equals("Approver", StringComparison.OrdinalIgnoreCase))
        {
            version.ApprovedBySummary = actor;
            version.ApprovedAtUtc = DateTime.UtcNow;
            version.Status = MasterDocumentStatus.Approved.ToString();
        }

        await AppendAuditAsync(version.MasterDocument, version, "RecordApproval", actor, cancellationToken, new { role, notes });
        await _dbContext.SaveChangesAsync(cancellationToken);
        return BuildVersionDetail(version);
    }

    public async Task PromoteToMasterAsync(int documentId, int versionId, DateOnly effectiveDate, DateOnly nextReviewDate, string actor, CancellationToken cancellationToken = default)
    {
        var version = await LoadVersionAsync(documentId, versionId, cancellationToken);
        if (version is null)
        {
            throw new InvalidOperationException("Version not found");
        }

        if (!version.Approvals.Any(a => a.Role.Equals("Reviewer", StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Cannot promote without reviewer approval");
        }

        if (!version.Approvals.Any(a => a.Role.Equals("Approver", StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Cannot promote without approver approval");
        }

        version.Stage = MasterDocumentWorkflowStage.Master.ToString();
        version.Status = MasterDocumentStatus.Master.ToString();
        version.EffectiveDate = effectiveDate;
        version.NextReviewDate = nextReviewDate;
        version.ControlledCopyGenerated = true;
        version.ControlledCopyGeneratedAtUtc = DateTime.UtcNow;

        var document = version.MasterDocument;
        var previousMaster = await _dbContext.MasterDocumentVersions
            .Where(v => v.MasterDocumentId == document.Id && v.Status == MasterDocumentStatus.Master.ToString())
            .SingleOrDefaultAsync(cancellationToken);

        if (previousMaster is not null)
        {
            previousMaster.Status = MasterDocumentStatus.Obsolete.ToString();
            previousMaster.Stage = MasterDocumentWorkflowStage.Archive.ToString();
            previousMaster.NextReviewDate = null;
            previousMaster.ControlledCopyGenerated = false;
        }

        document.Status = MasterDocumentStatus.Master.ToString();
        document.CurrentVersionId = version.Id;
        document.NextReviewDate = nextReviewDate;
        document.UpdatedAtUtc = DateTime.UtcNow;
        document.DistributionLogs.Add(new MasterDocumentDistributionLogEntity
        {
            MasterDocumentVersion = version,
            RecipientType = "System",
            RecipientReference = "ControlledCopy",
            Channel = "Internal",
            WatermarkToken = Guid.NewGuid().ToString("N"),
            Notes = "Controlled copy generated on promotion"
        });

        if (document.TrainingRequired || version.TrainingRequired)
        {
            document.TrainingAssignments.Add(new MasterDocumentTrainingAssignmentEntity
            {
                MasterDocumentVersion = version,
                CurriculumId = $"TRAIN-{document.Department}-CORE",
                AssignedDepartment = document.Department,
                AssignedRole = "All",
                DueDateUtc = DateTime.UtcNow.AddDays(14)
            });
        }

        await AppendAuditAsync(document, version, "Promote", actor, cancellationToken, new { effectiveDate, nextReviewDate });
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task ArchiveDocumentAsync(int documentId, string reason, string actor, CancellationToken cancellationToken = default)
    {
        var document = await _dbContext.MasterDocuments
            .Include(d => d.Versions)
            .FirstOrDefaultAsync(d => d.Id == documentId && d.TenantId == DefaultTenantId, cancellationToken);

        if (document is null)
        {
            throw new InvalidOperationException("Document not found");
        }

        document.Status = MasterDocumentStatus.Archived.ToString();
        document.ArchivedBy = actor;
        document.ArchivedAtUtc = DateTime.UtcNow;
        document.ArchiveReason = reason;

        foreach (var version in document.Versions)
        {
            version.Status = MasterDocumentStatus.Archived.ToString();
            version.Stage = MasterDocumentWorkflowStage.Archive.ToString();
        }

        await AppendAuditAsync(document, document.CurrentVersion, "Archive", actor, cancellationToken, new { reason });
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
    private DashboardKpiSummary BuildKpis(IEnumerable<MasterDocumentEntity> documents, IReadOnlyCollection<MasterDocumentSummary> summaries)
    {
        var pendingReviews = summaries.Count(s => s.Status == MasterDocumentStatus.InReview);
        var pendingApprovals = documents.Count(d => d.CurrentVersion?.Approvals.Any(a => a.Role.Equals("Approver", StringComparison.OrdinalIgnoreCase)) == false);
        var expiringSoon = summaries.Count(s => s.NextReviewDate is not null && s.NextReviewDate <= DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30)));
        var upcomingTraining = documents.Sum(d => d.TrainingAssignments.Count(t => t.CompletedAtUtc is null));
        var conformanceScores = documents
            .Select(d => d.CurrentVersion?.ConformanceReport?.Score)
            .Where(v => v.HasValue)
            .Select(v => v!.Value)
            .ToArray();
        var averageConformance = conformanceScores.Length == 0 ? 0 : Math.Round(conformanceScores.Average(), 1);
        var externalAlerts = summaries.Sum(s => s.ExternalReferenceAlerts);
        var active = summaries.Count(s => s.Status != MasterDocumentStatus.Archived);

        return new DashboardKpiSummary(
            ActiveDocuments: active,
            PendingReviews: pendingReviews,
            PendingApprovals: pendingApprovals,
            ExpiringSoon: expiringSoon,
            UpcomingTraining: upcomingTraining,
            AverageConformanceScore: (decimal)averageConformance,
            ExternalReferenceAlerts: externalAlerts);
    }

    private MasterDocumentSummary BuildSummary(MasterDocumentEntity document)
    {
        var currentVersion = document.CurrentVersion;
        var status = ParseStatus(document.Status);
        var effectiveDate = currentVersion?.EffectiveDate;
        var nextReview = document.NextReviewDate ?? currentVersion?.NextReviewDate;
        var outstandingChecklist = currentVersion?.QualityChecklist.Count(q => q.IsMandatory && !q.IsCompleted) ?? 0;
        var pendingTasks = currentVersion?.Tasks.Count(t => !t.Status.Equals(MasterDocumentTaskStatus.Resolved.ToString(), StringComparison.OrdinalIgnoreCase)) ?? 0;
        var references = document.References.Count;
        var alerts = document.References.Count(r => !string.Equals(r.VerificationStatus, ReferenceVerificationStatus.Verified.ToString(), StringComparison.OrdinalIgnoreCase));
        var versionLabel = currentVersion?.VersionLabel ?? "v0.0";

        return new MasterDocumentSummary(
            DocumentId: document.Id,
            DocumentKey: document.DocumentKey,
            DocNumber: document.DocNumber,
            Title: document.Title,
            Type: document.Type,
            Status: status,
            Owner: document.Owner,
            Department: document.Department,
            UpdatedAtUtc: document.UpdatedAtUtc,
            CurrentVersion: versionLabel,
            EffectiveDate: effectiveDate,
            NextReviewDate: nextReview,
            TrainingRequired: document.TrainingRequired || (currentVersion?.TrainingRequired ?? false),
            OutstandingChecklistItems: outstandingChecklist,
            PendingTasks: pendingTasks,
            ExternalReferenceCount: references,
            ExternalReferenceAlerts: alerts);
    }

    private MasterDocumentVersionDetail BuildVersionDetail(MasterDocumentVersionEntity version)
    {
        var diffHighlights = DeserializeToArray(version.DiffSummaryJson);
        var conformance = version.ConformanceReport is null
            ? new MasterDocumentConformanceSnapshot(
                Status: MasterDocumentConformanceStatus.NeedsInfo,
                Score: 0,
                Classification: version.MasterDocument.Type,
                RegulatoryStandard: "SAHPRA",
                AnalyzedAtUtc: version.UploadedAtUtc,
                StructuralFindings: Array.Empty<string>(),
                FormattingFindings: Array.Empty<string>(),
                RegulatoryFindings: Array.Empty<string>(),
                SuggestedFixes: Array.Empty<string>())
            : new MasterDocumentConformanceSnapshot(
                Status: ParseConformanceStatus(version.ConformanceReport.Status),
                Score: version.ConformanceReport.Score,
                Classification: version.ConformanceReport.Classification,
                RegulatoryStandard: version.ConformanceReport.RegulatoryStandard,
                AnalyzedAtUtc: version.ConformanceReport.AnalyzedAtUtc,
                StructuralFindings: DeserializeToArray(version.ConformanceReport.StructuralFindingsJson),
                FormattingFindings: DeserializeToArray(version.ConformanceReport.FormattingFindingsJson),
                RegulatoryFindings: DeserializeToArray(version.ConformanceReport.RegulatoryFindingsJson),
                SuggestedFixes: DeserializeToArray(version.ConformanceReport.SuggestedFixesJson));

        var checklist = version.QualityChecklist
            .OrderBy(c => c.Sequence)
            .Select(c => new MasterDocumentChecklistItem(
                ChecklistId: c.Id,
                ChecklistName: c.ChecklistName,
                Category: c.Category,
                Item: c.Item,
                IsMandatory: c.IsMandatory,
                RequiredRole: c.RequiredRole,
                Severity: c.Severity,
                Sequence: c.Sequence,
                IsCompleted: c.IsCompleted,
                CompletedBy: c.CompletedBy,
                CompletedAtUtc: c.CompletedAtUtc,
                Notes: c.Notes))
            .ToArray();
        var tasks = version.Tasks
            .OrderByDescending(t => t.Severity)
            .ThenBy(t => t.Status)
            .Select(t => new MasterDocumentTaskItem(
                TaskId: t.Id,
                Description: t.Description,
                Category: t.Category,
                Severity: ParseTaskSeverity(t.Severity),
                Status: ParseTaskStatus(t.Status),
                AssignedRole: t.AssignedRole,
                DueDateUtc: t.DueDateUtc,
                ResolvedAtUtc: t.ResolvedAtUtc,
                ResolvedBy: t.ResolvedBy,
                ResolutionNotes: t.ResolutionNotes))
            .ToArray();

        var approvals = version.Approvals
            .OrderBy(a => a.Role)
            .Select(a => new MasterDocumentApprovalInfo(
                ApprovalId: a.Id,
                Role: a.Role,
                UserName: a.UserName,
                UserId: a.UserId,
                SignedAtUtc: a.SignedAtUtc,
                SignatureEnvelopeId: a.SignatureEnvelopeId,
                ChecklistSnapshot: a.ChecklistSnapshotJson,
                Notes: a.Notes))
            .ToArray();

        var files = version.Files
            .Select(f => new MasterDocumentFileInfo(
                FileId: f.Id,
                StorageProvider: f.StorageProvider,
                StorageKey: f.StorageKey,
                MimeType: f.MimeType,
                FileSizeBytes: f.FileSizeBytes,
                PageCount: f.PageCount,
                IsOcrAble: f.IsOcrAble,
                VirusScanStatus: f.VirusScanStatus,
                Checksum: f.Checksum,
                Notes: f.Notes))
            .ToArray();

        var relevance = version.RelevanceLinks
            .Select(r => new MasterDocumentRelevanceLink(
                LinkId: r.Id,
                LinkType: r.LinkType,
                TargetId: r.TargetId,
                TargetDisplay: r.TargetDisplay,
                BacklinkCount: r.BacklinkCount,
                AccessScope: r.AccessScope,
                MetadataJson: r.MetadataJson))
            .ToArray();

        return new MasterDocumentVersionDetail(
            VersionId: version.Id,
            VersionLabel: version.VersionLabel,
            Stage: ParseStage(version.Stage),
            Status: ParseStatus(version.Status),
            UploadedBy: version.UploadedBy,
            UploadedAtUtc: version.UploadedAtUtc,
            EffectiveDate: version.EffectiveDate,
            NextReviewDate: version.NextReviewDate,
            ReasonForChange: version.ReasonForChange,
            ChangeSummary: version.ChangeSummary,
            FileName: version.OriginalFileName,
            ContentType: version.ContentType,
            FileSizeBytes: version.FileSizeBytes,
            FileChecksum: version.FileChecksum,
            DiffHighlights: diffHighlights,
            ControlledCopyGenerated: version.ControlledCopyGenerated,
            ControlledCopyGeneratedAtUtc: version.ControlledCopyGeneratedAtUtc,
            Conformance: conformance,
            ChecklistItems: checklist,
            Tasks: tasks,
            Approvals: approvals,
            Files: files,
            RelevanceLinks: relevance);
    }

    private async Task<MasterDocumentVersionEntity?> LoadVersionAsync(int documentId, int versionId, CancellationToken cancellationToken)
    {
        return await _dbContext.MasterDocumentVersions
            .Include(v => v.MasterDocument)
            .Include(v => v.QualityChecklist)
            .Include(v => v.Tasks)
            .Include(v => v.Approvals)
            .Include(v => v.Files)
            .Include(v => v.RelevanceLinks)
            .Include(v => v.ConformanceReport)
            .FirstOrDefaultAsync(v => v.Id == versionId && v.MasterDocumentId == documentId && v.MasterDocument.TenantId == DefaultTenantId, cancellationToken);
    }

    private async Task AppendAuditAsync(MasterDocumentEntity document, MasterDocumentVersionEntity? version, string action, string actor, CancellationToken cancellationToken, object? metadata = null)
    {
        var previousHash = document.AuditTrail
            .OrderByDescending(a => a.TimestampUtc)
            .Select(a => a.EntryHash)
            .FirstOrDefault();

        var entry = new MasterDocumentAuditEntryEntity
        {
            MasterDocument = document,
            MasterDocumentVersion = version,
            Action = action,
            Actor = actor,
            Channel = "System",
            TimestampUtc = DateTime.UtcNow,
            MetadataJson = JsonSerializer.Serialize(metadata ?? new { }, JsonSerializerOptions),
            Notes = null,
            PreviousHash = previousHash
        };

        entry.EntryHash = ComputeAuditHash(entry, previousHash);
        document.AuditTrail.Add(entry);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
    private static MasterDocumentStatus ParseStatus(string value)
    {
        return Enum.TryParse<MasterDocumentStatus>(value, ignoreCase: true, out var parsed)
            ? parsed
            : MasterDocumentStatus.Draft;
    }

    private static MasterDocumentWorkflowStage ParseStage(string value)
    {
        return Enum.TryParse<MasterDocumentWorkflowStage>(value, ignoreCase: true, out var parsed)
            ? parsed
            : MasterDocumentWorkflowStage.Draft;
    }

    private static ReferenceVerificationStatus ParseReferenceStatus(string value)
    {
        return Enum.TryParse<ReferenceVerificationStatus>(value, ignoreCase: true, out var parsed)
            ? parsed
            : ReferenceVerificationStatus.Pending;
    }

    private static MasterDocumentConformanceStatus ParseConformanceStatus(string value)
    {
        return Enum.TryParse<MasterDocumentConformanceStatus>(value, ignoreCase: true, out var parsed)
            ? parsed
            : MasterDocumentConformanceStatus.NeedsInfo;
    }

    private static MasterDocumentTaskSeverity ParseTaskSeverity(string value)
    {
        return Enum.TryParse<MasterDocumentTaskSeverity>(value, ignoreCase: true, out var parsed)
            ? parsed
            : MasterDocumentTaskSeverity.Medium;
    }

    private static MasterDocumentTaskStatus ParseTaskStatus(string value)
    {
        return Enum.TryParse<MasterDocumentTaskStatus>(value, ignoreCase: true, out var parsed)
            ? parsed
            : MasterDocumentTaskStatus.Open;
    }

    private static MasterDocumentStatus ResolveStatus(MasterDocumentWorkflowStage stage)
    {
        return stage switch
        {
            MasterDocumentWorkflowStage.Uploaded => MasterDocumentStatus.Uploaded,
            MasterDocumentWorkflowStage.Quarantine => MasterDocumentStatus.Uploaded,
            MasterDocumentWorkflowStage.Draft => MasterDocumentStatus.Draft,
            MasterDocumentWorkflowStage.Review => MasterDocumentStatus.InReview,
            MasterDocumentWorkflowStage.Approval => MasterDocumentStatus.Approved,
            MasterDocumentWorkflowStage.Master => MasterDocumentStatus.Master,
            MasterDocumentWorkflowStage.Archive => MasterDocumentStatus.Archived,
            _ => MasterDocumentStatus.Draft
        };
    }

    private static string[] DeserializeToArray(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return Array.Empty<string>();
        }

        try
        {
            var data = JsonSerializer.Deserialize<string[]>(json, JsonSerializerOptions);
            return data ?? Array.Empty<string>();
        }
        catch
        {
            return json.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        }
    }

    private static string ComputeAuditHash(MasterDocumentAuditEntryEntity entry, string? previousHash)
    {
        var payload = $"{entry.Action}|{entry.Actor}|{entry.TimestampUtc:O}|{entry.MetadataJson}|{previousHash}";
        var bytes = Encoding.UTF8.GetBytes(payload);
        using var sha = SHA256.Create();
        return Convert.ToHexString(sha.ComputeHash(bytes));
    }

    private async Task EnsureSeedDataAsync(CancellationToken cancellationToken)
    {
        if (_seeded)
        {
            return;
        }

        if (!await _dbContext.MasterDocuments.AnyAsync(d => d.TenantId == DefaultTenantId, cancellationToken))
        {
            var now = DateTime.UtcNow;
            var document = new MasterDocumentEntity
            {
                TenantId = DefaultTenantId,
                DocumentKey = "SOP-ONBOARDING",
                DocNumber = "SOP-QA-2025-01",
                Title = "Quality Onboarding Procedure",
                Type = "SOP",
                Status = MasterDocumentStatus.Master.ToString(),
                Owner = "Naledi Mokoena",
                OwnerContact = "Naledi Mokoena",
                Department = "Quality",
                Location = "HQ",
                ReviewCycleMonths = 12,
                TrainingRequired = true,
                TagsJson = JsonSerializer.Serialize(new[] { "Onboarding", "Quality" }, JsonSerializerOptions),
                MetadataJson = JsonSerializer.Serialize(new { template = "SOP" }, JsonSerializerOptions),
                CreatedBy = "System",
                CreatedAtUtc = now.AddMonths(-6),
                UpdatedBy = "System",
                UpdatedAtUtc = now.AddDays(-10),
                NextReviewDate = DateOnly.FromDateTime(now.AddMonths(2))
            };

            var version = new MasterDocumentVersionEntity
            {
                MasterDocument = document,
                VersionLabel = "v2.0",
                Stage = MasterDocumentWorkflowStage.Master.ToString(),
                Status = MasterDocumentStatus.Master.ToString(),
                UploadedBy = "Naledi Mokoena",
                UploadedAtUtc = now.AddMonths(-1),
                EffectiveDate = DateOnly.FromDateTime(now.AddMonths(-1)),
                NextReviewDate = DateOnly.FromDateTime(now.AddMonths(2)),
                StoredFileName = "seed/sop-onboarding-v2.pdf",
                OriginalFileName = "sop-onboarding-v2.pdf",
                ContentType = "application/pdf",
                FileSizeBytes = 245_600,
                FileChecksum = Guid.NewGuid().ToString("N"),
                TrainingRequired = true,
                ChangeSummary = "Expanded onboarding checklist for remote hires",
                ReviewerSummary = "Reviewed by QA Council",
                ApprovedBySummary = "QA Director",
                ApprovedAtUtc = now.AddMonths(-1)
            };

            version.Files.Add(new MasterDocumentFileEntity
            {
                StorageProvider = "Seed",
                StorageKey = "seed/sop-onboarding-v2.pdf",
                MimeType = "application/pdf",
                FileSizeBytes = 245_600,
                PageCount = 18,
                IsOcrAble = true,
                VirusScanStatus = "Cleared",
                Checksum = version.FileChecksum
            });

            version.QualityChecklist.Add(new MasterDocumentQualityChecklistEntity
            {
                ChecklistName = "Content",
                Category = "Structure",
                Item = "Purpose section present",
                IsMandatory = true,
                RequiredRole = "Reviewer",
                Severity = MasterDocumentTaskSeverity.High.ToString(),
                Sequence = 1,
                IsCompleted = true,
                CompletedBy = "QA Council"
            });

            version.QualityChecklist.Add(new MasterDocumentQualityChecklistEntity
            {
                ChecklistName = "Compliance",
                Category = "Regulatory",
                Item = "SAHPRA references updated",
                IsMandatory = true,
                RequiredRole = "Approver",
                Severity = MasterDocumentTaskSeverity.Critical.ToString(),
                Sequence = 2,
                IsCompleted = true,
                CompletedBy = "QA Director"
            });

            version.ConformanceReport = new MasterDocumentConformanceReportEntity
            {
                Score = 98,
                Classification = "SOP",
                RegulatoryStandard = "SAHPRA",
                Status = MasterDocumentConformanceStatus.Conforms.ToString(),
                StructuralFindingsJson = JsonSerializer.Serialize(Array.Empty<string>(), JsonSerializerOptions),
                FormattingFindingsJson = JsonSerializer.Serialize(Array.Empty<string>(), JsonSerializerOptions),
                RegulatoryFindingsJson = JsonSerializer.Serialize(Array.Empty<string>(), JsonSerializerOptions),
                SuggestedFixesJson = JsonSerializer.Serialize(Array.Empty<string>(), JsonSerializerOptions),
                AnalyzedAtUtc = now.AddMonths(-1)
            };

            document.References.Add(new MasterDocumentReferenceEntity
            {
                SourceName = "SAHPRA Guideline",
                ReferenceType = "Regulation",
                ReferenceUri = "https://www.sahpra.org.za",
                VerificationStatus = ReferenceVerificationStatus.Verified.ToString(),
                ValidThrough = DateOnly.FromDateTime(now.AddMonths(6)),
                BacklinkCount = 4,
                LinkMetadataJson = "{}"
            });

            var relevance = new MasterDocumentRelevanceLinkEntity
            {
                MasterDocument = document,
                MasterDocumentVersion = version,
                LinkType = "Process",
                TargetId = "PROC-ONBOARDING",
                TargetDisplay = "Employee Onboarding",
                BacklinkCount = 5,
                AccessScope = "QA",
                MetadataJson = JsonSerializer.Serialize(new { criticality = "High" }, JsonSerializerOptions)
            };

            document.RelevanceLinks.Add(relevance);
            version.RelevanceLinks.Add(relevance);

            document.TrainingAssignments.Add(new MasterDocumentTrainingAssignmentEntity
            {
                MasterDocumentVersion = version,
                CurriculumId = "QA-ONBOARDING",
                AssignedDepartment = "Quality",
                AssignedRole = "QA Specialist",
                DueDateUtc = now.AddDays(7)
            });

            document.DistributionLogs.Add(new MasterDocumentDistributionLogEntity
            {
                MasterDocumentVersion = version,
                RecipientType = "Department",
                RecipientReference = "Quality",
                Channel = "Email",
                WatermarkToken = Guid.NewGuid().ToString("N"),
                DistributedAtUtc = now.AddDays(-20)
            });

            var audit = new MasterDocumentAuditEntryEntity
            {
                MasterDocument = document,
                MasterDocumentVersion = version,
                Action = "SeedPublish",
                Actor = "System",
                Channel = "Seed",
                TimestampUtc = now.AddMonths(-1),
                Notes = "Seeded master document",
                MetadataJson = JsonSerializer.Serialize(new { seeded = true }, JsonSerializerOptions)
            };
            audit.EntryHash = ComputeAuditHash(audit, null);
            document.AuditTrail.Add(audit);

            _dbContext.MasterDocuments.Add(document);
            await _dbContext.SaveChangesAsync(cancellationToken);
            document.CurrentVersionId = version.Id;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }


        if (!await _dbContext.MasterDocumentTemplates.AnyAsync(t => t.TenantId == DefaultTenantId, cancellationToken))
        {
            var now = DateTime.UtcNow;
            var templates = new[]
            {
                new MasterDocumentTemplateEntity
                {
                    TenantId = DefaultTenantId,
                    TemplateKey = "SOP-GENERIC",
                    Name = "SOP Controlled Template",
                    DocumentType = "SOP",
                    Description = "Pre-approved SOP shell with cover page, revision table, and approval block.",
                    VersionLabel = "v3.1",
                    LifecycleStage = "Master",
                    StorageProvider = "Seed",
                    StorageKey = "seed/templates/sop-template-v3-1.docx",
                    ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    FileSizeBytes = 310_000,
                    Hash = Guid.NewGuid().ToString("N"),
                    RequiresApproval = true,
                    Locked = true,
                    TagsJson = JsonSerializer.Serialize(new[] { "SOP", "Quality", "Template" }, JsonSerializerOptions),
                    MetadataJson = JsonSerializer.Serialize(new { sections = new[] { "Purpose", "Scope", "Responsibilities", "Procedure" } }, JsonSerializerOptions),
                    CreatedBy = "System",
                    UpdatedBy = "System",
                    CreatedAtUtc = now.AddDays(-21),
                    UpdatedAtUtc = now.AddDays(-12)
                },
                new MasterDocumentTemplateEntity
                {
                    TenantId = DefaultTenantId,
                    TemplateKey = "WI-STARTER",
                    Name = "Work Instruction Starter",
                    DocumentType = "WorkInstruction",
                    Description = "Step-by-step instruction template including PPE and equipment tables.",
                    VersionLabel = "v2.4",
                    LifecycleStage = "Approved",
                    StorageProvider = "Seed",
                    StorageKey = "seed/templates/wi-template-v2-4.docx",
                    ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    FileSizeBytes = 260_000,
                    Hash = Guid.NewGuid().ToString("N"),
                    RequiresApproval = true,
                    Locked = false,
                    TagsJson = JsonSerializer.Serialize(new[] { "Manufacturing", "GMP" }, JsonSerializerOptions),
                    MetadataJson = JsonSerializer.Serialize(new { checklist = true, includesCover = true }, JsonSerializerOptions),
                    CreatedBy = "System",
                    UpdatedBy = "System",
                    CreatedAtUtc = now.AddDays(-18),
                    UpdatedAtUtc = now.AddDays(-8)
                },
                new MasterDocumentTemplateEntity
                {
                    TenantId = DefaultTenantId,
                    TemplateKey = "POLICY-CORPORATE",
                    Name = "Corporate Policy Template",
                    DocumentType = "Policy",
                    Description = "Executive-approved policy layout with sign-off matrix and change log.",
                    VersionLabel = "v1.7",
                    LifecycleStage = "Master",
                    StorageProvider = "Seed",
                    StorageKey = "seed/templates/policy-template-v1-7.pdf",
                    ContentType = "application/pdf",
                    FileSizeBytes = 198_000,
                    Hash = Guid.NewGuid().ToString("N"),
                    RequiresApproval = true,
                    Locked = true,
                    TagsJson = JsonSerializer.Serialize(new[] { "Governance", "Policy" }, JsonSerializerOptions),
                    MetadataJson = JsonSerializer.Serialize(new { retentionYears = 5 }, JsonSerializerOptions),
                    CreatedBy = "System",
                    UpdatedBy = "System",
                    CreatedAtUtc = now.AddDays(-25),
                    UpdatedAtUtc = now.AddDays(-15)
                }
            };

            _dbContext.MasterDocumentTemplates.AddRange(templates);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        if (!await _dbContext.MasterDocumentAutomationRules.AnyAsync(r => r.TenantId == DefaultTenantId, cancellationToken))
        {
            var now = DateTime.UtcNow;
            var rules = new[]
            {
                new MasterDocumentAutomationRuleEntity
                {
                    TenantId = DefaultTenantId,
                    RuleKey = "promotion-master",
                    Name = "Master Promotion Gate",
                    RuleType = "Promotion",
                    Description = "Require reviewer and approver sign-off before promotion to Master.",
                    Trigger = "OnReviewComplete",
                    AppliesTo = "SOP,WorkInstruction",
                    Severity = "Critical",
                    Enabled = true,
                    RequiresApproval = true,
                    ConditionJson = JsonSerializer.Serialize(new { minApprovals = 2, requiredRoles = new[] { "Reviewer", "Approver" } }, JsonSerializerOptions),
                    ActionJson = JsonSerializer.Serialize(new { promote = true, generateControlledCopy = true }, JsonSerializerOptions),
                    CreatedBy = "System",
                    UpdatedBy = "System",
                    CreatedAtUtc = now.AddDays(-14),
                    UpdatedAtUtc = now.AddDays(-6)
                },
                new MasterDocumentAutomationRuleEntity
                {
                    TenantId = DefaultTenantId,
                    RuleKey = "training-trigger",
                    Name = "Training Assignment",
                    RuleType = "Training",
                    Description = "Automatically enrol linked roles when a document is promoted to Master.",
                    Trigger = "OnPromotionToMaster",
                    AppliesTo = "SOP,Policy",
                    Severity = "High",
                    Enabled = true,
                    RequiresApproval = false,
                    ConditionJson = JsonSerializer.Serialize(new { curriculumPrefix = "QA-", autoEscalate = true }, JsonSerializerOptions),
                    ActionJson = JsonSerializer.Serialize(new { assignTraining = true, notifyManager = true }, JsonSerializerOptions),
                    CreatedBy = "System",
                    UpdatedBy = "System",
                    CreatedAtUtc = now.AddDays(-12),
                    UpdatedAtUtc = now.AddDays(-4)
                },
                new MasterDocumentAutomationRuleEntity
                {
                    TenantId = DefaultTenantId,
                    RuleKey = "expiry-reminder",
                    Name = "Expiry Reminder",
                    RuleType = "Notification",
                    Description = "Alert owners 30 days before next review and escalate if pending after 7 days.",
                    Trigger = "30DaysBeforeNextReview",
                    AppliesTo = "SOP,Policy,WorkInstruction",
                    Severity = "Medium",
                    Enabled = true,
                    RequiresApproval = false,
                    ConditionJson = JsonSerializer.Serialize(new { escalationDays = 7 }, JsonSerializerOptions),
                    ActionJson = JsonSerializer.Serialize(new { notifyOwner = true, ccQa = true }, JsonSerializerOptions),
                    CreatedBy = "System",
                    UpdatedBy = "System",
                    CreatedAtUtc = now.AddDays(-10),
                    UpdatedAtUtc = now.AddDays(-2)
                }
            };

            _dbContext.MasterDocumentAutomationRules.AddRange(rules);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        if (!await _dbContext.FieldDefinitions.AnyAsync(f => f.TenantId == DefaultTenantId, cancellationToken))
        {
            var now = DateTime.UtcNow;
            var docNumberDefinition = new FieldDefinitionEntity
            {
                TenantId = DefaultTenantId,
                Module = "MasterDocuments",
                FieldKey = "DocNumber",
                Label = "Document Number",
                DataType = "string",
                IsRequired = true,
                RequiresApproval = true,
                Description = "Controlled numbering following SOP-AREA-YYYY-## standard.",
                ValidationRulesJson = JsonSerializer.Serialize(new { pattern = "^[A-Z]{2,}-[A-Z]{2,}-\\d{4}-\\d{2}$" }, JsonSerializerOptions),
                CreatedBy = "System",
                CreatedAtUtc = now.AddMonths(-3),
                UpdatedAtUtc = now.AddDays(-10)
            };

            var documentTypeDefinition = new FieldDefinitionEntity
            {
                TenantId = DefaultTenantId,
                Module = "MasterDocuments",
                FieldKey = "DocumentType",
                Label = "Document Type",
                DataType = "list",
                IsRequired = true,
                RequiresApproval = true,
                Description = "Classify controlled documents.",
                CreatedBy = "System",
                CreatedAtUtc = now.AddMonths(-3),
                UpdatedAtUtc = now.AddDays(-10)
            };

            documentTypeDefinition.Options.Add(new FieldOptionEntity { Value = "SOP", Label = "Standard Operating Procedure", SortOrder = 1, IsActive = true });
            documentTypeDefinition.Options.Add(new FieldOptionEntity { Value = "WorkInstruction", Label = "Work Instruction", SortOrder = 2, IsActive = true });
            documentTypeDefinition.Options.Add(new FieldOptionEntity { Value = "Policy", Label = "Policy", SortOrder = 3, IsActive = true });
            documentTypeDefinition.Options.Add(new FieldOptionEntity { Value = "Form", Label = "Form", SortOrder = 4, IsActive = true });

            var lifecycleDefinition = new FieldDefinitionEntity
            {
                TenantId = DefaultTenantId,
                Module = "MasterDocuments",
                FieldKey = "LifecycleStage",
                Label = "Lifecycle Stage",
                DataType = "list",
                IsRequired = true,
                RequiresApproval = false,
                Description = "Workflow stage aligned to promotion controls.",
                CreatedBy = "System",
                CreatedAtUtc = now.AddMonths(-3),
                UpdatedAtUtc = now.AddDays(-10)
            };

            foreach (var (value, order) in new[]
                     {
                         ("Uploaded", 1),
                         ("Quarantine", 2),
                         ("Draft", 3),
                         ("Review", 4),
                         ("Approval", 5),
                         ("Master", 6),
                         ("Archive", 7)
                     })
            {
                lifecycleDefinition.Options.Add(new FieldOptionEntity
                {
                    Value = value,
                    Label = value,
                    SortOrder = order,
                    IsActive = true
                });
            }

            _dbContext.FieldDefinitions.AddRange(docNumberDefinition, documentTypeDefinition, lifecycleDefinition);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }        _seeded = true;
    }
}

















