using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StaffSense.Web.Data;
using StaffSense.Web.Models;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Employees.Compliance;

public class DeleteModel : PageModel
{
    private const string DefaultTenantId = "demo";
    private readonly StaffSenseDbContext _dbContext;
    private readonly IDemoUserContext _userContext;
    private readonly IComplianceDocumentStorage _storage;

    public DeleteModel(StaffSenseDbContext dbContext, IDemoUserContext userContext, IComplianceDocumentStorage storage)
    {
        _dbContext = dbContext;
        _userContext = userContext;
        _storage = storage;
    }

    public int ComplianceId { get; private set; }
        = 0;

    public string EmployeeId { get; private set; }
        = string.Empty;

    public string EmployeeName { get; private set; }
        = string.Empty;

    public string Document { get; private set; }
        = string.Empty;

    public string Category { get; private set; }
        = string.Empty;

    public ComplianceStatus Status { get; private set; }
        = ComplianceStatus.Valid;

    public DateOnly? ExpiryDate { get; private set; }
        = null;

    public bool HasAttachment { get; private set; }
        = false;

    public string AttachmentName { get; private set; }
        = string.Empty;

    public string AttachmentSize { get; private set; }
        = string.Empty;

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

        PopulateViewModel(record);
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
            .FirstOrDefaultAsync(c => c.Id == id && c.Employee.EmployeeId == employeeId && c.Employee.TenantId == DefaultTenantId, HttpContext.RequestAborted);

        if (record is null)
        {
            TempData["ErrorMessage"] = "Compliance record not found.";
            return RedirectToPage("/Employees/Details", new { id = employeeId });
        }

        var hasFile = !string.IsNullOrWhiteSpace(record.StoredFileName);
        if (hasFile)
        {
            await _storage.DeleteAsync(record.StoredFileName, HttpContext.RequestAborted);
        }

        var name = string.IsNullOrWhiteSpace(record.Employee.EmployeeName)
            ? $"{record.Employee.FirstName} {record.Employee.LastName}".Trim()
            : record.Employee.EmployeeName;

        _dbContext.ComplianceSnapshots.Remove(record);
        await _dbContext.SaveChangesAsync(HttpContext.RequestAborted);

        TempData["StatusMessage"] = $"Removed '{record.Document}' for {name}.";
        return RedirectToPage("/Employees/Details", new { id = record.Employee.EmployeeId });
    }

    private async Task<Data.Entities.ComplianceSnapshotEntity?> LoadRecordAsync(string employeeId, int id, CancellationToken cancellationToken)
    {
        return await _dbContext.ComplianceSnapshots
            .Include(c => c.Employee)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.Employee.EmployeeId == employeeId && c.Employee.TenantId == DefaultTenantId, cancellationToken);
    }

    private void PopulateViewModel(Data.Entities.ComplianceSnapshotEntity record)
    {
        ComplianceId = record.Id;
        EmployeeId = record.Employee.EmployeeId;
        EmployeeName = string.IsNullOrWhiteSpace(record.Employee.EmployeeName)
            ? $"{record.Employee.FirstName} {record.Employee.LastName}".Trim()
            : record.Employee.EmployeeName;
        Document = record.Document;
        Category = string.IsNullOrWhiteSpace(record.Category) ? "General" : record.Category;
        Status = record.Status;
        ExpiryDate = record.ExpiryDate;

        HasAttachment = !string.IsNullOrWhiteSpace(record.StoredFileName) && record.FileSizeBytes > 0;
        AttachmentName = record.OriginalFileName;
        AttachmentSize = HasAttachment ? FormatFileSize(record.FileSizeBytes) : string.Empty;
    }

    private string FormatFileSize(long bytes)
    {
        if (bytes >= 1024 * 1024)
        {
            return $"{bytes / (1024d * 1024d):0.##} MB";
        }

        if (bytes >= 1024)
        {
            return $"{bytes / 1024d:0.##} KB";
        }

        return $"{bytes} B";
    }

    private bool EnsureLoggedIn(out IActionResult? redirect)
    {
        if (_userContext.GetCurrentUser() is null)
        {
            redirect = RedirectToPage("/Login/Index", new { returnUrl = Url.Page("/Employees/Compliance/Delete", new { employeeId = RouteData.Values["employeeId"], id = RouteData.Values["id"] }) });
            return false;
        }

        redirect = null;
        return true;
    }
}
