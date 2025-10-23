using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models.Admin;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Admin;

public class TeamsModel : PageModel
{
    private readonly IAdminConsoleService _adminConsoleService;

    public TeamsModel(IAdminConsoleService adminConsoleService)
    {
        _adminConsoleService = adminConsoleService;
    }

    public IReadOnlyCollection<AdminTeamSummary> Teams { get; private set; } = Array.Empty<AdminTeamSummary>();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Teams = await _adminConsoleService.GetTeamSummariesAsync(cancellationToken);
    }
}

