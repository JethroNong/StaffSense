using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using StaffSense.Web.Data;
using StaffSense.Web.Data.Entities;
using StaffSense.Web.Models;
using StaffSense.Web.Models.Employees;
using StaffSense.Web.Pages.Employees.Compliance;
using Microsoft.Extensions.Options;
using StaffSense.Web.Services;
using Xunit;

namespace StaffSense.Tests.Compliance;

public class CompliancePagesTests
{
    [Fact]
    public async Task EditModel_OnPostAsync_ReplacesDocument_AndUpdatesMetadata()
    {
        using var context = CreateContext(withExistingFile: true, out var employee, out var record);
        var storage = new FakeStorage();
        var model = new EditModel(context, new FakeUserContext(), storage, Options.Create(new ComplianceExpiryMonitorOptions()));
        ConfigurePage(model);

        var newFileBytes = new byte[] { 1, 2, 3, 4 };
        var stream = new MemoryStream(newFileBytes);
        var formFile = new FormFile(stream, 0, newFileBytes.Length, "file", "updated.pdf")
        {
            Headers = new HeaderDictionary(),
            ContentType = "application/pdf"
        };

        model.Input = new EmployeeComplianceEditModel
        {
            Document = "Renewed Safety Certificate",
            Category = "Safety",
            Importance = 1,
            Status = ComplianceStatus.Valid,
            IssuedDate = record.IssuedDate,
            ExpiryDate = record.ExpiryDate,
            IssuedBy = "Safety Board",
            ReferenceNumber = "SAFE-2025",
            Notes = "Renewed after annual audit",
            DocumentFile = formFile
        };

        var oldStoredFile = record.StoredFileName;
        var result = await model.OnPostAsync(employee.EmployeeId, record.Id);

        var redirect = Assert.IsType<RedirectToPageResult>(result);
        Assert.Equal("/Employees/Details", redirect.PageName);
        Assert.Equal(employee.EmployeeId, redirect.RouteValues!["id"]);

        var updatedRecord = context.ComplianceSnapshots.AsNoTracking().Single(r => r.Id == record.Id);
        Assert.Equal("Renewed Safety Certificate", updatedRecord.Document);
        Assert.Equal("Safety Board", updatedRecord.IssuedBy);
        Assert.Equal("SAFE-2025", updatedRecord.ReferenceNumber);
        Assert.Equal("application/pdf", updatedRecord.ContentType);
        Assert.Equal("updated.pdf", updatedRecord.OriginalFileName);
        Assert.Equal(newFileBytes.Length, updatedRecord.FileSizeBytes);
        Assert.NotEqual(oldStoredFile, updatedRecord.StoredFileName);

        Assert.Single(storage.SavedFiles);
        Assert.Equal(employee.EmployeeId, storage.SavedFiles.Single().EmployeeId);
        Assert.Equal("updated.pdf", storage.SavedFiles.Single().File.FileName);
        Assert.Single(storage.DeletedFiles, oldStoredFile);

        Assert.Equal($"Updated '{updatedRecord.Document}' for {employee.EmployeeName}.", model.TempData["StatusMessage"]);
    }

    [Fact]
    public async Task DeleteModel_OnPostAsync_RemovesRecord_AndAttachment()
    {
        using var context = CreateContext(withExistingFile: true, out var employee, out var record);
        var storage = new FakeStorage();
        var model = new DeleteModel(context, new FakeUserContext(), storage);
        ConfigurePage(model);

        var oldStoredFile = record.StoredFileName;
        var oldDocument = record.Document;

        var result = await model.OnPostAsync(employee.EmployeeId, record.Id);

        var redirect = Assert.IsType<RedirectToPageResult>(result);
        Assert.Equal("/Employees/Details", redirect.PageName);
        Assert.Equal(employee.EmployeeId, redirect.RouteValues!["id"]);

        Assert.Empty(context.ComplianceSnapshots);
        Assert.Contains(oldStoredFile, storage.DeletedFiles);
        Assert.Equal($"Removed '{oldDocument}' for {employee.EmployeeName}.", model.TempData["StatusMessage"]);
    }

    [Fact]
    public void DetailsModel_OnGet_NoComplianceRecords_ReturnsMissingStatus()
    {
        var options = new DbContextOptionsBuilder<StaffSenseDbContext>()
            .UseInMemoryDatabase($"details-page-{Guid.NewGuid():N}")
            .Options;

        using var context = new StaffSenseDbContext(options);

        var jobRole = new JobRoleEntity
        {
            TenantId = "demo",
            RoleId = "ROLE-001",
            Name = "Safety Officer",
            Description = "Manages safety documentation"
        };
        jobRole.Requirements.Add(new JobRoleComplianceRequirementEntity
        {
            Document = "Safety Certificate",
            Category = "Safety",
            Importance = 1,
            Notes = "Annual renewal"
        });

        var employee = new EmployeeEntity
        {
            TenantId = "demo",
            EmployeeId = "EMP-200",
            FirstName = "Jordan",
            LastName = "Smith",
            JobRole = jobRole,
            Compliance = null!
        };

        context.JobRoles.Add(jobRole);
        context.Employees.Add(employee);
        context.SaveChanges();

        var directoryService = new EmployeeDirectoryService(context);
        var model = new StaffSense.Web.Pages.Employees.DetailsModel(context, new FakeUserContext(), directoryService, Options.Create(new ComplianceExpiryMonitorOptions { ExpiryLeadDays = 30 }));
        ConfigurePage(model);

        var result = model.OnGet(employee.EmployeeId);

        Assert.IsType<PageResult>(result);
        Assert.Equal(ComplianceStatus.Missing, model.ComplianceStatus);
        Assert.Single(model.RoleRequirements);
        Assert.False(model.HasComplianceRecords);
    }
    private static StaffSenseDbContext CreateContext(bool withExistingFile, out EmployeeEntity employee, out ComplianceSnapshotEntity record)
    {
        var options = new DbContextOptionsBuilder<StaffSenseDbContext>()
            .UseInMemoryDatabase(databaseName: $"staffsense-compliance-{Guid.NewGuid():N}")
            .Options;

        var context = new StaffSenseDbContext(options);

        employee = new EmployeeEntity
        {
            TenantId = "demo",
            EmployeeId = "EMP-001",
            FirstName = "Alice",
            LastName = "Johnson",
            EmployeeName = "Alice Johnson",
            Email = "alice@example.com",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        context.Employees.Add(employee);
        context.SaveChanges();

        record = new ComplianceSnapshotEntity
        {
            EmployeeId = employee.Id,
            Document = "Safety Certificate",
            Category = "Safety",
            Importance = 1,
            Status = ComplianceStatus.Valid,
            IssuedDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(-6)),
            ExpiryDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(6)),
            IssuedBy = "Safety Board",
            ReferenceNumber = "SAFE-2024",
            Notes = "Initial certification",
            StoredFileName = withExistingFile ? "EMP-001/old.pdf" : string.Empty,
            OriginalFileName = withExistingFile ? "old.pdf" : string.Empty,
            ContentType = withExistingFile ? "application/pdf" : string.Empty,
            FileSizeBytes = withExistingFile ? 1024 : 0,
            StorageProvider = withExistingFile ? ComplianceDocumentProviders.Local : string.Empty,
            DocumentChecksum = withExistingFile ? "HASH" : string.Empty,
            UploadedAtUtc = DateTime.UtcNow,
            CapturedAtUtc = DateTime.UtcNow
        };

        context.ComplianceSnapshots.Add(record);
        context.SaveChanges();

        employee.Compliance = new List<ComplianceSnapshotEntity> { record };
        record.Employee = employee;

        return context;
    }

    private static void ConfigurePage(PageModel page)
    {
        var httpContext = new DefaultHttpContext();
        page.PageContext = new PageContext(new ActionContext(httpContext, new RouteData(), new PageActionDescriptor()));
        page.TempData = new TempDataDictionary(httpContext, new TestTempDataProvider());
    }

    private sealed class FakeStorage : IComplianceDocumentStorage
    {
        public List<string> DeletedFiles { get; } = new();
        public List<(string EmployeeId, IFormFile File)> SavedFiles { get; } = new();

        public Task<ComplianceDocumentInfo> SaveAsync(string employeeId, IFormFile file, CancellationToken cancellationToken = default)
        {
            SavedFiles.Add((employeeId, file));
            var storedPath = $"{employeeId}/{Guid.NewGuid():N}{Path.GetExtension(file.FileName)}";
            return Task.FromResult(new ComplianceDocumentInfo(
                StorageKey: storedPath,
                OriginalFileName: file.FileName,
                ContentType: string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType,
                FileSizeBytes: file.Length,
                Provider: ComplianceDocumentProviders.Local,
                Checksum: "TEST-CHECKSUM"));
        }

        public Task<Stream?> OpenReadAsync(string storageKey, CancellationToken cancellationToken = default)
            => Task.FromResult<Stream?>(null);

        public Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default)
        {
            DeletedFiles.Add(storageKey);
            return Task.CompletedTask;
        }

        public Task<Uri?> GetDownloadUriAsync(string storageKey, TimeSpan lifetime, CancellationToken cancellationToken = default)
            => Task.FromResult<Uri?>(null);
    }

    private sealed class FakeUserContext : IDemoUserContext
    {
        private DemoUser? _user = new("Admin", "Test Admin");

        public DemoUser? GetCurrentUser() => _user;

        public void SetCurrentUser(DemoUser user) => _user = user;

        public void Clear() => _user = null;
    }

    private sealed class TestTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object?> LoadTempData(HttpContext context) => new Dictionary<string, object?>();

        public void SaveTempData(HttpContext context, IDictionary<string, object?> values)
        {
            foreach (var (key, value) in values)
            {
                context.Items[$"TempData-{key}"] = value;
            }
        }
    }
}





