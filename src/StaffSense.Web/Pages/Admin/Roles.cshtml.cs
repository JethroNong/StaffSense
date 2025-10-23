using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models.Admin;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Admin;

public class RolesModel : PageModel
{
    private readonly IAdminConsoleService _adminConsoleService;

    public RolesModel(IAdminConsoleService adminConsoleService)
    {
        _adminConsoleService = adminConsoleService;
    }

    public IReadOnlyCollection<AdminRoleSummary> Roles { get; private set; } = Array.Empty<AdminRoleSummary>();

    [TempData]
    public string? StatusMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Roles = await _adminConsoleService.GetRoleSummariesAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostDeleteAsync(int roleId, CancellationToken cancellationToken)
    {
        var result = await _adminConsoleService.DeleteRoleAsync(roleId, cancellationToken);
        if (result.Succeeded)
        {
            StatusMessage = result.Message;
        }
        else
        {
            ErrorMessage = result.Message;
        }

        return RedirectToPage();
    }
}
