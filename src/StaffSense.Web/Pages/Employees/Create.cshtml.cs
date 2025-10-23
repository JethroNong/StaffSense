using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StaffSense.Web.Models;
using StaffSense.Web.Models.Employees;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Employees;

public class CreateModel : PageModel
{
    private const string DefaultTenantId = "demo";
    private readonly IEmployeeDirectoryService _employeeService;
    private readonly IDemoUserContext _userContext;

    public CreateModel(IEmployeeDirectoryService employeeService, IDemoUserContext userContext)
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

    public async Task<IActionResult> OnGetAsync()
    {
        if (!EnsureLoggedIn(out var redirect))
        {
            return redirect!;
        }

        PopulateDefaults();
        await LoadSelectionsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!EnsureLoggedIn(out var redirect))
        {
            return redirect!;
        }

        await LoadSelectionsAsync();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (await _employeeService.EmployeeIdExistsAsync(DefaultTenantId, Input.EmployeeId, HttpContext.RequestAborted))
        {
            ModelState.AddModelError(nameof(Input.EmployeeId), "An employee with this ID already exists.");
            return Page();
        }

        var entity = await _employeeService.CreateAsync(DefaultTenantId, Input, HttpContext.RequestAborted);
        return RedirectToPage("Details", new { id = entity.EmployeeId });
    }

    private async Task LoadSelectionsAsync()
    {
        EmploymentTypeOptions = Enum.GetValues<EmploymentType>()
            .Select(value => new SelectListItem(value.ToString(), value.ToString(), value == Input.EmploymentType))
            .ToArray();

        EmploymentStatusOptions = Enum.GetValues<EmploymentStatus>()
            .Select(value => new SelectListItem(value.ToString(), value.ToString(), value == Input.EmploymentStatus))
            .ToArray();

        var managers = await _employeeService.ListManagersAsync(DefaultTenantId, null, HttpContext.RequestAborted);
        ManagerOptions = new[] { new SelectListItem("-- None --", string.Empty, string.IsNullOrWhiteSpace(Input.ManagerEmployeeId)) }
            .Concat(managers.Select(m => new SelectListItem(m.EmployeeName, m.EmployeeId, m.EmployeeId == Input.ManagerEmployeeId)))
            .ToArray();

        var jobRoles = await _employeeService.ListJobRolesAsync(DefaultTenantId, HttpContext.RequestAborted);
        JobRoleOptions = new[] { new SelectListItem("-- Select job role --", string.Empty, !Input.JobRoleId.HasValue) }
            .Concat(jobRoles.Select(role =>
                new SelectListItem($"{role.Name} ({role.Requirements.Count} docs)", role.Id.ToString(), Input.JobRoleId == role.Id)))
            .ToArray();
    }

    private void PopulateDefaults()
    {
        Input.EmploymentType = EmploymentType.Permanent;
        Input.EmploymentStatus = EmploymentStatus.Active;
        Input.HireDate ??= DateOnly.FromDateTime(DateTime.UtcNow.Date);
        Input.ProbationEndDate ??= Input.HireDate?.AddMonths(3);
    }

    private bool EnsureLoggedIn(out IActionResult? redirect)
    {
        if (_userContext.GetCurrentUser() is null)
        {
            redirect = RedirectToPage("/Login/Index", new { returnUrl = Url.Page("/Employees/Create") });
            return false;
        }

        redirect = null;
        return true;
    }
}


