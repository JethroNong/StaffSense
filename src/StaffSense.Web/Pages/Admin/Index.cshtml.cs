using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Admin;

public class IndexModel : PageModel
{
    private readonly IDemoDataProvider _dataProvider;

    public IndexModel(IDemoDataProvider dataProvider)
    {
        _dataProvider = dataProvider;
    }

    public IReadOnlyCollection<DemoPreset> Presets { get; private set; }
        = Array.Empty<DemoPreset>();

    public void OnGet()
    {
        Presets = _dataProvider.GetPresets();
    }

    public IActionResult OnPostPreset(string presetId)
    {
        _dataProvider.Refresh(presetId);
        return RedirectToPage();
    }

    public IActionResult OnPostRefresh()
    {
        _dataProvider.Refresh();
        return RedirectToPage();
    }
}
