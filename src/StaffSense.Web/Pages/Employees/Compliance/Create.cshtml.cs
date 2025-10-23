using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StaffSense.Web.Data;
using StaffSense.Web.Data.Entities;
using StaffSense.Web.Models;
using StaffSense.Web.Models.Employees;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Employees.Compliance;

public class CreateModel : PageModel
{
    private const string DefaultTenantId = "demo";
    private const long MaxFileBytes = 10 * 1024 * 1024; // 10 MB

    private readonly StaffSenseDbContext _dbContext;
    private readonly IDemoUserContext _userContext;
    private readonly IComplianceDocumentStorage _storage;
    private readonly int _expiryLeadDays;

    public CreateModel(
        StaffSenseDbContext dbContext,
        IDemoUserContext userContext,
        IComplianceDocumentStorage storage,
        IOptions<ComplianceExpiryMonitorOptions> expiryOptions)
    {
        _dbContext = dbContext;
        _userContext = userContext;
        _storage = storage;
        var configuredDays = expiryOptions.Value.ExpiryLeadDays;
        _expiryLeadDays = configuredDays <= 0 ? 30 : configuredDays;
    }

    [BindProperty]
    public EmployeeComplianceInputModel Input { get; set; } = new();

    public string EmployeeId { get; private set; } = string.Empty;

    public string EmployeeName { get; private set; } = string.Empty;

    public IReadOnlyList<ComplianceDocumentTemplate> SuggestedTemplates { get; } = ComplianceDocumentTemplate.Defaults;

    public string ExpiryGuidance { get; private set; } = string.Empty;

    public string ExpiryGuidanceCss { get; private set; } = "text-muted";

    public async Task<IActionResult> OnGetAsync(string employeeId)
    {
        if (!EnsureLoggedIn(out var redirect))
        {
            return redirect!;
        }

        var employee = await LoadEmployeeAsync(employeeId, HttpContext.RequestAborted);
        if (employee is null)
        {
            TempData["ErrorMessage"] = "Employee not found.";
            return RedirectToPage("/Employees/Index");
        }

        MapEmployee(employee);
        UpdateExpiryGuidance();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string employeeId)
    {
        if (!EnsureLoggedIn(out var redirect))
        {
            return redirect!;
        }

        var employee = await LoadEmployeeAsync(employeeId, HttpContext.RequestAborted);
        if (employee is null)
        {
            TempData["ErrorMessage"] = "Employee not found.";
            return RedirectToPage("/Employees/Index");
        }

        MapEmployee(employee);
        UpdateExpiryGuidance();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        NormalizeInput();
        UpdateExpiryGuidance();

        if (Input.DocumentFile is null)
        {
            ModelState.AddModelError("Input.DocumentFile", "Please upload the compliance document.");
            UpdateExpiryGuidance();
            return Page();
        }

        if (Input.DocumentFile.Length > MaxFileBytes)
        {
            ModelState.AddModelError("Input.DocumentFile", $"Files up to {MaxFileBytes / (1024 * 1024)} MB are supported.");
            UpdateExpiryGuidance();
            return Page();
        }

        var duplicate = await _dbContext.ComplianceSnapshots
            .AnyAsync(c => c.EmployeeId == employee.Id && c.Document == Input.Document, HttpContext.RequestAborted);

        if (duplicate)
        {
            ModelState.AddModelError("Input.Document", "A compliance record with this title already exists for the employee.");
            UpdateExpiryGuidance();
            return Page();
        }

        var saved = await _storage.SaveAsync(employee.EmployeeId, Input.DocumentFile, HttpContext.RequestAborted);
        var calculatedStatus = DetermineStatus(Input.Status, Input.ExpiryDate);

        var entity = new ComplianceSnapshotEntity
        {
            EmployeeId = employee.Id,
            Document = Input.Document,
            Category = Input.Category,
            Importance = Input.Importance,
            Status = calculatedStatus,
            IssuedDate = Input.IssuedDate,
            ExpiryDate = Input.ExpiryDate,
            IssuedBy = Input.IssuedBy,
            ReferenceNumber = Input.ReferenceNumber,
            Notes = Input.Notes,
            StoredFileName = saved.StorageKey,
            OriginalFileName = saved.OriginalFileName,
            ContentType = saved.ContentType,
            FileSizeBytes = saved.FileSizeBytes,
            StorageProvider = saved.Provider,
            DocumentChecksum = saved.Checksum ?? string.Empty,
            UploadedAtUtc = DateTime.UtcNow,
            CapturedAtUtc = DateTime.UtcNow
        };

        _dbContext.ComplianceSnapshots.Add(entity);
        await _dbContext.SaveChangesAsync(HttpContext.RequestAborted);

        TempData["StatusMessage"] = $"Added '{entity.Document}' for {EmployeeName}.";
        return RedirectToPage("/Employees/Details", new { id = employee.EmployeeId });
    }

    private void NormalizeInput()
    {
        Input.Document = Input.Document.Trim();
        Input.Category = (Input.Category ?? string.Empty).Trim();
        Input.IssuedBy = (Input.IssuedBy ?? string.Empty).Trim();
        Input.ReferenceNumber = (Input.ReferenceNumber ?? string.Empty).Trim();
        Input.Notes = (Input.Notes ?? string.Empty).Trim();
    }

    private IReadOnlyList<ComplianceDocumentTemplate> BuildTemplates(Data.Entities.JobRoleEntity? jobRole)
    {
        if (jobRole?.Requirements is null || jobRole.Requirements.Count == 0)
        {
            return ComplianceDocumentTemplate.Defaults;
        }

        var roleTemplates = jobRole.Requirements
            .OrderBy(r => r.Importance)
            .Select(r => new ComplianceDocumentTemplate(r.Document, r.Category ?? "General", r.Importance, r.Notes))
            .ToList();

        var combined = ComplianceDocumentTemplate.Defaults
            .Where(template => roleTemplates.All(rt => !string.Equals(rt.Document, template.Document, StringComparison.OrdinalIgnoreCase)))
            .Concat(roleTemplates)
            .ToList();

        return combined;
    }
    private void UpdateExpiryGuidance()
    {
        var expiry = Input?.ExpiryDate;
        if (expiry is null)
        {
            ExpiryGuidance = "Add an expiry date to enable proactive reminders.";
            ExpiryGuidanceCss = "text-muted";
            return;
        }

        var delta = (int)Math.Ceiling((expiry.Value.ToDateTime(TimeOnly.MinValue) - DateTime.UtcNow).TotalDays);
        if (delta < 0)
        {
            ExpiryGuidance = $"Expired {Math.Abs(delta)} day(s) ago. We'll flag this as missing.";
            ExpiryGuidanceCss = "text-danger";
        }
        else if (delta == 0)
        {
            ExpiryGuidance = "Expires today. Managers will be alerted immediately.";
            ExpiryGuidanceCss = "text-warning";
        }
        else if (delta <= _expiryLeadDays)
        {
            ExpiryGuidance = $"Expires in {delta} day(s). We'll surface it in upcoming alerts.";
            ExpiryGuidanceCss = "text-warning";
        }
        else
        {
            ExpiryGuidance = $"Expires in {delta} day(s). We'll remind {_expiryLeadDays} days before expiry.";
            ExpiryGuidanceCss = "text-muted";
        }
    }

    private ComplianceStatus DetermineStatus(ComplianceStatus current, DateOnly? expiryDate)
    {
        if (expiryDate is null)
        {
            return current;
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (expiryDate.Value < today)
        {
            return ComplianceStatus.Missing;
        }

        var leadDate = today.AddDays(_expiryLeadDays);
        if (expiryDate.Value <= leadDate)
        {
            return ComplianceStatus.ExpiringSoon;
        }

        return ComplianceStatus.Valid;
    }

    private async Task<EmployeeEntity?> LoadEmployeeAsync(string employeeId, CancellationToken cancellationToken)
    {
        return await _dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.TenantId == DefaultTenantId && e.EmployeeId == employeeId, cancellationToken);
    }

    private void MapEmployee(EmployeeEntity employee)
    {
        EmployeeId = employee.EmployeeId;
        EmployeeName = string.IsNullOrWhiteSpace(employee.EmployeeName)
            ? $"{employee.FirstName} {employee.LastName}".Trim()
            : employee.EmployeeName;
    }

    private bool EnsureLoggedIn(out IActionResult? redirect)
    {
        if (_userContext.GetCurrentUser() is null)
        {
            redirect = RedirectToPage("/Login/Index", new { returnUrl = Url.Page("/Employees/Compliance/Create", new { employeeId = RouteData.Values["employeeId"] }) });
            return false;
        }

        redirect = null;
        return true;
    }
}


