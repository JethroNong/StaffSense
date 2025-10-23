using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class MasterDocumentDistributionLog
{
    public int Id { get; set; }

    public int MasterDocumentId { get; set; }

    public int MasterDocumentVersionId { get; set; }

    public string RecipientType { get; set; } = null!;

    public string RecipientReference { get; set; } = null!;

    public string Channel { get; set; } = null!;

    public string WatermarkToken { get; set; } = null!;

    public DateTime DistributedAtUtc { get; set; }

    public string? Notes { get; set; }

    public virtual MasterDocument MasterDocument { get; set; } = null!;

    public virtual MasterDocumentVersion MasterDocumentVersion { get; set; } = null!;
}
