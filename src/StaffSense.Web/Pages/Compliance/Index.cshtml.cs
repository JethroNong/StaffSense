using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Compliance;

public class IndexModel : PageModel
{
    private readonly IComplianceSummaryService _summaryService;
    private readonly IDemoUserContext _userContext;

    public IndexModel(IComplianceSummaryService summaryService, IDemoUserContext userContext)
    {
        _summaryService = summaryService;
        _userContext = userContext;
    }

    public ComplianceDashboard Dashboard { get; private set; } = new ComplianceDashboard(0, 0, 0, 0, Array.Empty<ComplianceEmployeeSummary>());

    public IReadOnlyCollection<ComplianceEmployeeSummary> CriticalIssues => Dashboard.Employees
        .Where(e => e.Items.Any(i => i.Importance == 1 && i.Status == ComplianceStatus.Missing))
        .ToArray();

    public IReadOnlyCollection<ComplianceEmployeeSummary> ExpiringSoon => Dashboard.Employees
        .Where(e => e.Items.Any(i => i.Status == ComplianceStatus.ExpiringSoon && i.Importance <= 2))
        .ToArray();

    public IActionResult OnGet()
    {
        if (!EnsureLoggedIn(out var redirect))
        {
            return redirect!;
        }

        Dashboard = _summaryService.GetDashboard();
        return Page();
    }

    public IActionResult OnPostExport()
    {
        if (!EnsureLoggedIn(out var redirect))
        {
            return redirect!;
        }

        var csv = _summaryService.BuildCsv();
        var bytes = Encoding.UTF8.GetBytes(csv);
        var fileName = $"compliance-export-{DateTime.UtcNow:yyyyMMdd-HHmm}.csv";
        return File(bytes, "text/csv", fileName);
    }

    private bool EnsureLoggedIn(out IActionResult? redirect)
    {
        if (_userContext.GetCurrentUser() is null)
        {
            redirect = RedirectToPage("/Login/Index", new { returnUrl = Url.Page("/Compliance") });
            return false;
        }

        redirect = null;
        return true;
    }
}
