using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Models;

public sealed class LeaveRequestForm
{
    [Required]
    public string EmployeeId { get; set; } = "E001";

    [Required]
    [Display(Name = "Employee name")]
    public string EmployeeName { get; set; } = "Alex Mokoena";

    [Display(Name = "Leave type")]
    public LeaveType LeaveType { get; set; } = LeaveType.Annual;

    [Display(Name = "Start date")]
    [DataType(DataType.Date)]
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(3));

    [Display(Name = "End date")]
    [DataType(DataType.Date)]
    public DateOnly EndDate { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(5));

    [Display(Name = "Notes")]
    [MaxLength(500)]
    public string Notes { get; set; } = string.Empty;

    public LeaveRequestInput ToInput() => new()
    {
        EmployeeId = EmployeeId,
        EmployeeName = EmployeeName,
        LeaveType = LeaveType,
        StartDate = StartDate,
        EndDate = EndDate,
        Notes = Notes
    };
}
