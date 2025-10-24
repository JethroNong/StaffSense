using StaffSense.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StaffSense.Web.Data;
using StaffSense.Web.Data.Entities;
using StaffSense.Web.Models;

namespace StaffSense.Web.Pages.Employees;

public class IndexModel : PageModel
{
    private const string DefaultTenantId = "demo";

    private readonly StaffSenseDbContext _dbContext;
    private readonly IDemoUserContext _userContext;

    public IndexModel(StaffSenseDbContext dbContext, IDemoUserContext userContext)
    {
        _dbContext = dbContext;
        _userContext = userContext;
    }

    public IReadOnlyList<EmployeeEntity> Employees { get; private set; } = Array.Empty<EmployeeEntity>();

    [BindProperty(SupportsGet = true)]
    public string? Query { get; set; }

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        if (!EnsureLoggedIn(out var redirect))
        {
            return redirect!;
        }

        var employees = _dbContext.Employees
            .AsNoTracking()
            .Include(e => e.JobRole)
                .ThenInclude(r => r!.Requirements)
            .Include(e => e.Compliance)
            .Include(e => e.LeaveBalances)
            .Where(e => e.TenantId == DefaultTenantId);

        if (!string.IsNullOrWhiteSpace(Query))
        {
            var term = Query.Trim();
            employees = employees.Where(e =>
                EF.Functions.Like(e.EmployeeName, $"%{term}%") ||
                EF.Functions.Like(e.EmployeeId, $"%{term}%") ||
                EF.Functions.Like(e.Email, $"%{term}%"));
        }

        Employees = await employees
            .OrderBy(e => e.EmployeeName)
            .ThenBy(e => e.EmployeeId)
            .ToListAsync();

        return Page();
    }

    public string GetJobTitle(EmployeeEntity employee)
        => string.IsNullOrWhiteSpace(employee.JobTitle) ? "�" : employee.JobTitle;

    public string GetPrimaryRole(EmployeeEntity employee)
        => employee.JobRole?.Name ?? (string.IsNullOrWhiteSpace(employee.PrimaryRole) ? "Employee" : employee.PrimaryRole);

    public ComplianceStatus GetComplianceStatus(EmployeeEntity employee)
    {
        if (employee.Compliance is null || employee.Compliance.Count == 0)
        {
            return ComplianceStatus.Valid;
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var leadDate = today.AddDays(30);

        if (employee.Compliance.Any(c => c.Importance == 1 && c.Status == ComplianceStatus.Missing))
        {
            return ComplianceStatus.Missing;
        }

        if (employee.Compliance.Any(c => c.Status == ComplianceStatus.Missing))
        {
            return ComplianceStatus.Missing;
        }

        if (employee.Compliance.Any(c =>
                c.Status == ComplianceStatus.ExpiringSoon ||
                (c.ExpiryDate is not null && c.ExpiryDate.Value <= leadDate)))
        {
            return ComplianceStatus.ExpiringSoon;
        }

        return ComplianceStatus.Valid;
    }

    public string GetAnnualBalance(EmployeeEntity employee)
    {
        var balance = employee.LeaveBalances?.FirstOrDefault(b => b.LeaveType == LeaveType.Annual);
        if (balance is null)
        {
            return "�";
        }

        return $"{balance.Remaining:0.#} days";
    }

    private bool EnsureLoggedIn(out IActionResult? redirect)
    {
        if (_userContext.GetCurrentUser() is null)
        {
            redirect = RedirectToPage("/Login/Index", new { returnUrl = Url.Page("/Employees/Index") });
            return false;
        }

        redirect = null;
        return true;
    }
}
