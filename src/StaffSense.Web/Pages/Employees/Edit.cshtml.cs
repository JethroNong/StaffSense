using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models;
using StaffSense.Web.Models.Employees;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Employees;

public class EditModel : PageModel
{
    private const string DefaultTenantId = "demo";
    private readonly IEmployeeDirectoryService _employeeService;
    private readonly IDemoUserContext _userContext;

    public EditModel(IEmployeeDirectoryService employeeService, IDemoUserContext userContext)
    {
        _employeeService = employeeService;
        _userContext = userContext;
    }

    [BindProperty]
    public EmployeeInputModel Input { get; set; } = new();

    public IReadOnlyCollection<SelectListItem> EmploymentTypeOptions { get; private set; } = Array.Empty<SelectListItem>();
    public IReadOnlyCollection<SelectListItem> EmploymentStatusOptions { get; private set; } = Array.Empty<SelectListItem>();
    public IReadOnlyCollection<SelectListItem> ManagerOptions { get; private set; } = Array.Empty<SelectListItem>();
    public IReadOnlyCollection<SelectListItem> JobRoleOptions { get; private set; } = Array.Empty<SelectListItem>();

    public async Task<IActionResult> OnGetAsync(string id)
    {
        if (!EnsureLoggedIn(out var redirect))
        {
            return redirect!;
        }

        var entity = await _employeeService.GetByEmployeeIdAsync(DefaultTenantId, id, HttpContext.RequestAborted);
        if (entity is null)
        {
            return RedirectToPage("Index");
        }

        Input = EmployeeInputModel.FromEntity(entity);
        await LoadSelectionsAsync(entity.EmployeeId);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string id)
    {
        if (!EnsureLoggedIn(out var redirect))
        {
            return redirect!;
        }

        await LoadSelectionsAsync(id);

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var entity = await _employeeService.GetByEmployeeIdAsync(DefaultTenantId, id, HttpContext.RequestAborted);
        if (entity is null)
        {
            return RedirectToPage("Index");
        }

        if (!string.Equals(id, Input.EmployeeId, StringComparison.OrdinalIgnoreCase) &&
            await _employeeService.EmployeeIdExistsAsync(DefaultTenantId, Input.EmployeeId, HttpContext.RequestAborted))
        {
            ModelState.AddModelError(nameof(Input.EmployeeId), "An employee with this ID already exists.");
            return Page();
        }

        await _employeeService.UpdateAsync(entity, Input, HttpContext.RequestAborted);
        return RedirectToPage("Details", new { id = Input.EmployeeId });
    }

    private async Task LoadSelectionsAsync(string? excludeEmployeeId)
    {
        EmploymentTypeOptions = Enum.GetValues<EmploymentType>()
            .Select(value => new SelectListItem(value.ToString(), value.ToString(), value == Input.EmploymentType))
            .ToArray();

        EmploymentStatusOptions = Enum.GetValues<EmploymentStatus>()
            .Select(value => new SelectListItem(value.ToString(), value.ToString(), value == Input.EmploymentStatus))
            .ToArray();

        var managers = await _employeeService.ListManagersAsync(DefaultTenantId, excludeEmployeeId, HttpContext.RequestAborted);
        ManagerOptions = new[] { new SelectListItem("-- None --", string.Empty, string.IsNullOrWhiteSpace(Input.ManagerEmployeeId)) }
            .Concat(managers.Select(m => new SelectListItem(m.EmployeeName, m.EmployeeId, m.EmployeeId == Input.ManagerEmployeeId)))
            .ToArray();

        var jobRoles = await _employeeService.ListJobRolesAsync(DefaultTenantId, HttpContext.RequestAborted);
        JobRoleOptions = new[] { new SelectListItem("-- Select job role --", string.Empty, !Input.JobRoleId.HasValue) }
            .Concat(jobRoles.Select(role =>
                new SelectListItem($"{role.Name} ({role.Requirements.Count} docs)", role.Id.ToString(), Input.JobRoleId == role.Id)))
            .ToArray();
    }

    private bool EnsureLoggedIn(out IActionResult? redirect)
    {
        if (_userContext.GetCurrentUser() is null)
        {
            redirect = RedirectToPage("/Login/Index", new { returnUrl = Url.Page("/Employees/Edit", new { id = RouteData.Values["id"] }) });
            return false;
        }

        redirect = null;
        return true;
    }
}


