using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class MasterDocumentRelevanceLink
{
    public int Id { get; set; }

    public int MasterDocumentId { get; set; }

    public int? MasterDocumentVersionId { get; set; }

    public string LinkType { get; set; } = null!;

    public string TargetId { get; set; } = null!;

    public string TargetDisplay { get; set; } = null!;

    public int BacklinkCount { get; set; }

    public string AccessScope { get; set; } = null!;

    public string MetadataJson { get; set; } = null!;

    public virtual MasterDocument MasterDocument { get; set; } = null!;

    public virtual MasterDocumentVersion? MasterDocumentVersion { get; set; }
}
