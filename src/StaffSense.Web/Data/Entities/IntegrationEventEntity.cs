using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class IntegrationEventEntity
{
    public int Id { get; set; }

    [Required]
    [MaxLength(64)]
    public string Channel { get; set; } = string.Empty;

    [Required]
    [MaxLength(512)]
    public string Message { get; set; } = string.Empty;

    [MaxLength(64)]
    public string ActorRole { get; set; } = string.Empty;

    public bool Success { get; set; }

    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
}
