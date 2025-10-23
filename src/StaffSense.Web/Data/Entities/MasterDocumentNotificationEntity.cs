using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class MasterDocumentNotificationEntity
{
    public int Id { get; set; }

    [Required]
    public int MasterDocumentId { get; set; }

    public MasterDocumentEntity MasterDocument { get; set; } = null!;

    public int? MasterDocumentVersionId { get; set; } = null;

    public MasterDocumentVersionEntity? MasterDocumentVersion { get; set; } = null;

    [MaxLength(64)]
    public string NotificationType { get; set; } = string.Empty;

    [MaxLength(32)]
    public string Status { get; set; } = "Pending";

    [MaxLength(128)]
    public string Recipient { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? DispatchedAtUtc { get; set; } = null;

    [MaxLength(2048)]
    public string PayloadJson { get; set; } = "{}";
}
