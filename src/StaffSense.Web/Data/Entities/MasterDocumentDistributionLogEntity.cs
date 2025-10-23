using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class MasterDocumentDistributionLogEntity
{
    public int Id { get; set; }

    [Required]
    public int MasterDocumentId { get; set; }

    public MasterDocumentEntity MasterDocument { get; set; } = null!;

    [Required]
    public int MasterDocumentVersionId { get; set; }

    public MasterDocumentVersionEntity MasterDocumentVersion { get; set; } = null!;

    [MaxLength(64)]
    public string RecipientType { get; set; } = string.Empty;

    [MaxLength(128)]
    public string RecipientReference { get; set; } = string.Empty;

    [MaxLength(64)]
    public string Channel { get; set; } = string.Empty;

    [MaxLength(128)]
    public string WatermarkToken { get; set; } = string.Empty;

    public DateTime DistributedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(512)]
    public string? Notes { get; set; } = null;
}
