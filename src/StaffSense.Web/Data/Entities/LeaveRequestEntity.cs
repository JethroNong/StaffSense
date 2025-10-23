using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using StaffSense.Web.Models;

namespace StaffSense.Web.Data.Entities;

public class LeaveRequestEntity
{
    public Guid Id { get; set; }

    [Required]
    [MaxLength(64)]
    public string TenantId { get; set; } = string.Empty;

    [Required]
    public int EmployeeId { get; set; }

    public EmployeeEntity Employee { get; set; } = null!;

    public LeaveType LeaveType { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    [MaxLength(500)]
    public string Notes { get; set; } = string.Empty;

    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;

    [Precision(8, 2)]
    public decimal RequestedDays { get; set; }

    [Precision(8, 2)]
    public decimal RemainingBalance { get; set; }

    public bool IsAutoApproved { get; set; }

    public bool RequiresManagerReview { get; set; }

    [MaxLength(128)]
    public string Decision { get; set; } = string.Empty;

    [MaxLength(1024)]
    public string Rationale { get; set; } = string.Empty;

    [MaxLength(128)]
    public string Status { get; set; } = string.Empty;

    [MaxLength(128)]
    public string? ManagerDecision { get; set; }

    [MaxLength(512)]
    public string? ManagerNotes { get; set; }

    public DateTime? ResolvedAtUtc { get; set; }

    [Precision(5, 2)]
    public decimal CapacityThreshold { get; set; }

    [Precision(5, 2)]
    public decimal CalculatedCapacityPercent { get; set; }

    public string? DebugPayload { get; set; }

    public ICollection<LeaveRequestAlertEntity> Alerts { get; set; } = new List<LeaveRequestAlertEntity>();

    public ICollection<LeaveRequestAuditEntryEntity> AuditTrail { get; set; } = new List<LeaveRequestAuditEntryEntity>();

    public ICollection<LeaveRequestScenarioEntity> Scenarios { get; set; } = new List<LeaveRequestScenarioEntity>();
}
