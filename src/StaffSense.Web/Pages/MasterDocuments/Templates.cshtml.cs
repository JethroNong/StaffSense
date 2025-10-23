using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models.MasterDocuments;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.MasterDocuments;

public class TemplatesModel : PageModel
{
    private readonly IMasterDocumentCatalogService _catalogService;

    public TemplatesModel(IMasterDocumentCatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    public IReadOnlyCollection<MasterDocumentTemplateSummary> Templates { get; private set; } = Array.Empty<MasterDocumentTemplateSummary>();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Templates = await _catalogService.ListTemplatesAsync(cancellationToken);
    }
}

