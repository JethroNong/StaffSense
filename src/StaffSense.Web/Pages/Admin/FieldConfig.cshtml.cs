using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models.Admin;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Admin;

public class FieldConfigModel : PageModel
{
    private readonly IAdminConsoleService _adminConsoleService;

    public FieldConfigModel(IAdminConsoleService adminConsoleService)
    {
        _adminConsoleService = adminConsoleService;
    }

    public IReadOnlyCollection<AdminFieldDefinitionSummary> Fields { get; private set; } = Array.Empty<AdminFieldDefinitionSummary>();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Fields = await _adminConsoleService.GetFieldDefinitionsAsync("MasterDocuments", cancellationToken);
    }
}

