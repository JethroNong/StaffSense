using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models.Admin;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Admin;

public class ApprovalsModel : PageModel
{
    private readonly IAdminConsoleService _adminConsoleService;

    public ApprovalsModel(IAdminConsoleService adminConsoleService)
    {
        _adminConsoleService = adminConsoleService;
    }

    public IReadOnlyCollection<AdminApprovalQueueItem> Queue { get; private set; } = Array.Empty<AdminApprovalQueueItem>();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Queue = await _adminConsoleService.GetApprovalQueueAsync(cancellationToken);
    }
}

