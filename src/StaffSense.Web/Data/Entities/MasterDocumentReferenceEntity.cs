using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class MasterDocumentReferenceEntity
{
    public int Id { get; set; }

    [Required]
    public int MasterDocumentId { get; set; }

    public MasterDocumentEntity MasterDocument { get; set; } = null!;

    [Required]
    [MaxLength(128)]
    public string SourceName { get; set; } = string.Empty;

    [MaxLength(64)]
    public string ReferenceType { get; set; } = string.Empty;

    [MaxLength(512)]
    public string? ReferenceUri { get; set; } = null;

    public DateOnly? ValidFrom { get; set; } = null;

    public DateOnly? ValidThrough { get; set; } = null;

    [MaxLength(32)]
    public string VerificationStatus { get; set; } = "Pending";

    [MaxLength(128)]
    public string? LastVerifiedBy { get; set; } = null;

    public DateTime? LastVerifiedAtUtc { get; set; } = null;

    [MaxLength(512)]
    public string? Notes { get; set; } = null;

    public int BacklinkCount { get; set; } = 0;

    [MaxLength(1024)]
    public string LinkMetadataJson { get; set; } = "{}";
}
