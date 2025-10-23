using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public enum LeaveRequestAlertChannel
{
    Primary = 0,
    Parallel = 1
}

public class LeaveRequestAlertEntity
{
    public int Id { get; set; }

    public Guid LeaveRequestId { get; set; }

    public LeaveRequestEntity LeaveRequest { get; set; } = null!;

    public LeaveRequestAlertChannel Channel { get; set; } = LeaveRequestAlertChannel.Primary;

    [MaxLength(512)]
    public string Message { get; set; } = string.Empty;
}
