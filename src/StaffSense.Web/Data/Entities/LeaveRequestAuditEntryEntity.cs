using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class LeaveRequestAuditEntryEntity
{
    public int Id { get; set; }

    public Guid LeaveRequestId { get; set; }

    public LeaveRequestEntity LeaveRequest { get; set; } = null!;

    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(64)]
    public string Source { get; set; } = string.Empty;

    [MaxLength(128)]
    public string Action { get; set; } = string.Empty;

    [MaxLength(1024)]
    public string Details { get; set; } = string.Empty;
}
