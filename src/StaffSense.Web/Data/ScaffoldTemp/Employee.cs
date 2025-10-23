using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class Employee
{
    public int Id { get; set; }

    public string TenantId { get; set; } = null!;

    public string EmployeeId { get; set; } = null!;

    public string EmployeeName { get; set; } = null!;

    public string PrimaryRole { get; set; } = null!;

    public string Department { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public string AzureAdObjectId { get; set; } = null!;

    public DateOnly? DateOfBirth { get; set; }

    public string Email { get; set; } = null!;

    public string EmergencyContactName { get; set; } = null!;

    public string EmergencyContactPhone { get; set; } = null!;

    public string EmergencyContactRelationship { get; set; } = null!;

    public int EmploymentStatus { get; set; }

    public int EmploymentType { get; set; }

    public string FirstName { get; set; } = null!;

    public DateOnly? HireDate { get; set; }

    public string JobTitle { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Location { get; set; } = null!;

    public string ManagerEmployeeId { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public DateOnly? ProbationEndDate { get; set; }

    public DateOnly? TerminationDate { get; set; }

    public int? JobRoleId { get; set; }

    public virtual ICollection<ComplianceSnapshot> ComplianceSnapshots { get; set; } = new List<ComplianceSnapshot>();

    public virtual JobRole? JobRole { get; set; }

    public virtual ICollection<LeaveBalance> LeaveBalances { get; set; } = new List<LeaveBalance>();

    public virtual ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();

    public virtual ICollection<TeamCalendarEntry> TeamCalendarEntries { get; set; } = new List<TeamCalendarEntry>();
}
