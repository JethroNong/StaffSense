using Microsoft.EntityFrameworkCore;
using StaffSense.Web.Data;
using StaffSense.Web.Data.Entities;
using StaffSense.Web.Models;
using StaffSense.Web.Models.Admin;
using StaffSense.Web.Models.MasterDocuments;

namespace StaffSense.Web.Services;

public interface IAdminConsoleService
{
    Task<IReadOnlyCollection<AdminRoleSummary>> GetRoleSummariesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AdminTeamSummary>> GetTeamSummariesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AdminFieldDefinitionSummary>> GetFieldDefinitionsAsync(string? module = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AdminApprovalQueueItem>> GetApprovalQueueAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AdminOptionSetSummary>> GetOptionSetsAsync(CancellationToken cancellationToken = default);
    Task<RoleDetail?> GetRoleAsync(int roleId, CancellationToken cancellationToken = default);
    Task<int> CreateRoleAsync(RoleInputModel input, CancellationToken cancellationToken = default);
    Task UpdateRoleAsync(int roleId, RoleInputModel input, CancellationToken cancellationToken = default);
    Task<RoleDeletionResult> DeleteRoleAsync(int roleId, CancellationToken cancellationToken = default);
}

public sealed class AdminConsoleService : IAdminConsoleService
{
    private const string DefaultTenantId = "demo";

    private readonly StaffSenseDbContext _dbContext;

    public AdminConsoleService(StaffSenseDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<AdminRoleSummary>> GetRoleSummariesAsync(CancellationToken cancellationToken = default)
    {
        var roles = await _dbContext.JobRoles
            .AsNoTracking()
            .Include(r => r.Requirements)
            .Where(r => r.TenantId == DefaultTenantId)
            .OrderBy(r => r.Name)
            .ToListAsync(cancellationToken);

        var employeeCounts = await _dbContext.Employees
            .AsNoTracking()
            .Where(e => e.TenantId == DefaultTenantId && e.JobRoleId != null)
            .GroupBy(e => e.JobRoleId!.Value)
            .Select(g => new { RoleId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.RoleId, x => x.Count, cancellationToken);

        return roles
            .Select(role =>
            {
                var requirements = role.Requirements
                    .OrderByDescending(req => req.Importance)
                    .Select(req => string.IsNullOrWhiteSpace(req.Category)
                        ? $"{req.Document} (Tier {req.Importance})"
                        : $"{req.Document} – {req.Category} (Tier {req.Importance})")
                    .ToArray();

                employeeCounts.TryGetValue(role.Id, out var assigned);

                return new AdminRoleSummary(
                    role.Id,
                    role.RoleId,
                    role.Name,
                    string.IsNullOrWhiteSpace(role.Department) ? "General" : role.Department,
                    string.IsNullOrWhiteSpace(role.RiskTier) ? "Medium" : role.RiskTier,
                    role.Description,
                    assigned,
                    requirements);
            })
            .ToArray();
    }

    public async Task<IReadOnlyCollection<AdminTeamSummary>> GetTeamSummariesAsync(CancellationToken cancellationToken = default)
    {
        var employees = await _dbContext.Employees
            .AsNoTracking()
            .Include(e => e.Compliance)
            .Where(e => e.TenantId == DefaultTenantId)
            .ToListAsync(cancellationToken);

        var managers = employees.ToDictionary(e => e.EmployeeId, e => e.EmployeeName ?? e.EmployeeId, StringComparer.OrdinalIgnoreCase);

        var summaries = employees
            .GroupBy(e => string.IsNullOrWhiteSpace(e.Department) ? "Unassigned" : e.Department)
            .Select(group =>
            {
                var headcount = group.Count();
                var active = group.Count(e => e.IsActive);
                var complianceRecords = group.SelectMany(e => e.Compliance).ToList();
                var pendingCompliance = complianceRecords.Count(c => c.Status != ComplianceStatus.Valid);
                var totalCompliance = complianceRecords.Count;
                var complianceRate = totalCompliance == 0
                    ? 100m
                    : Math.Round((decimal)(totalCompliance - pendingCompliance) / totalCompliance * 100, 1);

                var primaryManagerId = group
                    .Where(e => !string.IsNullOrWhiteSpace(e.ManagerEmployeeId))
                    .GroupBy(e => e.ManagerEmployeeId!, StringComparer.OrdinalIgnoreCase)
                    .OrderByDescending(g => g.Count())
                    .Select(g => g.Key)
                    .FirstOrDefault();

                var managerName = !string.IsNullOrWhiteSpace(primaryManagerId) && managers.TryGetValue(primaryManagerId, out var foundManager)
                    ? foundManager
                    : group.OrderBy(e => e.EmployeeName).FirstOrDefault()?.EmployeeName ?? "Unassigned";

                return new AdminTeamSummary(
                    group.Key,
                    headcount,
                    active,
                    pendingCompliance,
                    managerName,
                    complianceRate);
            })
            .OrderByDescending(summary => summary.Headcount)
            .ToArray();

        return summaries;
    }

    public async Task<IReadOnlyCollection<AdminFieldDefinitionSummary>> GetFieldDefinitionsAsync(string? module = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.FieldDefinitions
            .AsNoTracking()
            .Include(f => f.Options)
            .Where(f => f.TenantId == DefaultTenantId);

        if (!string.IsNullOrWhiteSpace(module))
        {
            query = query.Where(f => f.Module == module);
        }

        var definitions = await query
            .OrderBy(f => f.Module)
            .ThenBy(f => f.FieldKey)
            .ToListAsync(cancellationToken);

        return definitions
            .Select(definition => new AdminFieldDefinitionSummary(
                definition.FieldKey,
                definition.Label,
                definition.Module,
                definition.DataType,
                definition.IsRequired,
                definition.RequiresApproval,
                definition.Description,
                definition.Options
                    .OrderBy(option => option.SortOrder)
                    .Select(option => new AdminFieldOptionSummary(option.Value, option.Label, option.SortOrder, option.IsActive))
                    .ToArray()))
            .ToArray();
    }

    public async Task<IReadOnlyCollection<AdminApprovalQueueItem>> GetApprovalQueueAsync(CancellationToken cancellationToken = default)
    {
        var versions = await _dbContext.MasterDocumentVersions
            .AsNoTracking()
            .Include(v => v.MasterDocument)
            .Include(v => v.Approvals)
            .Include(v => v.QualityChecklist)
            .Where(v => v.MasterDocument.TenantId == DefaultTenantId)
            .Where(v => v.Stage == MasterDocumentWorkflowStage.Review.ToString() || v.Stage == MasterDocumentWorkflowStage.Approval.ToString())
            .OrderByDescending(v => v.UploadedAtUtc)
            .ToListAsync(cancellationToken);

        return versions
            .Select(version =>
            {
                var outstandingRoles = version.QualityChecklist
                    .Where(item => item.IsMandatory && !item.IsCompleted && !string.IsNullOrWhiteSpace(item.RequiredRole))
                    .Select(item => item.RequiredRole!)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (!outstandingRoles.Any())
                {
                    outstandingRoles.AddRange(new[] { "Reviewer", "Approver" });
                }

                var approvedRoles = new HashSet<string>(
                    (version.Approvals ?? Array.Empty<MasterDocumentApprovalRecordEntity>())
                        .Select(approval => approval.Role)
                        .Where(role => !string.IsNullOrWhiteSpace(role))
                        .Select(role => role!.Trim()),
                    StringComparer.OrdinalIgnoreCase);

                outstandingRoles = outstandingRoles
                    .Where(role => !approvedRoles.Contains(role))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (!outstandingRoles.Any() && approvedRoles.Count < 2)
                {
                    outstandingRoles.Add("Approver");
                }

                return new AdminApprovalQueueItem(
                    version.MasterDocumentId,
                    version.MasterDocument.DocNumber,
                    version.MasterDocument.Title,
                    version.Stage,
                    version.UploadedAtUtc,
                    outstandingRoles);
            })
            .Where(item => item.OutstandingRoles.Any())
            .ToArray();
    }

    public async Task<IReadOnlyCollection<AdminOptionSetSummary>> GetOptionSetsAsync(CancellationToken cancellationToken = default)
    {
        var definitions = await GetFieldDefinitionsAsync(null, cancellationToken);

        return definitions
            .Where(definition => definition.Options.Count > 0)
            .Select(definition => new AdminOptionSetSummary(
                definition.FieldKey,
                definition.Label,
                definition.Options))
            .ToArray();
    }

    public async Task<RoleDetail?> GetRoleAsync(int roleId, CancellationToken cancellationToken = default)
    {
        var role = await _dbContext.JobRoles
            .AsNoTracking()
            .Include(r => r.Requirements)
            .FirstOrDefaultAsync(r => r.Id == roleId && r.TenantId == DefaultTenantId, cancellationToken);

        if (role is null)
        {
            return null;
        }

        var requirements = role.Requirements
            .OrderByDescending(r => r.Importance)
            .ThenBy(r => r.Document)
            .Select(r => new RoleRequirementDetail(
                r.Id,
                r.Document,
                string.IsNullOrWhiteSpace(r.Category) ? null : r.Category,
                r.Importance,
                string.IsNullOrWhiteSpace(r.Notes) ? null : r.Notes))
            .ToArray();

        return new RoleDetail(
            role.Id,
            role.RoleId,
            role.Name,
            role.Department ?? string.Empty,
            role.RiskTier ?? string.Empty,
            role.Description ?? string.Empty,
            requirements);
    }

    public async Task<int> CreateRoleAsync(RoleInputModel input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        NormalizeRoleInput(input);

        if (await _dbContext.JobRoles.AnyAsync(r => r.TenantId == DefaultTenantId && r.RoleId == input.RoleId, cancellationToken))
        {
            throw new InvalidOperationException($"Role identifier '{input.RoleId}' already exists.");
        }

        var now = DateTime.UtcNow;
        var role = new JobRoleEntity
        {
            TenantId = DefaultTenantId,
            RoleId = input.RoleId,
            Name = input.Name,
            Department = input.Department,
            RiskTier = input.RiskTier,
            Description = input.Description,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        var requirements = SanitizeRequirements(input);
        foreach (var requirement in requirements)
        {
            role.Requirements.Add(ToRequirementEntity(requirement));
        }

        _dbContext.JobRoles.Add(role);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return role.Id;
    }

    public async Task UpdateRoleAsync(int roleId, RoleInputModel input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        NormalizeRoleInput(input);

        var role = await _dbContext.JobRoles
            .Include(r => r.Requirements)
            .FirstOrDefaultAsync(r => r.Id == roleId && r.TenantId == DefaultTenantId, cancellationToken);

        if (role is null)
        {
            throw new InvalidOperationException("Role not found.");
        }

        if (!string.Equals(role.RoleId, input.RoleId, StringComparison.OrdinalIgnoreCase))
        {
            var duplicate = await _dbContext.JobRoles
                .AnyAsync(r => r.TenantId == DefaultTenantId && r.RoleId == input.RoleId && r.Id != roleId, cancellationToken);
            if (duplicate)
            {
                throw new InvalidOperationException($"Role identifier '{input.RoleId}' already exists.");
            }
        }

        role.RoleId = input.RoleId;
        role.Name = input.Name;
        role.Department = input.Department;
        role.RiskTier = input.RiskTier;
        role.Description = input.Description;
        role.UpdatedAtUtc = DateTime.UtcNow;

        _dbContext.JobRoleComplianceRequirements.RemoveRange(role.Requirements);
        role.Requirements.Clear();

        foreach (var requirement in SanitizeRequirements(input))
        {
            role.Requirements.Add(ToRequirementEntity(requirement));
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<RoleDeletionResult> DeleteRoleAsync(int roleId, CancellationToken cancellationToken = default)
    {
        var role = await _dbContext.JobRoles
            .Include(r => r.Requirements)
            .FirstOrDefaultAsync(r => r.Id == roleId && r.TenantId == DefaultTenantId, cancellationToken);

        if (role is null)
        {
            return RoleDeletionResult.Failure("Role not found.");
        }

        var hasEmployees = await _dbContext.Employees
            .AnyAsync(e => e.TenantId == DefaultTenantId && e.JobRoleId == roleId, cancellationToken);

        if (hasEmployees)
        {
            return RoleDeletionResult.Failure("Cannot delete role because employees are assigned.");
        }

        _dbContext.JobRoleComplianceRequirements.RemoveRange(role.Requirements);
        _dbContext.JobRoles.Remove(role);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return RoleDeletionResult.Success("Role deleted successfully.");
    }

    private static void NormalizeRoleInput(RoleInputModel input)
    {
        input.RoleId = input.RoleId.Trim();
        input.Name = input.Name.Trim();
        input.Department = input.Department?.Trim() ?? string.Empty;
        input.RiskTier = input.RiskTier?.Trim() ?? string.Empty;
        input.Description = input.Description?.Trim() ?? string.Empty;
    }

    private static List<RoleRequirementInput> SanitizeRequirements(RoleInputModel input)
    {
        return input.Requirements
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

    private static JobRoleComplianceRequirementEntity ToRequirementEntity(RoleRequirementInput requirement)
    {
        return new JobRoleComplianceRequirementEntity
        {
            Document = requirement.Document,
            Category = requirement.Category ?? string.Empty,
            Importance = requirement.Importance,
            Notes = requirement.Notes ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow
        };
    }
}


