using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class MasterDocumentTaskEntity
{
    public int Id { get; set; }

    [Required]
    public int MasterDocumentVersionId { get; set; }

    public MasterDocumentVersionEntity MasterDocumentVersion { get; set; } = null!;

    [Required]
    [MaxLength(256)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(64)]
    public string Category { get; set; } = string.Empty;

    [MaxLength(32)]
    public string Severity { get; set; } = "Medium";

    [MaxLength(32)]
    public string AssignedRole { get; set; } = "Owner";

    [MaxLength(32)]
    public string Status { get; set; } = "Open";

    public DateTime? DueDateUtc { get; set; } = null;

    public DateTime? ResolvedAtUtc { get; set; } = null;

    [MaxLength(128)]
    public string? ResolvedBy { get; set; } = null;

    [MaxLength(512)]
    public string? ResolutionNotes { get; set; } = null;
}
