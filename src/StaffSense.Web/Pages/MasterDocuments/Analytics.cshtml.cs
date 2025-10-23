using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models.MasterDocuments;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.MasterDocuments;

public class AnalyticsModel : PageModel
{
    private readonly IMasterDocumentCatalogService _catalogService;

    public AnalyticsModel(IMasterDocumentCatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    public MasterDocumentAnalyticsSnapshot Analytics { get; private set; } = new MasterDocumentAnalyticsSnapshot(DateTime.UtcNow, 0, 0, 0, 0, 0, 0, 0, 0m, 0, 0, Array.Empty<MasterDocumentTypeBreakdown>(), Array.Empty<MasterDocumentWorkflowMetric>());

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Analytics = await _catalogService.GetAnalyticsAsync(cancellationToken);
    }
}

