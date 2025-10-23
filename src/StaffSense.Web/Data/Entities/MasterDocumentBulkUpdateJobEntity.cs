using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class MasterDocumentBulkUpdateJobEntity
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public string TenantId { get; set; } = string.Empty;

    [MaxLength(128)]
    public string RequestedBy { get; set; } = string.Empty;

    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(32)]
    public string Status { get; set; } = "Pending";

    [MaxLength(2048)]
    public string ManifestPath { get; set; } = string.Empty;

    [MaxLength(4096)]
    public string DryRunReportJson { get; set; } = "{}";

    [MaxLength(2048)]
    public string ResultSummaryJson { get; set; } = "{}";

    public DateTime? CompletedAtUtc { get; set; } = null;
}
