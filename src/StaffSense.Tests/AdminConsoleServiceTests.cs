using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StaffSense.Web.Data;
using StaffSense.Web.Data.Entities;
using StaffSense.Web.Models;
using StaffSense.Web.Models.Admin;
using StaffSense.Web.Models.MasterDocuments;
using StaffSense.Web.Services;
using Xunit;

public class AdminConsoleServiceTests
{
    [Fact]
    public async Task GetRoleSummariesAsync_ComputesAssignmentsAndRequirements()
    {
        await using var context = CreateContext();

        var role = new JobRoleEntity
        {
            TenantId = "demo",
            RoleId = "QA-SPEC",
            Name = "QA Specialist",
            Department = "Quality",
            RiskTier = "High",
            Description = "Handles quality checks",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-10),
            UpdatedAtUtc = DateTime.UtcNow.AddDays(-2)
        };
        role.Requirements.Add(new JobRoleComplianceRequirementEntity
        {
            Document = "GMP Certificate",
            Category = "Compliance",
            Importance = 2,
            Notes = "Renew annually",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-10)
        });

        context.JobRoles.Add(role);
        await context.SaveChangesAsync();

        context.Employees.Add(new EmployeeEntity
        {
            TenantId = "demo",
            EmployeeId = "E001",
            FirstName = "Alex",
            LastName = "Smith",
            EmployeeName = "Alex Smith",
            Email = "alex@example.com",
            Department = "Quality",
            JobTitle = "QA Specialist",
            PrimaryRole = "QA Specialist",
            JobRoleId = role.Id,
            EmploymentStatus = EmploymentStatus.Active,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        var service = new AdminConsoleService(context);
        var summaries = await service.GetRoleSummariesAsync();

        var summary = Assert.Single(summaries);
        Assert.Equal("QA-SPEC", summary.RoleKey);
        Assert.Equal("QA Specialist", summary.RoleName);
        Assert.Equal("Quality", summary.Department);
        Assert.Equal(1, summary.AssignedEmployees);
        Assert.Contains(summary.ComplianceRequirements, req => req.Contains("GMP Certificate"));
    }

    [Fact]
    public async Task CreateRoleAsync_PersistsRoleWithRequirements()
    {
        await using var context = CreateContext();
        var service = new AdminConsoleService(context);

        var input = new RoleInputModel
        {
            RoleId = "QA-LEAD",
            Name = "QA Lead",
            Department = "Quality",
            RiskTier = "Medium",
            Description = "Oversees QA operations",
            Requirements =
            {
                new RoleRequirementInput { Document = "Leadership Certificate", Category = "Training", Importance = 3, Notes = "Update every 2 years" }
            }
        };

        var id = await service.CreateRoleAsync(input);

        var role = await context.JobRoles
            .Include(r => r.Requirements)
            .SingleAsync(r => r.Id == id);

        Assert.Equal("QA-LEAD", role.RoleId);
        Assert.Single(role.Requirements);
        Assert.Equal("Leadership Certificate", role.Requirements.First().Document);
    }

    [Fact]
    public async Task UpdateRoleAsync_ReplacesRequirements()
    {
        await using var context = CreateContext();
        var seedRole = new JobRoleEntity
        {
            TenantId = "demo",
            RoleId = "OPS-MGR",
            Name = "Operations Manager",
            Department = "Operations",
            RiskTier = "Medium",
            Description = "Initial description",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };
        seedRole.Requirements.Add(new JobRoleComplianceRequirementEntity
        {
            Document = "Old Requirement",
            Category = "Legacy",
            Importance = 1,
            CreatedAtUtc = DateTime.UtcNow
        });
        context.JobRoles.Add(seedRole);
        await context.SaveChangesAsync();

        var service = new AdminConsoleService(context);
        var updateInput = new RoleInputModel
        {
            RoleId = "OPS-MGR",
            Name = "Operations Manager",
            Department = "Operations",
            RiskTier = "High",
            Description = "Updated description",
            Requirements =
            {
                new RoleRequirementInput { Document = "Safety Audit", Category = "Compliance", Importance = 4 }
            }
        };

        await service.UpdateRoleAsync(seedRole.Id, updateInput);

        var role = await context.JobRoles
            .Include(r => r.Requirements)
            .SingleAsync(r => r.Id == seedRole.Id);

        Assert.Equal("Updated description", role.Description);
        Assert.Equal("High", role.RiskTier);
        var requirement = Assert.Single(role.Requirements);
        Assert.Equal("Safety Audit", requirement.Document);
        Assert.Equal(4, requirement.Importance);
    }

    [Fact]
    public async Task DeleteRoleAsync_EnforcesAssignments()
    {
        await using var context = CreateContext();
        var role = new JobRoleEntity
        {
            TenantId = "demo",
            RoleId = "HR-ADMIN",
            Name = "HR Admin",
            Department = "HR",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };
        context.JobRoles.Add(role);
        await context.SaveChangesAsync();

        var service = new AdminConsoleService(context);

        // Create employee referencing role to block deletion.
        context.Employees.Add(new EmployeeEntity
        {
            TenantId = "demo",
            EmployeeId = "E100",
            FirstName = "Jordan",
            LastName = "Miles",
            EmployeeName = "Jordan Miles",
            Email = "jordan@example.com",
            JobRoleId = role.Id,
            EmploymentStatus = EmploymentStatus.Active,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        var blocked = await service.DeleteRoleAsync(role.Id);
        Assert.False(blocked.Succeeded);

        // Remove employee and retry.
        context.Employees.RemoveRange(context.Employees);
        await context.SaveChangesAsync();

        var result = await service.DeleteRoleAsync(role.Id);
        Assert.True(result.Succeeded);
        Assert.False(await context.JobRoles.AnyAsync());
    }

    [Fact]
    public async Task GetOptionSetsAsync_ReturnsConfiguredOptions()
    {
        await using var context = CreateContext();

        var definition = new FieldDefinitionEntity
        {
            TenantId = "demo",
            Module = "MasterDocuments",
            FieldKey = "DocType",
            Label = "Document Type",
            DataType = "list",
            IsRequired = true,
            RequiresApproval = false,
            Description = "Allowed master document types",
            CreatedBy = "System",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-5),
            UpdatedAtUtc = DateTime.UtcNow.AddDays(-1)
        };
        definition.Options.Add(new FieldOptionEntity { Value = "SOP", Label = "Standard Operating Procedure", SortOrder = 1, IsActive = true });
        definition.Options.Add(new FieldOptionEntity { Value = "POL", Label = "Policy", SortOrder = 2, IsActive = false });

        context.FieldDefinitions.Add(definition);
        await context.SaveChangesAsync();

        var service = new AdminConsoleService(context);
        var optionSets = await service.GetOptionSetsAsync();

        var set = Assert.Single(optionSets);
        Assert.Equal("DocType", set.FieldKey);
        Assert.Equal(2, set.Options.Count);
        Assert.Contains(set.Options, option => option.Value == "SOP" && option.IsActive);
    }

    [Fact]
    public async Task GetApprovalQueueAsync_ReturnsOutstandingRoles()
    {
        await using var context = CreateContext();

        var document = new MasterDocumentEntity
        {
            TenantId = "demo",
            DocumentKey = "DOC-001",
            DocNumber = "SOP-QA-2025-05",
            Title = "Queue SOP",
            Type = "SOP",
            Status = MasterDocumentStatus.InReview.ToString(),
            CreatedBy = "System",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
            UpdatedBy = "System",
            UpdatedAtUtc = DateTime.UtcNow
        };

        var version = new MasterDocumentVersionEntity
        {
            MasterDocument = document,
            VersionLabel = "v1.0",
            Stage = MasterDocumentWorkflowStage.Review.ToString(),
            Status = MasterDocumentStatus.InReview.ToString(),
            UploadedBy = "QA Lead",
            UploadedAtUtc = DateTime.UtcNow.AddHours(-3)
        };

        version.QualityChecklist.Add(new MasterDocumentQualityChecklistEntity
        {
            ChecklistName = "Content",
            Category = "Structure",
            Item = "Reviewer sign-off",
            IsMandatory = true,
            RequiredRole = "Reviewer",
            Severity = MasterDocumentTaskSeverity.High.ToString(),
            Sequence = 1,
            IsCompleted = false
        });

        context.MasterDocumentVersions.Add(version);
        await context.SaveChangesAsync();

        var service = new AdminConsoleService(context);
        var queue = await service.GetApprovalQueueAsync();

        var item = Assert.Single(queue);
        Assert.Equal(document.DocNumber, item.DocNumber);
        Assert.Contains("Reviewer", item.OutstandingRoles);
    }

    private static StaffSenseDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<StaffSenseDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new StaffSenseDbContext(options);
    }
}
