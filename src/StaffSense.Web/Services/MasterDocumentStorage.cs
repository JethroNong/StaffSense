using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace StaffSense.Web.Services;

public interface IMasterDocumentStorage
{
    Task<StoredMasterDocumentFile> SaveAsync(string documentKey, IFormFile file, CancellationToken cancellationToken = default);
    Task<Stream?> OpenReadAsync(string storageKey, CancellationToken cancellationToken = default);
}

public sealed record StoredMasterDocumentFile(
    string StorageKey,
    string OriginalFileName,
    string ContentType,
    long FileSizeBytes,
    string Checksum,
    int? PageCount,
    bool IsOcrAble
);

public sealed class MasterDocumentStorageOptions
{
    public string? RootPath { get; set; }
        = null;
}

public sealed class LocalMasterDocumentStorage : IMasterDocumentStorage
{
    private readonly string _rootPath;
    private readonly ILogger<LocalMasterDocumentStorage> _logger;

    public LocalMasterDocumentStorage(
        IWebHostEnvironment environment,
        ILogger<LocalMasterDocumentStorage> logger,
        IOptions<MasterDocumentStorageOptions> options)
    {
        _logger = logger;
        var candidate = options.Value.RootPath;
        if (string.IsNullOrWhiteSpace(candidate))
        {
            var webRoot = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
            candidate = Path.Combine(webRoot, "uploads", "masterdocs");
        }

        _rootPath = Path.GetFullPath(candidate);
        Directory.CreateDirectory(_rootPath);
    }

    public async Task<StoredMasterDocumentFile> SaveAsync(string documentKey, IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file.Length <= 0)
        {
            throw new InvalidOperationException("Uploaded file is empty");
        }

        var safeKey = Sanitize(documentKey);
        var directory = Path.Combine(_rootPath, safeKey);
        Directory.CreateDirectory(directory);

        var extension = Path.GetExtension(file.FileName) ?? string.Empty;
        var storedFileName = $"{Guid.NewGuid():N}{extension}";
        var physicalPath = Path.Combine(directory, storedFileName);

        await using (var output = File.Create(physicalPath))
        {
            await file.CopyToAsync(output, cancellationToken);
        }

        var checksum = await ComputeChecksumAsync(physicalPath, cancellationToken);
        var relativePath = Path.Combine(safeKey, storedFileName).Replace('\\', '/');
        var contentType = string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType;
        var pageCount = TryEstimatePageCount(extension, physicalPath);
        var isOcrAble = IsOcrFriendly(contentType, extension);

        _logger.LogInformation("Stored master document file at {Path}", relativePath);

        return new StoredMasterDocumentFile(
            StorageKey: relativePath,
            OriginalFileName: file.FileName,
            ContentType: contentType,
            FileSizeBytes: file.Length,
            Checksum: checksum,
            PageCount: pageCount,
            IsOcrAble: isOcrAble);
    }

    public async Task<Stream?> OpenReadAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        var path = GetPhysicalPath(storageKey);
        if (!File.Exists(path))
        {
            return null;
        }

        var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        return await Task.FromResult<Stream?>(stream);
    }

    private static bool IsOcrFriendly(string contentType, string extension)
    {
        if (contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return contentType.Contains("word", StringComparison.OrdinalIgnoreCase) ||
               contentType.Contains("text", StringComparison.OrdinalIgnoreCase) ||
               contentType.Contains("powerpoint", StringComparison.OrdinalIgnoreCase);
    }

    private static int? TryEstimatePageCount(string extension, string physicalPath)
    {
        if (!string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        try
        {
            using var stream = File.OpenRead(physicalPath);
            using var reader = new StreamReader(stream);
            var text = reader.ReadToEnd();
            var count = text.Split("/Type /Page", StringSplitOptions.None).Length - 1;
            return count > 0 ? count : null;
        }
        catch
        {
            return null;
        }
    }

    private string GetPhysicalPath(string storageKey)
    {
        var safeKey = storageKey.Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.Combine(_rootPath, safeKey);
        return Path.GetFullPath(fullPath);
    }

    private static string Sanitize(string value)
    {
        foreach (var invalid in Path.GetInvalidFileNameChars())
        {
            value = value.Replace(invalid, '_');
        }

        return value.Replace("..", "_");
    }

    private static async Task<string> ComputeChecksumAsync(string path, CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(path);
        using var sha = System.Security.Cryptography.SHA256.Create();
        var hash = await Task.Run(() => sha.ComputeHash(stream), cancellationToken);
        return Convert.ToHexString(hash);
    }
}
