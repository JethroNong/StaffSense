using System.ComponentModel.DataAnnotations;
using StaffSense.Web.Models;

namespace StaffSense.Web.Data.Entities;

public class EmployeeEntity
{
    public int Id { get; set; }

    [Required]
    [MaxLength(64)]
    public string TenantId { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    public string EmployeeId { get; set; } = string.Empty;

    [Required]
    [MaxLength(64)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(64)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(128)]
    public string EmployeeName { get; set; } = string.Empty;

    [MaxLength(256)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [MaxLength(32)]
    public string PhoneNumber { get; set; } = string.Empty;

    [MaxLength(128)]
    public string JobTitle { get; set; } = string.Empty;

    [MaxLength(64)]
    public string PrimaryRole { get; set; } = string.Empty;

    [MaxLength(64)]
    public string Department { get; set; } = string.Empty;

    [MaxLength(32)]
    public string ManagerEmployeeId { get; set; } = string.Empty;

    public EmploymentType EmploymentType { get; set; } = EmploymentType.Permanent;

    public EmploymentStatus EmploymentStatus { get; set; } = EmploymentStatus.Active;

    [MaxLength(128)]
    public string Location { get; set; } = string.Empty;

    public DateOnly? HireDate { get; set; }
        = null;

    public DateOnly? ProbationEndDate { get; set; }
        = null;

    public DateOnly? TerminationDate { get; set; }
        = null;

    public DateOnly? DateOfBirth { get; set; }
        = null;

    [MaxLength(128)]
    public string EmergencyContactName { get; set; } = string.Empty;

    [MaxLength(32)]
    public string EmergencyContactPhone { get; set; } = string.Empty;

    [MaxLength(64)]
    public string EmergencyContactRelationship { get; set; } = string.Empty;

    [MaxLength(128)]
    public string AzureAdObjectId { get; set; } = string.Empty;

    public int? JobRoleId { get; set; } = null;

    public JobRoleEntity? JobRole { get; set; }
        = null;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<LeaveBalanceEntity> LeaveBalances { get; set; } = new List<LeaveBalanceEntity>();

    public ICollection<ComplianceSnapshotEntity> Compliance { get; set; } = new List<ComplianceSnapshotEntity>();

    public ICollection<LeaveRequestEntity> LeaveRequests { get; set; } = new List<LeaveRequestEntity>();

    public ICollection<TeamCalendarEntryEntity> CalendarEntries { get; set; } = new List<TeamCalendarEntryEntity>();
}
