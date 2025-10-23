using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using StaffSense.Web.Models;

namespace StaffSense.Web.Models.Employees;

public class EmployeeComplianceEditModel
{
    [Required]
    [StringLength(128)]
    public string Document { get; set; } = string.Empty;

    [StringLength(64)]
    public string Category { get; set; } = "General";

    [Range(1, 5)]
    public int Importance { get; set; } = 1;

    [Required]
    public ComplianceStatus Status { get; set; } = ComplianceStatus.Valid;

    [DataType(DataType.Date)]
    public DateOnly? IssuedDate { get; set; }
        = null;

    [DataType(DataType.Date)]
    public DateOnly? ExpiryDate { get; set; }
        = null;

    [StringLength(128)]
    public string IssuedBy { get; set; } = string.Empty;

    [StringLength(64)]
    public string ReferenceNumber { get; set; } = string.Empty;

    [StringLength(256)]
    public string Notes { get; set; } = string.Empty;

    public bool RemoveExistingFile { get; set; }
        = false;

    public IFormFile? DocumentFile { get; set; }
        = null;
}
