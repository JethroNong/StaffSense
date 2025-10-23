using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StaffSense.Web.Data;
using StaffSense.Web.Services;

namespace StaffSense.Web.Pages.Employees.Compliance;

public class DownloadModel : PageModel
{
    private const string DefaultTenantId = "demo";
    private readonly StaffSenseDbContext _dbContext;
    private readonly IDemoUserContext _userContext;
    private readonly IComplianceDocumentStorage _storage;
    private readonly ComplianceDocumentStorageOptions _storageOptions;

    public DownloadModel(StaffSenseDbContext dbContext, IDemoUserContext userContext, IComplianceDocumentStorage storage, IOptions<ComplianceDocumentStorageOptions> storageOptions)
    {
        _dbContext = dbContext;
        _userContext = userContext;
        _storage = storage;
        _storageOptions = storageOptions.Value;
    }

    public async Task<IActionResult> OnGetAsync(string employeeId, int id)
    {
        if (!EnsureLoggedIn(out var redirect))
        {
            return redirect!;
        }

        var record = await _dbContext.ComplianceSnapshots
            .Include(c => c.Employee)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.Employee.TenantId == DefaultTenantId && c.Employee.EmployeeId == employeeId, HttpContext.RequestAborted);

        if (record is null)
        {
            TempData["ErrorMessage"] = "Compliance record not found.";
            return RedirectToPage("/Employees/Details", new { id = employeeId });
        }

        if (string.IsNullOrWhiteSpace(record.StoredFileName))
        {
            TempData["ErrorMessage"] = "No document was uploaded for this compliance record.";
            return RedirectToPage("/Employees/Details", new { id = employeeId });
        }

        var downloadUri = await _storage.GetDownloadUriAsync(record.StoredFileName, _storageOptions.DownloadUrlLifetime, HttpContext.RequestAborted);
        if (downloadUri is not null)
        {
            return Redirect(downloadUri.ToString());
        }

        var stream = await _storage.OpenReadAsync(record.StoredFileName, HttpContext.RequestAborted);
        if (stream is null)
        {
            TempData["ErrorMessage"] = "The stored document could not be found.";
            return RedirectToPage("/Employees/Details", new { id = employeeId });
        }

        var downloadName = string.IsNullOrWhiteSpace(record.OriginalFileName)
            ? $"{record.Document}.pdf"
            : record.OriginalFileName;

        var contentType = string.IsNullOrWhiteSpace(record.ContentType)
            ? "application/octet-stream"
            : record.ContentType;

        return File(stream, contentType, downloadName);
    }

    private bool EnsureLoggedIn(out IActionResult? redirect)
    {
        if (_userContext.GetCurrentUser() is null)
        {
            redirect = RedirectToPage("/Login/Index", new { returnUrl = Url.Page("/Employees/Compliance/Download", new { employeeId = RouteData.Values["employeeId"], id = RouteData.Values["id"] }) });
            return false;
        }

        redirect = null;
        return true;
    }
}

