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

public class EditModel : PageModel
{
    private const string DefaultTenantId = "demo";
    private const long MaxFileBytes = 10 * 1024 * 1024; // 10 MB

    private readonly StaffSenseDbContext _dbContext;
    private readonly IDemoUserContext _userContext;
    private readonly IComplianceDocumentStorage _storage;
    private readonly int _expiryLeadDays;

    public EditModel(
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
    public EmployeeComplianceEditModel Input { get; set; } = new();

    public int ComplianceId { get; private set; }
        = 0;

    public string EmployeeId { get; private set; } = string.Empty;

    public string EmployeeName { get; private set; } = string.Empty;

    public IReadOnlyList<ComplianceDocumentTemplate> SuggestedTemplates { get; private set; }
        = ComplianceDocumentTemplate.Defaults;

    public string ExpiryGuidance { get; private set; } = string.Empty;

    public string ExpiryGuidanceCss { get; private set; } = "text-muted";

    public bool HasExistingFile { get; private set; }
        = false;

    public string ExistingFileName { get; private set; } = string.Empty;

    public string ExistingFileSize { get; private set; } = string.Empty;

    public string ExistingFileProvider { get; private set; } = string.Empty;

    public string ExistingFileChecksum { get; private set; } = string.Empty;

    public DateTime? ExistingFileUploadedAt { get; private set; }
        = null;

    [TempData]
    public string? StatusMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(string employeeId, int id)
    {
        if (!EnsureLoggedIn(out var redirect))
        {
            return redirect!;
        }

        var record = await LoadRecordAsync(employeeId, id, HttpContext.RequestAborted);
        if (record is null)
        {
            TempData["ErrorMessage"] = "Compliance record not found.";
            return RedirectToPage("/Employees/Details", new { id = employeeId });
        }

        MapEmployee(record.Employee);
        MapRecord(record);
        UpdateExpiryGuidance();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string employeeId, int id)
    {
        if (!EnsureLoggedIn(out var redirect))
        {
            return redirect!;
        }

        var record = await _dbContext.ComplianceSnapshots
            .Include(c => c.Employee)
                .ThenInclude(e => e.JobRole)
                    .ThenInclude(r => r!.Requirements)
            .FirstOrDefaultAsync(c => c.Id == id && c.Employee.EmployeeId == employeeId && c.Employee.TenantId == DefaultTenantId, HttpContext.RequestAborted);

        if (record is null)
        {
            TempData["ErrorMessage"] = "Compliance record not found.";
            return RedirectToPage("/Employees/Details", new { id = employeeId });
        }

        MapEmployee(record.Employee);
        SuggestedTemplates = BuildTemplates(record.Employee.JobRole);
        ComplianceId = record.Id;
        HasExistingFile = !string.IsNullOrWhiteSpace(record.StoredFileName);
        ExistingFileName = record.OriginalFileName;
        ExistingFileSize = FormatFileSize(record.FileSizeBytes);
        ExistingFileProvider = record.StorageProvider;
        ExistingFileChecksum = record.DocumentChecksum;
        ExistingFileUploadedAt = record.UploadedAtUtc;

        if (!ModelState.IsValid)
        {
            UpdateExpiryGuidance();
            return Page();
        }

        NormalizeInput();
        UpdateExpiryGuidance();

        if (Input.DocumentFile is not null && Input.DocumentFile.Length > MaxFileBytes)
        {
            ModelState.AddModelError("Input.DocumentFile", $"Files up to {MaxFileBytes / (1024 * 1024)} MB are supported.");
            return Page();
        }

        var calculatedStatus = DetermineStatus(Input.Status, Input.ExpiryDate);

        record.Document = Input.Document;
        record.Category = Input.Category;
        record.Importance = Input.Importance;
        record.Status = calculatedStatus;
        record.IssuedDate = Input.IssuedDate;
        record.ExpiryDate = Input.ExpiryDate;
        record.IssuedBy = Input.IssuedBy;
        record.ReferenceNumber = Input.ReferenceNumber;
        record.Notes = Input.Notes;
        record.CapturedAtUtc = DateTime.UtcNow;

        if (Input.DocumentFile is not null)
        {
            var saved = await _storage.SaveAsync(record.Employee.EmployeeId, Input.DocumentFile, HttpContext.RequestAborted);

            if (!string.IsNullOrWhiteSpace(record.StoredFileName))
            {
                await _storage.DeleteAsync(record.StoredFileName, HttpContext.RequestAborted);
            }

            record.StoredFileName = saved.StorageKey;
            record.OriginalFileName = saved.OriginalFileName;
            record.ContentType = saved.ContentType;
            record.FileSizeBytes = saved.FileSizeBytes;
            record.StorageProvider = saved.Provider;
            record.DocumentChecksum = saved.Checksum ?? string.Empty;
            record.UploadedAtUtc = DateTime.UtcNow;

            HasExistingFile = true;
            ExistingFileName = record.OriginalFileName;
            ExistingFileSize = FormatFileSize(record.FileSizeBytes);
            ExistingFileProvider = record.StorageProvider;
            ExistingFileChecksum = record.DocumentChecksum;
            ExistingFileUploadedAt = record.UploadedAtUtc;
        }
        else if (Input.RemoveExistingFile && !string.IsNullOrWhiteSpace(record.StoredFileName))
        {
            await _storage.DeleteAsync(record.StoredFileName, HttpContext.RequestAborted);
            record.StoredFileName = string.Empty;
            record.OriginalFileName = string.Empty;
            record.ContentType = string.Empty;
            record.FileSizeBytes = 0;
            record.StorageProvider = string.Empty;
            record.DocumentChecksum = string.Empty;
            record.UploadedAtUtc = DateTime.MinValue;

            HasExistingFile = false;
            ExistingFileName = string.Empty;
            ExistingFileSize = string.Empty;
            ExistingFileProvider = string.Empty;
            ExistingFileChecksum = string.Empty;
            ExistingFileUploadedAt = null;
        }

        await _dbContext.SaveChangesAsync(HttpContext.RequestAborted);

        TempData["StatusMessage"] = $"Updated '{record.Document}' for {EmployeeName}.";
        return RedirectToPage("/Employees/Details", new { id = record.Employee.EmployeeId });
    }

    private async Task<Data.Entities.ComplianceSnapshotEntity?> LoadRecordAsync(string employeeId, int id, CancellationToken cancellationToken)
    {
        return await _dbContext.ComplianceSnapshots
            .Include(c => c.Employee)
                .ThenInclude(e => e.JobRole)
                    .ThenInclude(r => r!.Requirements)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.Employee.EmployeeId == employeeId && c.Employee.TenantId == DefaultTenantId, cancellationToken);
    }

    private void MapEmployee(Data.Entities.EmployeeEntity employee)
    {
        EmployeeId = employee.EmployeeId;
        EmployeeName = string.IsNullOrWhiteSpace(employee.EmployeeName)
            ? $"{employee.FirstName} {employee.LastName}".Trim()
            : employee.EmployeeName;
        SuggestedTemplates = BuildTemplates(employee.JobRole);
    }

    private void MapRecord(Data.Entities.ComplianceSnapshotEntity record)
    {
        ComplianceId = record.Id;
        Input = new EmployeeComplianceEditModel
        {
            Document = record.Document,
            Category = record.Category,
            Importance = record.Importance,
            Status = record.Status,
            IssuedDate = record.IssuedDate,
            ExpiryDate = record.ExpiryDate,
            IssuedBy = record.IssuedBy,
            ReferenceNumber = record.ReferenceNumber,
            Notes = record.Notes
        };

        HasExistingFile = !string.IsNullOrWhiteSpace(record.StoredFileName);
        ExistingFileName = record.OriginalFileName;
        ExistingFileSize = FormatFileSize(record.FileSizeBytes);
        ExistingFileProvider = record.StorageProvider;
        ExistingFileChecksum = record.DocumentChecksum;
        ExistingFileUploadedAt = record.UploadedAtUtc;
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

    private void NormalizeInput()
    {
        Input.Document = Input.Document.Trim();
        Input.Category = (Input.Category ?? string.Empty).Trim();
        Input.IssuedBy = (Input.IssuedBy ?? string.Empty).Trim();
        Input.ReferenceNumber = (Input.ReferenceNumber ?? string.Empty).Trim();
        Input.Notes = (Input.Notes ?? string.Empty).Trim();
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
            ExpiryGuidance = $"Expires in {delta} day(s).";
            ExpiryGuidanceCss = "text-muted";
        }
    }

    private static ComplianceStatus DetermineStatus(ComplianceStatus preferred, DateOnly? expiry)
    {
        if (expiry is null)
        {
            return preferred;
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (expiry.Value < today)
        {
            return ComplianceStatus.Missing;
        }

        var lead = today.AddDays(30);
        if (expiry.Value <= lead && preferred == ComplianceStatus.Valid)
        {
            return ComplianceStatus.ExpiringSoon;
        }

        return preferred;
    }

    private static string FormatFileSize(long bytes)
    {
        if (bytes >= 1024 * 1024)
        {
            return $"{bytes / (1024d * 1024d):0.##} MB";
        }

        if (bytes >= 1024)
        {
            return $"{bytes / 1024d:0.##} KB";
        }

        return bytes > 0 ? $"{bytes} B" : string.Empty;
    }

    private bool EnsureLoggedIn(out IActionResult? redirect)
    {
        if (_userContext.GetCurrentUser() is null)
        {
            redirect = RedirectToPage("/Login/Index", new { returnUrl = Url.Page("/Employees/Compliance/Edit", new { employeeId = RouteData.Values["employeeId"], id = RouteData.Values["id"] }) });
            return false;
        }

        redirect = null;
        return true;
    }
}
