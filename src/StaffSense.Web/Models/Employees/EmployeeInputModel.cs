using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using StaffSense.Web.Data.Entities;

namespace StaffSense.Web.Models.Employees;

public class EmployeeInputModel
{
    [Required]
    [MaxLength(32)]
    [Display(Name = "Employee ID")]
    public string EmployeeId { get; set; } = string.Empty;

    [Required]
    [MaxLength(64)]
    [Display(Name = "First name")]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(64)]
    [Display(Name = "Last name")]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [MaxLength(256)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Phone]
    [Display(Name = "Phone number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [MaxLength(128)]
    [Display(Name = "Job title")]
    public string JobTitle { get; set; } = string.Empty;

    [MaxLength(64)]
    [Display(Name = "Primary role")]
    public string PrimaryRole { get; set; } = string.Empty;

    [Display(Name = "Job role template")]
    public int? JobRoleId { get; set; }
        = null;

    [MaxLength(64)]
    public string Department { get; set; } = string.Empty;

    [MaxLength(32)]
    [Display(Name = "Manager")]
    public string? ManagerEmployeeId { get; set; }
        = string.Empty;

    [Display(Name = "Employment type")]
    public EmploymentType EmploymentType { get; set; } = EmploymentType.Permanent;

    [Display(Name = "Employment status")]
    public EmploymentStatus EmploymentStatus { get; set; } = EmploymentStatus.Active;

    [MaxLength(128)]
    public string Location { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Hire date")]
    public DateOnly? HireDate { get; set; }
        = null;

    [DataType(DataType.Date)]
    [Display(Name = "Probation end date")]
    public DateOnly? ProbationEndDate { get; set; }
        = null;

    [DataType(DataType.Date)]
    [Display(Name = "Termination date")]
    public DateOnly? TerminationDate { get; set; }
        = null;

    [DataType(DataType.Date)]
    [Display(Name = "Date of birth")]
    public DateOnly? DateOfBirth { get; set; }
        = null;

    [MaxLength(128)]
    [Display(Name = "Emergency contact name")]
    public string EmergencyContactName { get; set; } = string.Empty;

    [MaxLength(32)]
    [Phone]
    [Display(Name = "Emergency contact phone")]
    public string EmergencyContactPhone { get; set; } = string.Empty;

    [MaxLength(64)]
    [Display(Name = "Emergency contact relationship")]
    public string EmergencyContactRelationship { get; set; } = string.Empty;

    [HiddenInput(DisplayValue = false)]
    public string AzureAdObjectId { get; set; } = string.Empty;

    public static EmployeeInputModel FromEntity(EmployeeEntity entity)
        => new()
        {
            EmployeeId = entity.EmployeeId,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            Email = entity.Email,
            PhoneNumber = entity.PhoneNumber,
            JobTitle = entity.JobTitle,
            PrimaryRole = string.IsNullOrWhiteSpace(entity.PrimaryRole) ? (entity.JobRole?.Name ?? string.Empty) : entity.PrimaryRole,
            Department = entity.Department,
            JobRoleId = entity.JobRoleId,
            ManagerEmployeeId = string.IsNullOrWhiteSpace(entity.ManagerEmployeeId) ? string.Empty : entity.ManagerEmployeeId,
            EmploymentType = entity.EmploymentType,
            EmploymentStatus = entity.EmploymentStatus,
            Location = entity.Location,
            HireDate = entity.HireDate,
            ProbationEndDate = entity.ProbationEndDate,
            TerminationDate = entity.TerminationDate,
            DateOfBirth = entity.DateOfBirth,
            EmergencyContactName = entity.EmergencyContactName,
            EmergencyContactPhone = entity.EmergencyContactPhone,
            EmergencyContactRelationship = entity.EmergencyContactRelationship,
            AzureAdObjectId = entity.AzureAdObjectId
        };
}


