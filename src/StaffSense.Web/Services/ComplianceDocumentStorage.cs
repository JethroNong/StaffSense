using System.Security.Cryptography;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using StaffSense.Web.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace StaffSense.Web.Services;

public interface IComplianceDocumentStorage
{
    Task<ComplianceDocumentInfo> SaveAsync(string employeeId, IFormFile file, CancellationToken cancellationToken = default);
    Task<Stream?> OpenReadAsync(string storageKey, CancellationToken cancellationToken = default);
    Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default);
    Task<Uri?> GetDownloadUriAsync(string storageKey, TimeSpan lifetime, CancellationToken cancellationToken = default);
}

public sealed record ComplianceDocumentInfo(
    string StorageKey,
    string OriginalFileName,
    string ContentType,
    long FileSizeBytes,
    string Provider,
    string? Checksum = null
);

public sealed class ComplianceDocumentStorageOptions
{
    public string Provider { get; set; } = ComplianceDocumentProviders.Local;
    public LocalComplianceDocumentStorageOptions Local { get; set; } = new();
    public AzureBlobComplianceDocumentStorageOptions AzureBlob { get; set; } = new();
    public TimeSpan DownloadUrlLifetime { get; set; } = TimeSpan.FromMinutes(10);
}

public sealed class LocalComplianceDocumentStorageOptions
{
    public string? RootPath { get; set; }
        = null;
}

public sealed class AzureBlobComplianceDocumentStorageOptions
{
    public string ConnectionString { get; set; } = string.Empty;
    public string ContainerName { get; set; } = "compliance-documents";
    public string? BlobPrefix { get; set; }
        = null;
    public bool CreateContainerIfNotExists { get; set; } = true;
}

public sealed class LocalComplianceDocumentStorage : IComplianceDocumentStorage
{
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<LocalComplianceDocumentStorage> _logger;
    private readonly string _rootPath;

    public LocalComplianceDocumentStorage(
        IWebHostEnvironment environment,
        ILogger<LocalComplianceDocumentStorage> logger,
        IOptions<ComplianceDocumentStorageOptions> options)
    {
        _environment = environment;
        _logger = logger;

        var localOptions = options.Value.Local;
        var rootPath = localOptions.RootPath;
        if (string.IsNullOrWhiteSpace(rootPath))
        {
            var webRoot = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
            rootPath = Path.Combine(webRoot, "uploads", "compliance");
        }

        _rootPath = Path.GetFullPath(rootPath);
        Directory.CreateDirectory(_rootPath);
    }

    public async Task<ComplianceDocumentInfo> SaveAsync(string employeeId, IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file.Length <= 0)
        {
            throw new InvalidOperationException("Uploaded file is empty");
        }

        var safeEmployeeId = SanitizeSegment(employeeId);
        var employeeDirectory = Path.Combine(_rootPath, safeEmployeeId);
        Directory.CreateDirectory(employeeDirectory);

        var extension = Path.GetExtension(file.FileName) ?? string.Empty;
        var storedFileName = $"{Guid.NewGuid():N}{extension}";
        var physicalPath = Path.Combine(employeeDirectory, storedFileName);

        await using (var stream = File.Create(physicalPath))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        var relativePath = Path.Combine(safeEmployeeId, storedFileName).Replace('\\', '/');
        _logger.LogInformation("Stored compliance document locally at {Path}", relativePath);

        return new ComplianceDocumentInfo(
            StorageKey: relativePath,
            OriginalFileName: file.FileName,
            ContentType: string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType,
            FileSizeBytes: file.Length,
            Provider: ComplianceDocumentProviders.Local,
            Checksum: ComputeChecksum(physicalPath));
    }

    public async Task<Stream?> OpenReadAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        var physicalPath = GetPhysicalPath(storageKey);
        if (!File.Exists(physicalPath))
        {
            return null;
        }

        var stream = new FileStream(physicalPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        return await Task.FromResult<Stream?>(stream);
    }

    public Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        var physicalPath = GetPhysicalPath(storageKey);
        if (File.Exists(physicalPath))
        {
            File.Delete(physicalPath);
        }

        return Task.CompletedTask;
    }

    public Task<Uri?> GetDownloadUriAsync(string storageKey, TimeSpan lifetime, CancellationToken cancellationToken = default)
        => Task.FromResult<Uri?>(null);

    private string GetPhysicalPath(string storageKey)
    {
        var safePath = storageKey.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
        var combined = Path.Combine(_rootPath, safePath);
        return combined;
    }

    private static string SanitizeSegment(string segment)
    {
        foreach (var invalid in Path.GetInvalidFileNameChars())
        {
            segment = segment.Replace(invalid, '_');
        }

        return segment.Replace("..", "_");
    }

    private static string ComputeChecksum(string path)
    {
        using var stream = File.OpenRead(path);
        using var sha = SHA256.Create();
        var hash = sha.ComputeHash(stream);
        return Convert.ToHexString(hash);
    }
}

public sealed class AzureBlobComplianceDocumentStorage : IComplianceDocumentStorage
{
    private readonly BlobContainerClient _container;
    private readonly AzureBlobComplianceDocumentStorageOptions _options;
    private readonly ILogger<AzureBlobComplianceDocumentStorage> _logger;

    public AzureBlobComplianceDocumentStorage(
        IOptions<ComplianceDocumentStorageOptions> options,
        ILogger<AzureBlobComplianceDocumentStorage> logger)
    {
        _options = options.Value.AzureBlob;
        _logger = logger;

        if (string.IsNullOrWhiteSpace(_options.ConnectionString))
        {
            throw new InvalidOperationException("Azure Blob storage connection string is not configured.");
        }

        _container = new BlobContainerClient(_options.ConnectionString, _options.ContainerName);
        if (_options.CreateContainerIfNotExists)
        {
            _container.CreateIfNotExists(PublicAccessType.None);
        }
    }

    public async Task<ComplianceDocumentInfo> SaveAsync(string employeeId, IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file.Length <= 0)
        {
            throw new InvalidOperationException("Uploaded file is empty");
        }

        var safeEmployeeId = SanitizeSegment(employeeId);
        var extension = Path.GetExtension(file.FileName) ?? string.Empty;
        var blobName = BuildBlobName(safeEmployeeId, extension);
        var blobClient = _container.GetBlobClient(blobName);

        await using var stream = file.OpenReadStream();
        var headers = new BlobHttpHeaders
        {
            ContentType = string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType
        };

        await blobClient.UploadAsync(stream, new BlobUploadOptions { HttpHeaders = headers }, cancellationToken);
        _logger.LogInformation("Uploaded compliance document to blob {Blob}", blobName);

        return new ComplianceDocumentInfo(
            StorageKey: blobName,
            OriginalFileName: file.FileName,
            ContentType: headers.ContentType,
            FileSizeBytes: file.Length,
            Provider: ComplianceDocumentProviders.AzureBlob);
    }

    public async Task<Stream?> OpenReadAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        var blobClient = _container.GetBlobClient(storageKey);
        if (!await blobClient.ExistsAsync(cancellationToken))
        {
            return null;
        }

        var download = await blobClient.DownloadStreamingAsync(cancellationToken: cancellationToken);
        return download.Value.Content;
    }

    public async Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        var blobClient = _container.GetBlobClient(storageKey);
        await blobClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);
    }

    public Task<Uri?> GetDownloadUriAsync(string storageKey, TimeSpan lifetime, CancellationToken cancellationToken = default)
    {
        var blobClient = _container.GetBlobClient(storageKey);
        if (!blobClient.CanGenerateSasUri)
        {
            return Task.FromResult<Uri?>(null);
        }

        var sasBuilder = new BlobSasBuilder(BlobSasPermissions.Read, DateTimeOffset.UtcNow.Add(lifetime))
        {
            BlobContainerName = _container.Name,
            BlobName = blobClient.Name
        };

        var sasUri = blobClient.GenerateSasUri(sasBuilder);
        return Task.FromResult<Uri?>(sasUri);
    }

    private string BuildBlobName(string employeeId, string extension)
    {
        var prefix = string.IsNullOrWhiteSpace(_options.BlobPrefix) ? string.Empty : _options.BlobPrefix.Trim('/') + "/";
        return $"{prefix}{employeeId}/{Guid.NewGuid():N}{extension}";
    }

    private static string SanitizeSegment(string segment)
    {
        foreach (var invalid in Path.GetInvalidFileNameChars())
        {
            segment = segment.Replace(invalid, '-');
        }

        return segment.Replace("..", "-");
    }
}

