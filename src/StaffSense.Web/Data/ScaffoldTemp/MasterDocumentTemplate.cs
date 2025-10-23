using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class MasterDocumentTemplate
{
    public int Id { get; set; }

    public string TenantId { get; set; } = null!;

    public string TemplateKey { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string DocumentType { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string VersionLabel { get; set; } = null!;

    public string LifecycleStage { get; set; } = null!;

    public string StorageProvider { get; set; } = null!;

    public string StorageKey { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public long FileSizeBytes { get; set; }

    public string Hash { get; set; } = null!;

    public bool RequiresApproval { get; set; }

    public bool Locked { get; set; }

    public string TagsJson { get; set; } = null!;

    public string MetadataJson { get; set; } = null!;

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }

    public string UpdatedBy { get; set; } = null!;

    public DateTime UpdatedAtUtc { get; set; }
}
