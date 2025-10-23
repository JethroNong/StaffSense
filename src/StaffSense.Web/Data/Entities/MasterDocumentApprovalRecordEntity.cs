using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class MasterDocumentApprovalRecordEntity
{
    public int Id { get; set; }

    [Required]
    public int MasterDocumentVersionId { get; set; }

    public MasterDocumentVersionEntity MasterDocumentVersion { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    public string Role { get; set; } = "Reviewer";

    [Required]
    [MaxLength(128)]
    public string UserName { get; set; } = string.Empty;

    [MaxLength(128)]
    public string? UserId { get; set; } = null;

    public DateTime SignedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(128)]
    public string SignatureEnvelopeId { get; set; } = string.Empty;

    [MaxLength(2048)]
    public string ChecklistSnapshotJson { get; set; } = "{}";

    [MaxLength(512)]
    public string? Notes { get; set; } = null;
}
