using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class MasterDocumentConformanceReport
{
    public int MasterDocumentVersionId { get; set; }

    public decimal Score { get; set; }

    public string Classification { get; set; } = null!;

    public string RegulatoryStandard { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string StructuralFindingsJson { get; set; } = null!;

    public string FormattingFindingsJson { get; set; } = null!;

    public string RegulatoryFindingsJson { get; set; } = null!;

    public string SuggestedFixesJson { get; set; } = null!;

    public DateTime AnalyzedAtUtc { get; set; }

    public virtual MasterDocumentVersion MasterDocumentVersion { get; set; } = null!;
}
