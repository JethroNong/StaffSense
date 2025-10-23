using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models.Admin;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Admin.Roles;

public class EditModel : PageModel
{
    private readonly IAdminConsoleService _adminConsoleService;

    public EditModel(IAdminConsoleService adminConsoleService)
    {
        _adminConsoleService = adminConsoleService;
    }

    [BindProperty]
    public RoleInputModel Input { get; set; } = new();

    public int RoleId { get; private set; }

    [TempData]
    public string? StatusMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken)
    {
        var role = await _adminConsoleService.GetRoleAsync(id, cancellationToken);
        if (role is null)
        {
            return NotFound();
        }

        RoleId = role.Id;
        Input = new RoleInputModel
        {
            RoleId = role.RoleKey,
            Name = role.Name,
            Department = role.Department,
            RiskTier = role.RiskTier,
            Description = role.Description,
            Requirements = role.Requirements
                .Select(r => new RoleRequirementInput
                {
                    Document = r.Document,
                    Category = r.Category ?? string.Empty,
                    Importance = r.Importance,
                    Notes = r.Notes ?? string.Empty
                })
                .ToList()
        };

        EnsureRequirementSlot();
        return Page();
    }

    public IActionResult OnPostAddRequirement(int id)
    {
        RoleId = id;
        Input.Requirements ??= new List<RoleRequirementInput>();
        Input.Requirements.Add(new RoleRequirementInput());
        ModelState.Clear();
        return Page();
    }

    public IActionResult OnPostRemoveRequirement(int id, int index)
    {
        RoleId = id;
        Input.Requirements ??= new List<RoleRequirementInput>();
        if (index >= 0 && index < Input.Requirements.Count)
        {
            Input.Requirements.RemoveAt(index);
        }
        EnsureRequirementSlot();
        ModelState.Clear();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancellationToken)
    {
        RoleId = id;
        NormalizeRequirements();
        ModelState.Clear();
        if (!TryValidateModel(Input))
        {
            EnsureRequirementSlot();
            return Page();
        }

        try
        {
            await _adminConsoleService.UpdateRoleAsync(id, Input, cancellationToken);
            StatusMessage = "Role updated successfully.";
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



