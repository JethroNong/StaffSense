using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models.MasterDocuments;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.MasterDocuments;

public class DetailsModel : PageModel
{
    private readonly IMasterDocumentCatalogService _catalogService;

    public DetailsModel(IMasterDocumentCatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    public MasterDocumentDetail Document { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var detail = await _catalogService.GetDocumentAsync(id, HttpContext.RequestAborted);
        if (detail is null)
        {
            return RedirectToPage("Index");
        }

        Document = detail;
        return Page();
    }
}
