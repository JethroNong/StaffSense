using System.ComponentModel.DataAnnotations;
using StaffSense.Web.Models;

namespace StaffSense.Web.Data.Entities;

public class TeamCalendarEntryEntity
{
    public int Id { get; set; }

    [Required]
    public int EmployeeId { get; set; }

    public EmployeeEntity Employee { get; set; } = null!;

    public LeaveType LeaveType { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    [MaxLength(128)]
    public string DisplayName { get; set; } = string.Empty;

    public Guid? LeaveRequestId { get; set; }

    public LeaveRequestEntity? LeaveRequest { get; set; }
}
