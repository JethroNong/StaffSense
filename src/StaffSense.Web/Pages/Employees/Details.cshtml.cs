using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StaffSense.Web.Data;
using StaffSense.Web.Models;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Employees;

public class DetailsModel : PageModel
{
    private const string DefaultTenantId = "demo";
    private readonly StaffSenseDbContext _dbContext;
    private readonly IDemoUserContext _userContext;
    private readonly IEmployeeDirectoryService _employeeService;
    private readonly int _expiryLeadDays;

    public DetailsModel(
        StaffSenseDbContext dbContext,
        IDemoUserContext userContext,
        IEmployeeDirectoryService employeeService,
        IOptions<ComplianceExpiryMonitorOptions> expiryOptions)
    {
        _dbContext = dbContext;
        _userContext = userContext;
        _employeeService = employeeService;
        var configuredDays = expiryOptions.Value.ExpiryLeadDays;
        _expiryLeadDays = configuredDays <= 0 ? 30 : configuredDays;
    }

    public Data.Entities.EmployeeEntity Employee { get; private set; } = new();

    public ComplianceStatus ComplianceStatus { get; private set; } = ComplianceStatus.Valid;

    public string PrimaryRole { get; private set; } = string.Empty;

    public string? JobRoleName { get; private set; }
        = null;

    public IReadOnlyCollection<JobRoleRequirementStatus> RoleRequirements { get; private set; }
        = Array.Empty<JobRoleRequirementStatus>();

    public bool HasComplianceRecords => Employee.Compliance?.Any() ?? false;

    public bool HasLeaveBalanceRecords => Employee.LeaveBalances?.Any(b => b.TotalAllocated > 0 || b.Used > 0 || b.Pending > 0) ?? false;

    [TempData]
    public string? StatusMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public IActionResult OnGet(string id)
    {
        if (!EnsureLoggedIn(out var redirect))
        {
            return redirect!;
        }

        var employee = _dbContext.Employees
            .AsNoTracking()
            .Include(e => e.JobRole)
                .ThenInclude(r => r!.Requirements)
            .Include(e => e.Compliance)
            .Include(e => e.LeaveBalances)
            .Where(e => e.TenantId == DefaultTenantId)
            .FirstOrDefault(e => e.EmployeeId == id);

        if (employee is null)
        {
            return RedirectToPage("Index");
        }

        Employee = employee;
        JobRoleName = employee.JobRole?.Name;
        RoleRequirements = BuildRoleRequirementStatuses(employee);
        PrimaryRole = JobRoleName ?? (string.IsNullOrWhiteSpace(employee.PrimaryRole) ? "Employee" : employee.PrimaryRole);
        ComplianceStatus = DetermineStatus(employee.Compliance, RoleRequirements);
        return Page();
    }

    public async Task<IActionResult> OnPostDeactivateAsync(string id)
    {
        if (!EnsureLoggedIn(out var redirect))
        {
            return redirect!;
        }

        var result = await _employeeService.DeactivateAsync(DefaultTenantId, id, HttpContext.RequestAborted);

        if (result.Succeeded)
        {
            StatusMessage = result.Message;
        }
        else
        {
            ErrorMessage = result.Message;
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostDeleteAsync(string id)
    {
        if (!EnsureLoggedIn(out var redirect))
        {
            return redirect!;
        }

        var result = await _employeeService.DeleteAsync(DefaultTenantId, id, HttpContext.RequestAborted);

        if (!result.Succeeded)
        {
            ErrorMessage = result.Message;
            return RedirectToPage(new { id });
        }

        StatusMessage = result.Message;
        return RedirectToPage("Index");
    }

    public string FormatFileSize(long bytes)
    {
        if (bytes >= 1024 * 1024)
        {
            return $"{bytes / (1024d * 1024d):0.##} MB";
        }

        if (bytes >= 1024)
        {
            return $"{bytes / 1024d:0.##} KB";
        }

        return $"{bytes} B";
    }

    private IReadOnlyCollection<JobRoleRequirementStatus> BuildRoleRequirementStatuses(Data.Entities.EmployeeEntity employee)
    {
        var role = employee.JobRole;
        if (role is null || role.Requirements is null || role.Requirements.Count == 0)
        {
            return Array.Empty<JobRoleRequirementStatus>();
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var leadDate = today.AddDays(_expiryLeadDays);
        var complianceRecords = employee.Compliance ?? Array.Empty<Data.Entities.ComplianceSnapshotEntity>();
        var lookup = complianceRecords.ToDictionary(c => c.Document, StringComparer.OrdinalIgnoreCase);
        var results = new List<JobRoleRequirementStatus>(role.Requirements.Count);

        foreach (var requirement in role.Requirements.OrderBy(r => r.Importance).ThenBy(r => r.Document))
        {
            lookup.TryGetValue(requirement.Document, out var snapshot);
            var category = string.IsNullOrWhiteSpace(requirement.Category) ? "General" : requirement.Category;
            var notes = requirement.Notes ?? string.Empty;
            var expiry = snapshot?.ExpiryDate;
            var status = snapshot is null
                ? ComplianceStatus.Missing
                : EvaluateStatus(snapshot.Status, snapshot.ExpiryDate, today, leadDate);

            results.Add(new JobRoleRequirementStatus(
                Document: requirement.Document,
                Category: category,
                Importance: requirement.Importance,
                Status: status,
                IsSatisfied: status == ComplianceStatus.Valid,
                ExpiryDate: expiry,
                Notes: notes));
        }

        return results;
    }

    private ComplianceStatus EvaluateStatus(ComplianceStatus current, DateOnly? expiryDate, DateOnly today, DateOnly leadDate)
    {
        if (expiryDate is null)
        {
            return current;
        }

        if (expiryDate.Value < today)
        {
            return ComplianceStatus.Missing;
        }

        if (expiryDate.Value <= leadDate)
        {
            return ComplianceStatus.ExpiringSoon;
        }

        return current;
    }

    private ComplianceStatus DetermineStatus(IEnumerable<Data.Entities.ComplianceSnapshotEntity> items, IEnumerable<JobRoleRequirementStatus> requirements)
    {
        if (requirements.Any(r => !r.IsSatisfied && r.Importance == 1) || items.Any(i => i.Importance == 1 && i.Status == ComplianceStatus.Missing))
        {
            return ComplianceStatus.Missing;
        }

        if (requirements.Any(r => !r.IsSatisfied) || items.Any(i => i.Status == ComplianceStatus.Missing))
        {
            return ComplianceStatus.Missing;
        }

        if (requirements.Any(r => r.Status == ComplianceStatus.ExpiringSoon && r.Importance <= 2) || items.Any(i => i.Status == ComplianceStatus.ExpiringSoon && i.Importance <= 2))
        {
            return ComplianceStatus.ExpiringSoon;
        }

        return ComplianceStatus.Valid;
    }

    private bool EnsureLoggedIn(out IActionResult? redirect)
    {
        if (_userContext.GetCurrentUser() is null)
        {
            redirect = RedirectToPage("/Login/Index", new { returnUrl = Url.Page("/Employees/Details", new { id = RouteData.Values["id"] }) });
            return false;
        }

        redirect = null;
        return true;
    }
}
