using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using StaffSense.Web.Models;

namespace StaffSense.Web.Data.Entities;

public class LeaveBalanceEntity
{
    public int Id { get; set; }

    [Required]
    public int EmployeeId { get; set; }

    public EmployeeEntity Employee { get; set; } = null!;

    [Required]
    public LeaveType LeaveType { get; set; }

    [Precision(8, 2)]
    public decimal TotalAllocated { get; set; }

    [Precision(8, 2)]
    public decimal Used { get; set; }

    [Precision(8, 2)]
    public decimal Pending { get; set; }

    [Precision(8, 2)]
    public decimal Remaining { get; set; }

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
