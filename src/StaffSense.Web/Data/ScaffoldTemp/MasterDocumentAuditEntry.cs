using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class MasterDocumentAuditEntry
{
    public int Id { get; set; }

    public int MasterDocumentId { get; set; }

    public int? MasterDocumentVersionId { get; set; }

    public string Action { get; set; } = null!;

    public string Actor { get; set; } = null!;

    public DateTime TimestampUtc { get; set; }

    public string? Channel { get; set; }

    public string? Notes { get; set; }

    public string? CorrelationId { get; set; }

    public string EntryHash { get; set; } = null!;

    public string MetadataJson { get; set; } = null!;

    public string? PreviousHash { get; set; }

    public virtual MasterDocument MasterDocument { get; set; } = null!;

    public virtual MasterDocumentVersion? MasterDocumentVersion { get; set; }
}
