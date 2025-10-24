using Microsoft.EntityFrameworkCore;
using StaffSense.Web.Data;
using StaffSense.Web.Data.Entities;
using StaffSense.Web.Models;
using StaffSense.Web.Models.Employees;

namespace StaffSense.Web.Services;

public interface IEmployeeDirectoryService
{
    Task<bool> EmployeeIdExistsAsync(string tenantId, string employeeId, CancellationToken cancellationToken = default);
    Task<EmployeeEntity?> GetByEmployeeIdAsync(string tenantId, string employeeId, CancellationToken cancellationToken = default);
    Task<EmployeeEntity> CreateAsync(string tenantId, EmployeeInputModel input, CancellationToken cancellationToken = default);
    Task UpdateAsync(EmployeeEntity entity, EmployeeInputModel input, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<JobRoleEntity>> ListJobRolesAsync(string tenantId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<EmployeeSummary>> ListManagersAsync(string tenantId, string? excludeEmployeeId, CancellationToken cancellationToken = default);
    Task<EmployeeMutationResult> DeactivateAsync(string tenantId, string employeeId, CancellationToken cancellationToken = default);
    Task<EmployeeMutationResult> DeleteAsync(string tenantId, string employeeId, CancellationToken cancellationToken = default);
}

public sealed record EmployeeSummary(string EmployeeId, string EmployeeName);

public sealed record EmployeeMutationResult(bool Succeeded, string Message)
{
    public static EmployeeMutationResult Success(string message) => new(true, message);
    public static EmployeeMutationResult Failure(string message) => new(false, message);
}

public sealed class EmployeeDirectoryService : IEmployeeDirectoryService
{
    private readonly StaffSenseDbContext _dbContext;

    public EmployeeDirectoryService(StaffSenseDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> EmployeeIdExistsAsync(string tenantId, string employeeId, CancellationToken cancellationToken = default)
        => _dbContext.Employees
            .AnyAsync(e => e.TenantId == tenantId && e.EmployeeId == employeeId, cancellationToken);

    public Task<EmployeeEntity?> GetByEmployeeIdAsync(string tenantId, string employeeId, CancellationToken cancellationToken = default)
        => _dbContext.Employees
            .Include(e => e.JobRole)
                .ThenInclude(r => r!.Requirements)
            .Include(e => e.Compliance)
            .Include(e => e.LeaveBalances)
            .FirstOrDefaultAsync(e => e.TenantId == tenantId && e.EmployeeId == employeeId, cancellationToken);

    public async Task<EmployeeEntity> CreateAsync(string tenantId, EmployeeInputModel input, CancellationToken cancellationToken = default)
    {
        var entity = new EmployeeEntity
        {
            TenantId = tenantId,
            CreatedAtUtc = DateTime.UtcNow
        };

        ApplyInput(entity, input);
        await ApplyJobRoleMetadataAsync(entity, input.JobRoleId, cancellationToken);

        if (string.IsNullOrWhiteSpace(entity.AzureAdObjectId))
        {
            entity.AzureAdObjectId = Guid.NewGuid().ToString();
        }

        _dbContext.Employees.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(EmployeeEntity entity, EmployeeInputModel input, CancellationToken cancellationToken = default)
    {
        ApplyInput(entity, input);
        await ApplyJobRoleMetadataAsync(entity, input.JobRoleId, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<JobRoleEntity>> ListJobRolesAsync(string tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.JobRoles
            .AsNoTracking()
            .Include(r => r.Requirements)
            .Where(r => r.TenantId == tenantId)
            .OrderBy(r => r.Name)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<EmployeeSummary>> ListManagersAsync(string tenantId, string? excludeEmployeeId, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Employees
            .AsNoTracking()
            .Where(e => e.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(excludeEmployeeId))
        {
            query = query.Where(e => e.EmployeeId != excludeEmployeeId);
        }

        var employees = await query
            .OrderBy(e => e.EmployeeName)
            .Select(e => new EmployeeSummary(e.EmployeeId, string.IsNullOrWhiteSpace(e.EmployeeName) ? e.EmployeeId : e.EmployeeName))
            .ToArrayAsync(cancellationToken);

        return employees;
    }

    public async Task<EmployeeMutationResult> DeactivateAsync(string tenantId, string employeeId, CancellationToken cancellationToken = default)
    {
        var employee = await _dbContext.Employees
            .FirstOrDefaultAsync(e => e.TenantId == tenantId && e.EmployeeId == employeeId, cancellationToken);

        if (employee is null)
        {
            return EmployeeMutationResult.Failure("Employee not found.");
        }

        if (!employee.IsActive && employee.EmploymentStatus == EmploymentStatus.Terminated)
        {
            return EmployeeMutationResult.Success("Employee is already inactive.");
        }

        employee.IsActive = false;
        employee.EmploymentStatus = EmploymentStatus.Terminated;
        employee.TerminationDate ??= DateOnly.FromDateTime(DateTime.UtcNow);
        employee.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return EmployeeMutationResult.Success("Employee has been deactivated.");
    }

    public async Task<EmployeeMutationResult> DeleteAsync(string tenantId, string employeeId, CancellationToken cancellationToken = default)
    {
        var employee = await _dbContext.Employees
            .Include(e => e.Compliance)
            .Include(e => e.LeaveBalances)
            .Include(e => e.LeaveRequests)
            .Include(e => e.CalendarEntries)
            .FirstOrDefaultAsync(e => e.TenantId == tenantId && e.EmployeeId == employeeId, cancellationToken);

        if (employee is null)
        {
            return EmployeeMutationResult.Failure("Employee not found.");
        }

        var blockers = new List<string>();

        if (employee.Compliance.Any())
        {
            blockers.Add("compliance records");
        }

        var hasLeaveHistory = employee.LeaveRequests.Any()
            || employee.LeaveBalances.Any(b => b.TotalAllocated > 0 || b.Used > 0 || b.Pending > 0)
            || employee.CalendarEntries.Any();

        if (hasLeaveHistory)
        {
            blockers.Add("leave history");
        }

        if (blockers.Count > 0)
        {
            var reason = string.Join(" and ", blockers);
            return EmployeeMutationResult.Failure($"Cannot delete employee because {reason} exist. Deactivate instead.");
        }

        _dbContext.Employees.Remove(employee);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return EmployeeMutationResult.Success("Employee has been deleted.");
    }

    private static void ApplyInput(EmployeeEntity entity, EmployeeInputModel input)
    {
        entity.EmployeeId = input.EmployeeId.Trim();
        entity.FirstName = input.FirstName.Trim();
        entity.LastName = input.LastName.Trim();
        entity.EmployeeName = $"{entity.FirstName} {entity.LastName}".Trim();
        entity.Email = input.Email.Trim();
        entity.PhoneNumber = input.PhoneNumber.Trim();
        entity.JobTitle = input.JobTitle.Trim();
        entity.PrimaryRole = input.PrimaryRole.Trim();
        entity.Department = input.Department.Trim();
        entity.ManagerEmployeeId = string.IsNullOrWhiteSpace(input.ManagerEmployeeId) ? string.Empty : input.ManagerEmployeeId.Trim();
        entity.EmploymentType = input.EmploymentType;
        entity.EmploymentStatus = input.EmploymentStatus;
        entity.Location = input.Location.Trim();
        entity.HireDate = input.HireDate;
        entity.ProbationEndDate = input.ProbationEndDate;
        entity.TerminationDate = input.TerminationDate;
        entity.DateOfBirth = input.DateOfBirth;
        entity.EmergencyContactName = input.EmergencyContactName.Trim();
        entity.EmergencyContactPhone = input.EmergencyContactPhone.Trim();
        entity.EmergencyContactRelationship = input.EmergencyContactRelationship.Trim();
        entity.AzureAdObjectId = string.IsNullOrWhiteSpace(input.AzureAdObjectId) ? entity.AzureAdObjectId : input.AzureAdObjectId.Trim();
        entity.IsActive = input.EmploymentStatus is EmploymentStatus.Active or EmploymentStatus.OnLeave;
        entity.JobRoleId = input.JobRoleId;
        entity.UpdatedAtUtc = DateTime.UtcNow;
    }

    private async Task ApplyJobRoleMetadataAsync(EmployeeEntity entity, int? jobRoleId, CancellationToken cancellationToken)
    {
        if (!jobRoleId.HasValue)
        {
            entity.JobRoleId = null;
            entity.JobRole = null;
            return;
        }

        var jobRole = await _dbContext.JobRoles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == jobRoleId.Value, cancellationToken);

        if (jobRole is null)
        {
            entity.JobRoleId = null;
            entity.JobRole = null;
            return;
        }

        entity.JobRoleId = jobRole.Id;
        entity.JobRole = null;

        if (string.IsNullOrWhiteSpace(entity.JobTitle))
        {
            entity.JobTitle = jobRole.Name;
        }

        if (string.IsNullOrWhiteSpace(entity.PrimaryRole))
        {
            entity.PrimaryRole = jobRole.Name;
        }

        if (string.IsNullOrWhiteSpace(entity.Department))
        {
            entity.Department = jobRole.Department;
        }
    }
}
