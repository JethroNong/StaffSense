using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class MasterDocumentQualityChecklistEntity
{
    public int Id { get; set; }

    [Required]
    public int MasterDocumentVersionId { get; set; }

    public MasterDocumentVersionEntity MasterDocumentVersion { get; set; } = null!;

    [Required]
    [MaxLength(128)]
    public string ChecklistName { get; set; } = string.Empty;

    [MaxLength(64)]
    public string Category { get; set; } = string.Empty;

    [Required]
    [MaxLength(256)]
    public string Item { get; set; } = string.Empty;

    public bool IsMandatory { get; set; } = true;

    [MaxLength(32)]
    public string? RequiredRole { get; set; } = null;

    [MaxLength(32)]
    public string Severity { get; set; } = "Medium";

    public int Sequence { get; set; } = 0;

    public bool IsCompleted { get; set; } = false;

    [MaxLength(128)]
    public string? CompletedBy { get; set; } = null;

    public DateTime? CompletedAtUtc { get; set; } = null;

    [MaxLength(512)]
    public string? Notes { get; set; } = null;
}
