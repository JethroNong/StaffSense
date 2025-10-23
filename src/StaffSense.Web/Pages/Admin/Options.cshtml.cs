using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models.Admin;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Admin;

public class OptionsModel : PageModel
{
    private readonly IAdminConsoleService _adminConsoleService;

    public OptionsModel(IAdminConsoleService adminConsoleService)
    {
        _adminConsoleService = adminConsoleService;
    }

    public IReadOnlyCollection<AdminOptionSetSummary> OptionSets { get; private set; } = Array.Empty<AdminOptionSetSummary>();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        OptionSets = await _adminConsoleService.GetOptionSetsAsync(cancellationToken);
    }
}

