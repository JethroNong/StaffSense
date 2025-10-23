using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using StaffSense.Web.Data;
using StaffSense.Web.Data.Entities;
using StaffSense.Web.Models;
using StaffSense.Web.Models.MasterDocuments;
using StaffSense.Web.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=StaffSenseDemo;Trusted_Connection=True;MultipleActiveResultSets=true;Encrypt=False";
}

// Add services to the container.
builder.Services.AddDbContext<StaffSenseDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddScoped<IDemoDataProvider, DemoDataProvider>();
builder.Services.AddScoped<ILeaveRequestEvaluator, DemoLeaveRequestEvaluator>();
builder.Services.AddScoped<IComplianceSummaryService, ComplianceSummaryService>();
builder.Services.Configure<ComplianceDocumentStorageOptions>(builder.Configuration.GetSection("ComplianceStorage"));
builder.Services.Configure<ComplianceExpiryMonitorOptions>(builder.Configuration.GetSection("ComplianceExpiry"));
builder.Services.Configure<MasterDocumentStorageOptions>(builder.Configuration.GetSection("MasterDocuments:Storage"));
builder.Services.AddSingleton<IComplianceDocumentStorage>(sp =>
{
    var options = sp.GetRequiredService<IOptions<ComplianceDocumentStorageOptions>>();
    var provider = options.Value.Provider ?? ComplianceDocumentProviders.Local;

    return provider.Equals(ComplianceDocumentProviders.AzureBlob, StringComparison.OrdinalIgnoreCase)
        ? ActivatorUtilities.CreateInstance<AzureBlobComplianceDocumentStorage>(sp)
        : ActivatorUtilities.CreateInstance<LocalComplianceDocumentStorage>(sp);
});
builder.Services.AddSingleton<IMasterDocumentStorage>(sp =>
{
    // Currently only local storage is implemented; extend here for cloud storage later.
    return ActivatorUtilities.CreateInstance<LocalMasterDocumentStorage>(sp);
});
builder.Services.AddSingleton<IMasterDocumentSeedAssetProvider, MasterDocumentSeedAssetProvider>();
builder.Services.AddSingleton<IComplianceNotificationDispatcher, LoggingComplianceNotificationDispatcher>();
builder.Services.AddHostedService<ComplianceExpiryMonitor>();
builder.Services.AddScoped<IAnalyticsPulseService, AnalyticsPulseService>();
builder.Services.AddScoped<IMasterDocumentCatalogService, MasterDocumentCatalogService>();
builder.Services.AddScoped<IAdminConsoleService, AdminConsoleService>();
builder.Services.AddScoped<IEmployeeDirectoryService, EmployeeDirectoryService>();
builder.Services.AddSingleton<IDemoUserContext, DemoUserContext>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IIntegrationSimulator, IntegrationSimulator>();
builder.Services.AddRazorPages();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddHostedService<StaffSenseDbSeeder>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

var masterDocumentApi = app.MapGroup("/api/master-documents");

masterDocumentApi.MapPost("/upload", async (MasterDocumentUploadDto dto, IMasterDocumentCatalogService service, CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(dto.Base64Content))
    {
        return Results.BadRequest("Base64Content is required.");
    }

    byte[] fileBytes;
    try
    {
        fileBytes = Convert.FromBase64String(dto.Base64Content);
    }
    catch (FormatException)
    {
        return Results.BadRequest("Base64Content is invalid.");
    }

    await using var stream = new MemoryStream(fileBytes);
    var formFile = new FormFile(stream, 0, fileBytes.Length, "file", dto.FileName)
    {
        Headers = new HeaderDictionary(),
        ContentType = string.IsNullOrWhiteSpace(dto.ContentType) ? "application/octet-stream" : dto.ContentType
    };

    var request = new MasterDocumentIngestionRequest(
        DocumentKey: dto.DocumentKey,
        DocNumber: dto.DocNumber,
        Title: dto.Title,
        Type: dto.Type,
        Owner: dto.Owner,
        Department: dto.Department,
        Location: dto.Location,
        TrainingRequired: dto.TrainingRequired,
        ReviewCycleMonths: dto.ReviewCycleMonths,
        InitialVersionLabel: dto.InitialVersionLabel,
        ChangeSummary: dto.ChangeSummary,
        InitialStage: dto.InitialStage,
        Checklist: dto.Checklist.Select(c => new MasterDocumentChecklistInput(
            ChecklistName: c.ChecklistName,
            Category: c.Category,
            Item: c.Item,
            IsMandatory: c.IsMandatory,
            RequiredRole: c.RequiredRole,
            Severity: c.Severity,
            Sequence: c.Sequence,
            Notes: c.Notes)).ToArray(),
        References: dto.References.Select(r => new MasterDocumentReferenceInput(
            SourceName: r.SourceName,
            ReferenceType: r.ReferenceType,
            ReferenceUri: r.ReferenceUri,
            VerificationStatus: r.VerificationStatus,
            ValidThrough: r.ValidThrough,
            Notes: r.Notes,
            BacklinkCount: r.BacklinkCount,
            LinkMetadataJson: r.LinkMetadataJson)).ToArray(),
        Relevance: dto.Relevance.Select(r => new MasterDocumentRelevanceInput(
            LinkType: r.LinkType,
            TargetId: string.IsNullOrWhiteSpace(r.TargetId) ? Guid.NewGuid().ToString("N") : r.TargetId,
            TargetDisplay: r.TargetDisplay,
            BacklinkCount: r.BacklinkCount,
            AccessScope: r.AccessScope,
            MetadataJson: r.MetadataJson)).ToArray(),
        Tags: dto.Tags ?? Array.Empty<string>());

    var result = await service.IngestAsync(request, formFile, cancellationToken);
    return Results.Created($"/api/master-documents/{result.DocumentId}", result);
});

masterDocumentApi.MapGet("/{documentId:int}", async (int documentId, IMasterDocumentCatalogService service, CancellationToken cancellationToken) =>
{
    var detail = await service.GetDocumentAsync(documentId, cancellationToken);
    return detail is null ? Results.NotFound() : Results.Ok(detail);
});

masterDocumentApi.MapGet("/search", async (IMasterDocumentCatalogService service, CancellationToken cancellationToken) =>
{
    var dashboard = await service.GetDashboardAsync(cancellationToken);
    return Results.Ok(dashboard);
});

masterDocumentApi.MapPost("/{documentId:int}/versions/{versionId:int}/analyze", async (int documentId, int versionId, IMasterDocumentCatalogService service, CancellationToken cancellationToken) =>
{
    var detail = await service.TriggerAnalysisAsync(documentId, versionId, cancellationToken);
    return detail is null ? Results.NotFound() : Results.Ok(detail);
});

masterDocumentApi.MapPost("/{documentId:int}/submit-review", async (int documentId, SubmitReviewRequest request, IMasterDocumentCatalogService service, CancellationToken cancellationToken) =>
{
    var detail = await service.SubmitForReviewAsync(documentId, request.VersionId, request.Actor, cancellationToken);
    return detail is null ? Results.NotFound() : Results.Ok(detail);
});

masterDocumentApi.MapPost("/{documentId:int}/versions/{versionId:int}/approve", async (int documentId, int versionId, ApprovalRequest request, IMasterDocumentCatalogService service, CancellationToken cancellationToken) =>
{
    var detail = await service.RecordApprovalAsync(documentId, versionId, request.Role, request.Actor, request.ActorId, request.ChecklistSnapshotJson, request.Notes, cancellationToken);
    return detail is null ? Results.NotFound() : Results.Ok(detail);
});

masterDocumentApi.MapPost("/{documentId:int}/promote", async (int documentId, PromoteRequest request, IMasterDocumentCatalogService service, CancellationToken cancellationToken) =>
{
    await service.PromoteToMasterAsync(documentId, request.VersionId, request.EffectiveDate, request.NextReviewDate, request.Actor, cancellationToken);
    return Results.NoContent();
});

masterDocumentApi.MapPost("/{documentId:int}/archive", async (int documentId, ArchiveRequest request, IMasterDocumentCatalogService service, CancellationToken cancellationToken) =>
{
    await service.ArchiveDocumentAsync(documentId, request.Reason, request.Actor, cancellationToken);
    return Results.NoContent();
});

masterDocumentApi.MapGet("/{documentId:int}/controlled-copy", async (int documentId, StaffSenseDbContext dbContext, IMasterDocumentStorage storage, IMasterDocumentSeedAssetProvider seedAssetProvider, CancellationToken cancellationToken) =>
{
    var doc = await dbContext.MasterDocuments
        .Include(d => d.CurrentVersion)
            .ThenInclude(v => v!.Files)
        .FirstOrDefaultAsync(d => d.Id == documentId, cancellationToken);

    if (doc?.CurrentVersion is null)
    {
        return Results.NotFound();
    }

    var file = doc.CurrentVersion.Files.FirstOrDefault();
    if (file is null)
    {
        return Results.NotFound();
    }

    var downloadName = string.IsNullOrWhiteSpace(doc.CurrentVersion.OriginalFileName)
        ? file.StorageKey
        : doc.CurrentVersion.OriginalFileName;

    if (string.Equals(file.StorageProvider, "Seed", StringComparison.OrdinalIgnoreCase))
    {
        var asset = await seedAssetProvider.TryGetVersionFileAsync(doc, doc.CurrentVersion, file, downloadName, cancellationToken);
        if (asset is not null)
        {
            return Results.File(asset.Content, asset.ContentType, asset.FileName);
        }
    }

    var stream = await storage.OpenReadAsync(file.StorageKey, cancellationToken);
    return stream is null
        ? Results.NotFound()
        : Results.Stream(stream, file.MimeType, downloadName);
});

masterDocumentApi.MapPost("/{documentId:int}/relevance-links", async (int documentId, RelevanceLinkRequest request, StaffSenseDbContext dbContext, CancellationToken cancellationToken) =>
{
    var document = await dbContext.MasterDocuments.FindAsync(new object?[] { documentId }, cancellationToken);
    if (document is null)
    {
        return Results.NotFound();
    }

    MasterDocumentVersionEntity? version = null;
    if (request.VersionId.HasValue)
    {
        version = await dbContext.MasterDocumentVersions.FirstOrDefaultAsync(v => v.Id == request.VersionId.Value && v.MasterDocumentId == documentId, cancellationToken);
        if (version is null)
        {
            return Results.NotFound();
        }
    }

    var entity = new MasterDocumentRelevanceLinkEntity
    {
        MasterDocumentId = documentId,
        MasterDocumentVersionId = version?.Id,
        LinkType = request.LinkType,
        TargetId = request.TargetId,
        TargetDisplay = request.TargetDisplay,
        BacklinkCount = request.BacklinkCount,
        AccessScope = request.AccessScope,
        MetadataJson = request.MetadataJson
    };

    dbContext.MasterDocumentRelevanceLinks.Add(entity);
    await dbContext.SaveChangesAsync(cancellationToken);
    return Results.Ok(entity.Id);
});

masterDocumentApi.MapDelete("/relevance-links/{linkId:int}", async (int linkId, StaffSenseDbContext dbContext, CancellationToken cancellationToken) =>
{
    var link = await dbContext.MasterDocumentRelevanceLinks.FindAsync(new object?[] { linkId }, cancellationToken);
    if (link is null)
    {
        return Results.NotFound();
    }

    dbContext.MasterDocumentRelevanceLinks.Remove(link);
    await dbContext.SaveChangesAsync(cancellationToken);
    return Results.NoContent();
});

masterDocumentApi.MapPost("/bulk-update/dry-run", async (BulkUpdateManifestDto manifest, CancellationToken cancellationToken) =>
{
    var preview = manifest.Patches.Select((patch, index) => new
    {
        Index = index,
        patch.DocumentId,
        Messages = new[]
        {
            patch.Owner is not null ? $"Owner ? {patch.Owner}" : null,
            patch.Department is not null ? $"Department ? {patch.Department}" : null,
            patch.NextReviewDate is not null ? $"Next review ? {patch.NextReviewDate}" : null,
            patch.TrainingRequired.HasValue ? $"TrainingRequired ? {patch.TrainingRequired}" : null,
            patch.Tags.Any() ? $"Tags ? [{string.Join(", ", patch.Tags)}]" : null
        }.Where(m => m is not null).ToArray()
    }).ToArray();

    await Task.CompletedTask;
    return Results.Ok(new { manifest.Patches.Count, Preview = preview });
});

masterDocumentApi.MapGet("/templates/{templateId:int}/download", async (int templateId, IMasterDocumentCatalogService service, CancellationToken cancellationToken) =>
{
    var download = await service.DownloadTemplateAsync(templateId, cancellationToken);
    if (download is null)
    {
        return Results.NotFound();
    }

    return Results.File(download.Content, download.ContentType, download.FileName);
});
masterDocumentApi.MapPost("/bulk-update/commit", async (BulkUpdateManifestDto manifest, StaffSenseDbContext dbContext, CancellationToken cancellationToken) =>
{
    foreach (var patch in manifest.Patches)
    {
        var doc = await dbContext.MasterDocuments.FirstOrDefaultAsync(d => d.Id == patch.DocumentId, cancellationToken);
        if (doc is null)
        {
            continue;
        }

        if (!string.IsNullOrWhiteSpace(patch.Owner))
        {
            doc.Owner = patch.Owner;
        }

        if (!string.IsNullOrWhiteSpace(patch.Department))
        {
            doc.Department = patch.Department;
        }

        if (patch.NextReviewDate is not null)
        {
            doc.NextReviewDate = patch.NextReviewDate;
        }

        if (patch.TrainingRequired.HasValue)
        {
            doc.TrainingRequired = patch.TrainingRequired.Value;
        }

        if (patch.Tags.Any())
        {
            doc.TagsJson = JsonSerializer.Serialize(patch.Tags);
        }
    }

    await dbContext.SaveChangesAsync(cancellationToken);
    return Results.Ok(new { Updated = manifest.Patches.Count });
});

app.Run();








