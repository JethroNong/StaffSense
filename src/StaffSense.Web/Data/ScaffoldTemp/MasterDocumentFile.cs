using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class MasterDocumentFile
{
    public int Id { get; set; }

    public int MasterDocumentVersionId { get; set; }

    public string StorageProvider { get; set; } = null!;

    public string StorageKey { get; set; } = null!;

    public string MimeType { get; set; } = null!;

    public long FileSizeBytes { get; set; }

    public int? PageCount { get; set; }

    public bool IsOcrAble { get; set; }

    public string VirusScanStatus { get; set; } = null!;

    public string Checksum { get; set; } = null!;

    public string? Notes { get; set; }

    public virtual MasterDocumentVersion MasterDocumentVersion { get; set; } = null!;
}
