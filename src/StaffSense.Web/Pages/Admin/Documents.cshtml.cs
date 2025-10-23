using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models.MasterDocuments;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Admin;

public class DocumentsModel : PageModel
{
    private readonly IMasterDocumentCatalogService _catalogService;

    public DocumentsModel(IMasterDocumentCatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    public MasterDocumentAnalyticsSnapshot Analytics { get; private set; } = new MasterDocumentAnalyticsSnapshot(DateTime.UtcNow, 0, 0, 0, 0, 0, 0, 0, 0m, 0, 0, Array.Empty<MasterDocumentTypeBreakdown>(), Array.Empty<MasterDocumentWorkflowMetric>());
    public MasterDocumentDashboard Dashboard { get; private set; } = new MasterDocumentDashboard(DateTime.UtcNow, new DashboardKpiSummary(0, 0, 0, 0, 0, 0m, 0), Array.Empty<MasterDocumentSummary>());
    public IReadOnlyCollection<MasterDocumentTemplateSummary> Templates { get; private set; } = Array.Empty<MasterDocumentTemplateSummary>();
    public IReadOnlyCollection<MasterDocumentAutomationRuleSummary> AutomationRules { get; private set; } = Array.Empty<MasterDocumentAutomationRuleSummary>();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Analytics = await _catalogService.GetAnalyticsAsync(cancellationToken);
        Dashboard = await _catalogService.GetDashboardAsync(cancellationToken);
        Templates = await _catalogService.ListTemplatesAsync(cancellationToken);
        AutomationRules = await _catalogService.ListAutomationRulesAsync(cancellationToken);
    }
}
