using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class MasterDocumentAuditEntryEntity
{
    public int Id { get; set; }

    [Required]
    public int MasterDocumentId { get; set; }

    public MasterDocumentEntity MasterDocument { get; set; } = null!;

    public int? MasterDocumentVersionId { get; set; } = null;

    public MasterDocumentVersionEntity? MasterDocumentVersion { get; set; } = null;

    [Required]
    [MaxLength(64)]
    public string Action { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    public string Actor { get; set; } = string.Empty;

    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(256)]
    public string? Channel { get; set; } = null;

    [MaxLength(512)]
    public string? Notes { get; set; } = null;

    [MaxLength(128)]
    public string? CorrelationId { get; set; } = null;

    [MaxLength(2048)]
    public string MetadataJson { get; set; } = "{}";

    [MaxLength(128)]
    public string? PreviousHash { get; set; } = null;

    [Required]
    [MaxLength(128)]
    public string EntryHash { get; set; } = string.Empty;
}
