using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models.MasterDocuments;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.MasterDocuments;

public class IndexModel : PageModel
{
    private readonly IMasterDocumentCatalogService _catalogService;

    public IndexModel(IMasterDocumentCatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    public MasterDocumentDashboard Dashboard { get; private set; }
        = new MasterDocumentDashboard(DateTime.UtcNow, new DashboardKpiSummary(0, 0, 0, 0, 0, 0m, 0), Array.Empty<MasterDocumentSummary>());

    public async Task OnGetAsync()
    {
        Dashboard = await _catalogService.GetDashboardAsync(HttpContext.RequestAborted);
    }
}
