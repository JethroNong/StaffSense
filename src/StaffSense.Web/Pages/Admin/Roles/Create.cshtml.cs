using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models.Admin;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Admin.Roles;

public class CreateModel : PageModel
{
    private readonly IAdminConsoleService _adminConsoleService;

    public CreateModel(IAdminConsoleService adminConsoleService)
    {
        _adminConsoleService = adminConsoleService;
    }

    [BindProperty]
    public RoleInputModel Input { get; set; } = new();

    [TempData]
    public string? StatusMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public void OnGet()
    {
        EnsureRequirementSlot();
    }

    public IActionResult OnPostAddRequirement()
    {
        Input.Requirements ??= new List<RoleRequirementInput>();
        Input.Requirements.Add(new RoleRequirementInput());
        ModelState.Clear();
        return Page();
    }

    public IActionResult OnPostRemoveRequirement(int index)
    {
        Input.Requirements ??= new List<RoleRequirementInput>();
        if (index >= 0 && index < Input.Requirements.Count)
        {
            Input.Requirements.RemoveAt(index);
        }
        EnsureRequirementSlot();
        ModelState.Clear();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        NormalizeRequirements();
        ModelState.Clear();
        if (!TryValidateModel(Input))
        {
            EnsureRequirementSlot();
            return Page();
        }

        try
        {
            await _adminConsoleService.CreateRoleAsync(Input, cancellationToken);
            StatusMessage = "Role created successfully.";
            return RedirectToPage("/Admin/Roles");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        EnsureRequirementSlot();
        return Page();
    }

    private void NormalizeRequirements()
    {
        Input.Requirements = (Input.Requirements ?? new List<RoleRequirementInput>())
            .Where(r => !string.IsNullOrWhiteSpace(r.Document))
            .Select(r => new RoleRequirementInput
            {
                Document = r.Document.Trim(),
                Category = string.IsNullOrWhiteSpace(r.Category) ? string.Empty : r.Category.Trim(),
                Importance = Math.Clamp(r.Importance, 1, 5),
                Notes = string.IsNullOrWhiteSpace(r.Notes) ? string.Empty : r.Notes.Trim()
            })
            .ToList();
    }

    private void EnsureRequirementSlot()
    {
        Input.Requirements ??= new List<RoleRequirementInput>();
        if (Input.Requirements.Count == 0)
        {
            Input.Requirements.Add(new RoleRequirementInput());
        }
    }
}


