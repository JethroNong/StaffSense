using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models.MasterDocuments;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.MasterDocuments;

public class RulesModel : PageModel
{
    private readonly IMasterDocumentCatalogService _catalogService;

    public RulesModel(IMasterDocumentCatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    public IReadOnlyCollection<MasterDocumentAutomationRuleSummary> Rules { get; private set; } = Array.Empty<MasterDocumentAutomationRuleSummary>();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Rules = await _catalogService.ListAutomationRulesAsync(cancellationToken);
    }
}

