using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class MasterDocumentReference
{
    public int Id { get; set; }

    public int MasterDocumentId { get; set; }

    public string SourceName { get; set; } = null!;

    public string ReferenceType { get; set; } = null!;

    public string? ReferenceUri { get; set; }

    public DateOnly? ValidFrom { get; set; }

    public DateOnly? ValidThrough { get; set; }

    public string VerificationStatus { get; set; } = null!;

    public string? LastVerifiedBy { get; set; }

    public DateTime? LastVerifiedAtUtc { get; set; }

    public string? Notes { get; set; }

    public int BacklinkCount { get; set; }

    public string LinkMetadataJson { get; set; } = null!;

    public virtual MasterDocument MasterDocument { get; set; } = null!;
}
