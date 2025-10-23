using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models.MasterDocuments;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Admin;

public class PoliciesModel : PageModel
{
    private readonly IMasterDocumentCatalogService _catalogService;

    public PoliciesModel(IMasterDocumentCatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    public IReadOnlyCollection<MasterDocumentSummary> Policies { get; private set; } = Array.Empty<MasterDocumentSummary>();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var dashboard = await _catalogService.GetDashboardAsync(cancellationToken);
        Policies = dashboard.Documents
            .Where(doc => string.Equals(doc.Type, "Policy", StringComparison.OrdinalIgnoreCase))
            .OrderBy(doc => doc.NextReviewDate ?? DateOnly.FromDateTime(DateTime.UtcNow.AddYears(10)))
            .ToArray();
    }
}

