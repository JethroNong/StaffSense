using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class MasterDocumentConformanceReportEntity
{
    [Key]
    public int MasterDocumentVersionId { get; set; }

    public MasterDocumentVersionEntity MasterDocumentVersion { get; set; } = null!;

    public decimal Score { get; set; } = 0m;

    [MaxLength(64)]
    public string Classification { get; set; } = string.Empty;

    [MaxLength(64)]
    public string RegulatoryStandard { get; set; } = "SAHPRA";

    [MaxLength(32)]
    public string Status { get; set; } = "NeedsInfo";

    [MaxLength(2048)]
    public string StructuralFindingsJson { get; set; } = "[]";

    [MaxLength(2048)]
    public string FormattingFindingsJson { get; set; } = "[]";

    [MaxLength(2048)]
    public string RegulatoryFindingsJson { get; set; } = "[]";

    [MaxLength(2048)]
    public string SuggestedFixesJson { get; set; } = "[]";

    public DateTime AnalyzedAtUtc { get; set; } = DateTime.UtcNow;
}
