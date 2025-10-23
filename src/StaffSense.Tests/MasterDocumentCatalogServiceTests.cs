using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using StaffSense.Web.Data;
using StaffSense.Web.Data.Entities;
using StaffSense.Web.Models.MasterDocuments;
using StaffSense.Web.Services;
using Xunit;

public class MasterDocumentCatalogServiceTests
{
    [Fact]
    public async Task IngestAsync_PersistsDocumentWithMetadata()
    {
        await using var context = CreateContext();
        var storage = new FakeMasterDocumentStorage();
        var service = CreateService(context, storage);

        var request = new MasterDocumentIngestionRequest(
            DocumentKey: "DOC-001",
            DocNumber: "SOP-QA-2025-02",
            Title: "Document Upload SOP",
            Type: "SOP",
            Owner: "QA Owner",
            Department: "Quality",
            Location: "HQ",
            TrainingRequired: true,
            ReviewCycleMonths: 12,
            InitialVersionLabel: "v1.0",
            ChangeSummary: "Initial publication",
            InitialStage: MasterDocumentWorkflowStage.Quarantine,
            Checklist: new[]
            {
                new MasterDocumentChecklistInput("Structure", "Content", "Purpose section", true, "Reviewer", MasterDocumentTaskSeverity.High, 1, null)
            },
            References: new[]
            {
                new MasterDocumentReferenceInput("SAHPRA", "Regulation", "https://example.com", ReferenceVerificationStatus.Pending, null, null, 1, "{}")
            },
            Relevance: new[]
            {
                new MasterDocumentRelevanceInput("Process", "PROC-01", "Onboarding", 2, "Global", "{}")
            },
            Tags: new[] { "sop", "quality" });

        var fileBytes = new byte[] { 0x01, 0x02, 0x03 };
        await using var stream = new MemoryStream(fileBytes);
        var formFile = new FormFile(stream, 0, fileBytes.Length, "file", "upload.pdf")
        {
            Headers = new HeaderDictionary(),
            ContentType = "application/pdf"
        };

        var result = await service.IngestAsync(request, formFile, CancellationToken.None);

        var document = await context.MasterDocuments
            .Include(d => d.Versions)
                .ThenInclude(v => v.QualityChecklist)
            .Include(d => d.References)
            .Include(d => d.RelevanceLinks)
            .Include(d => d.AuditTrail)
            .SingleAsync(d => d.Id == result.DocumentId);

        Assert.Equal("Document Upload SOP", document.Title);
        Assert.Equal("SOP-QA-2025-02", document.DocNumber);
        Assert.True(document.TrainingRequired);
        Assert.NotNull(document.CurrentVersionId);

        var version = document.Versions.Single(v => v.Id == result.VersionId);
        Assert.Equal("v1.0", version.VersionLabel);
        Assert.Single(version.QualityChecklist);
        Assert.NotEmpty(version.Tasks);
        Assert.Single(document.References);
        Assert.Single(document.RelevanceLinks);
        Assert.True(storage.SavedFiles.TryGetValue(version.StoredFileName, out var stored));
        Assert.Equal("upload.pdf", stored.OriginalFileName);
    }

    [Fact]
    public async Task PromoteToMasterAsync_SetsMasterStatusAndAssignments()
    {
        await using var context = CreateContext();
        var storage = new FakeMasterDocumentStorage();
        var service = CreateService(context, storage);

        var request = new MasterDocumentIngestionRequest(
            DocumentKey: "DOC-002",
            DocNumber: "SOP-QA-2025-03",
            Title: "Promotion SOP",
            Type: "SOP",
            Owner: "QA Lead",
            Department: "Quality",
            Location: "HQ",
            TrainingRequired: true,
            ReviewCycleMonths: 12,
            InitialVersionLabel: "v1.0",
            ChangeSummary: "Initial",
            InitialStage: MasterDocumentWorkflowStage.Draft,
            Checklist: Array.Empty<MasterDocumentChecklistInput>(),
            References: Array.Empty<MasterDocumentReferenceInput>(),
            Relevance: Array.Empty<MasterDocumentRelevanceInput>(),
            Tags: Array.Empty<string>());

        await using var stream = new MemoryStream(new byte[] { 0x0A });
        var formFile = new FormFile(stream, 0, 1, "file", "promotion.pdf")
        {
            Headers = new HeaderDictionary(),
            ContentType = "application/pdf"
        };

        var ingestResult = await service.IngestAsync(request, formFile, CancellationToken.None);
        await service.SubmitForReviewAsync(ingestResult.DocumentId, ingestResult.VersionId, "QA Lead", CancellationToken.None);
        await service.RecordApprovalAsync(ingestResult.DocumentId, ingestResult.VersionId, "Reviewer", "Reviewer One", "rev-1", "{}", null, CancellationToken.None);
        await service.RecordApprovalAsync(ingestResult.DocumentId, ingestResult.VersionId, "Approver", "Approver One", "app-1", "{}", null, CancellationToken.None);

        await service.PromoteToMasterAsync(ingestResult.DocumentId, ingestResult.VersionId, DateOnly.FromDateTime(DateTime.UtcNow.Date), DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(12)), "QA Admin", CancellationToken.None);

        var document = await context.MasterDocuments
            .Include(d => d.TrainingAssignments)
            .Include(d => d.Versions)
            .SingleAsync(d => d.Id == ingestResult.DocumentId);

        Assert.Equal(MasterDocumentStatus.Master.ToString(), document.Status);
        Assert.Single(document.TrainingAssignments);

        var version = document.Versions.Single(v => v.Id == ingestResult.VersionId);
        Assert.Equal(MasterDocumentStatus.Master.ToString(), version.Status);
        Assert.True(version.ControlledCopyGenerated);
        Assert.NotNull(version.ControlledCopyGeneratedAtUtc);
    }

    [Fact]
    public async Task ListAutomationRulesAsync_ReturnsSeededRules()
    {
        await using var context = CreateContext();
        var storage = new FakeMasterDocumentStorage();
        var service = CreateService(context, storage);

        var rules = await service.ListAutomationRulesAsync(CancellationToken.None);

        Assert.NotEmpty(rules);
        Assert.True(rules.Count >= 3);
        Assert.Contains(rules, rule => string.Equals(rule.RuleKey, "promotion-master", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(rules, rule => rule.RequiresApproval);
        Assert.All(rules, rule => Assert.False(string.IsNullOrWhiteSpace(rule.Name)));
    }

    [Fact]
    public async Task DownloadTemplateAsync_UsesSeedAssetFromProvider()
    {
        await using var context = CreateContext();
        var storage = new FakeMasterDocumentStorage();
        var provider = new FakeSeedAssetProvider
        {
            TemplateFactory = _ =>
            {
                var stream = new MemoryStream(new byte[] { 0xAA, 0xBB }, writable: false);
                stream.Position = 0;
                return new SeedAsset(stream, "application/octet-stream", "seed-template.bin");
            }
        };
        var service = CreateService(context, storage, provider);

        var templates = await service.ListTemplatesAsync(CancellationToken.None);
        var firstTemplate = templates.First();
        Assert.NotNull(firstTemplate);

        var download = await service.DownloadTemplateAsync(firstTemplate.TemplateId, CancellationToken.None);

        Assert.NotNull(download);
        Assert.Equal("seed-template.bin", download!.FileName);
        Assert.Equal("application/octet-stream", download.ContentType);

        var buffer = new byte[2];
        var bytesRead = download.Content.Read(buffer, 0, buffer.Length);
        Assert.Equal(2, bytesRead);
        Assert.Equal(new byte[] { 0xAA, 0xBB }, buffer);
    }
    private static StaffSenseDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<StaffSenseDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new StaffSenseDbContext(options);
    }    private static MasterDocumentCatalogService CreateService(StaffSenseDbContext context, IMasterDocumentStorage storage, IMasterDocumentSeedAssetProvider? seedAssetProvider = null)
    {
        seedAssetProvider ??= new NoopSeedAssetProvider();
        return new MasterDocumentCatalogService(context, storage, seedAssetProvider, NullLogger<MasterDocumentCatalogService>.Instance);
    }

    private sealed class NoopSeedAssetProvider : IMasterDocumentSeedAssetProvider
    {
        public Task<SeedAsset?> TryGetTemplateAsync(MasterDocumentTemplateEntity template, string suggestedFileName, CancellationToken cancellationToken = default)
            => Task.FromResult<SeedAsset?>(null);

        public Task<SeedAsset?> TryGetVersionFileAsync(MasterDocumentEntity document, MasterDocumentVersionEntity version, MasterDocumentFileEntity file, string suggestedFileName, CancellationToken cancellationToken = default)
            => Task.FromResult<SeedAsset?>(null);
    }

    private sealed class FakeSeedAssetProvider : IMasterDocumentSeedAssetProvider
    {
        public Func<MasterDocumentTemplateEntity, SeedAsset?>? TemplateFactory { get; set; }
        public Func<MasterDocumentEntity, MasterDocumentVersionEntity, MasterDocumentFileEntity, SeedAsset?>? VersionFactory { get; set; }

        public Task<SeedAsset?> TryGetTemplateAsync(MasterDocumentTemplateEntity template, string suggestedFileName, CancellationToken cancellationToken = default)
            => Task.FromResult(TemplateFactory?.Invoke(template));

        public Task<SeedAsset?> TryGetVersionFileAsync(MasterDocumentEntity document, MasterDocumentVersionEntity version, MasterDocumentFileEntity file, string suggestedFileName, CancellationToken cancellationToken = default)
            => Task.FromResult(VersionFactory?.Invoke(document, version, file));
    }
    private sealed class FakeMasterDocumentStorage : IMasterDocumentStorage
    {
        public ConcurrentDictionary<string, StoredMasterDocumentFile> SavedFiles { get; } = new();

        public Task<StoredMasterDocumentFile> SaveAsync(string documentKey, IFormFile file, CancellationToken cancellationToken = default)
        {
            var storageKey = $"{documentKey}/{Guid.NewGuid():N}{Path.GetExtension(file.FileName)}";
            var stored = new StoredMasterDocumentFile(
                StorageKey: storageKey,
                OriginalFileName: file.FileName,
                ContentType: string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType,
                FileSizeBytes: file.Length,
                Checksum: "FAKE",
                PageCount: null,
                IsOcrAble: true);
            SavedFiles[storageKey] = stored;
            return Task.FromResult(stored);
        }

        public Task<Stream?> OpenReadAsync(string storageKey, CancellationToken cancellationToken = default)
        {
            return Task.FromResult<Stream?>(new MemoryStream());
        }
    }
}





