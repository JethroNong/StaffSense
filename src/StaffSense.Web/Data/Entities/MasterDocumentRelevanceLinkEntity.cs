using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class MasterDocumentRelevanceLinkEntity
{
    public int Id { get; set; }

    [Required]
    public int MasterDocumentId { get; set; }

    public MasterDocumentEntity MasterDocument { get; set; } = null!;

    public int? MasterDocumentVersionId { get; set; } = null;

    public MasterDocumentVersionEntity? MasterDocumentVersion { get; set; } = null;

    [Required]
    [MaxLength(48)]
    public string LinkType { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    public string TargetId { get; set; } = string.Empty;

    [Required]
    [MaxLength(256)]
    public string TargetDisplay { get; set; } = string.Empty;

    public int BacklinkCount { get; set; } = 0;

    [MaxLength(64)]
    public string AccessScope { get; set; } = "Global";

    [MaxLength(512)]
    public string MetadataJson { get; set; } = "{}";
}
