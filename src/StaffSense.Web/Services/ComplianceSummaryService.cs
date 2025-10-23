using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StaffSense.Web.Data;
using StaffSense.Web.Models;

namespace StaffSense.Web.Services;

public interface IComplianceSummaryService
{
    ComplianceDashboard GetDashboard();
    string BuildCsv();
}

public sealed class ComplianceSummaryService : IComplianceSummaryService
{
    private const string DefaultTenantId = "demo";
    private readonly StaffSenseDbContext _dbContext;
    private readonly int _expiryLeadDays;

    public ComplianceSummaryService(StaffSenseDbContext dbContext, IOptions<ComplianceExpiryMonitorOptions> expiryOptions)
    {
        _dbContext = dbContext;
        var configuredDays = expiryOptions.Value.ExpiryLeadDays;
        _expiryLeadDays = configuredDays <= 0 ? 30 : configuredDays;
    }

    public ComplianceDashboard GetDashboard()
    {
        var employees = _dbContext.Employees
            .AsNoTracking()
            .Include(e => e.JobRole!)
                .ThenInclude(r => r.Requirements)
            .Include(e => e.Compliance)
            .Where(e => e.TenantId == DefaultTenantId)
            .OrderBy(e => e.EmployeeName)
            .ToArray();

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var leadDate = today.AddDays(_expiryLeadDays);

        var summaries = employees
            .Select(employee => CreateSummary(employee, today, leadDate))
            .ToArray();

        var fullyCompliant = summaries.Count(e => e.OverallStatus == ComplianceStatus.Valid);
        var expiringSoon = summaries.Count(e => e.Items.Any(item => item.Status == ComplianceStatus.ExpiringSoon && item.Importance <= 2) || e.RoleRequirements.Any(r => r.Status == ComplianceStatus.ExpiringSoon && r.Importance <= 2));
        var criticalMissing = summaries.Count(e => e.Items.Any(item => item.Importance == 1 && item.Status == ComplianceStatus.Missing)
                                                 || e.RoleRequirements.Any(r => r.Importance == 1 && !r.IsSatisfied));

        return new ComplianceDashboard(
            TotalEmployees: summaries.Length,
            FullyCompliantCount: fullyCompliant,
            ExpiringSoonCount: expiringSoon,
            CriticalMissingCount: criticalMissing,
            Employees: summaries);
    }

    public string BuildCsv()
    {
        var dashboard = GetDashboard();
        var builder = new StringBuilder();
        builder.AppendLine("Employee Id,Employee Name,Category,Document,Importance,Status,Issued Date,Expiry Date,Issued By,Reference,Has Attachment");

        foreach (var employee in dashboard.Employees)
        {
            foreach (var item in employee.Items)
            {
                var issued = item.IssuedDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty;
                var expiry = item.ExpiryDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty;
                var hasAttachment = item.Attachment is not null ? "Yes" : "No";

                builder.AppendLine(string.Join(',',
                    Escape(employee.EmployeeId),
                    Escape(employee.EmployeeName),
                    Escape(item.Category),
                    Escape(item.Document),
                    item.Importance,
                    item.Status,
                    issued,
                    expiry,
                    Escape(item.IssuedBy),
                    Escape(item.ReferenceNumber),
                    hasAttachment));
            }
        }

        return builder.ToString();
    }

    private ComplianceEmployeeSummary CreateSummary(Data.Entities.EmployeeEntity employee, DateOnly today, DateOnly leadDate)
    {
        var items = employee.Compliance
            .OrderBy(c => c.Importance)
            .Select(c =>
            {
                var status = EvaluateStatus(c.Status, c.ExpiryDate, today, leadDate);
                return new ComplianceSnapshot(
                    Document: c.Document,
                    Category: string.IsNullOrWhiteSpace(c.Category) ? "General" : c.Category,
                    Importance: c.Importance,
                    Status: status,
                    IssuedDate: c.IssuedDate,
                    ExpiryDate: c.ExpiryDate,
                    IssuedBy: c.IssuedBy,
                    ReferenceNumber: c.ReferenceNumber,
                    Notes: c.Notes,
                    Attachment: string.IsNullOrWhiteSpace(c.StoredFileName)
                        ? null
                        : new ComplianceDocumentAttachment(
                            StoredFileName: c.StoredFileName,
                            OriginalFileName: c.OriginalFileName,
                            ContentType: c.ContentType,
                            FileSizeBytes: c.FileSizeBytes,
                            UploadedAtUtc: c.UploadedAtUtc,
                            StorageProvider: string.IsNullOrWhiteSpace(c.StorageProvider) ? ComplianceDocumentProviders.Local : c.StorageProvider,
                            DocumentChecksum: string.IsNullOrWhiteSpace(c.DocumentChecksum) ? null : c.DocumentChecksum));
            })
            .ToList();

        var roleRequirements = BuildRoleRequirements(employee, items, today, leadDate);

        var overall = DetermineOverallStatus(items, roleRequirements);

        var orderedItems = items
            .OrderBy(i => i.Importance)
            .ThenBy(i => i.Document)
            .ToArray();

        var orderedRequirements = roleRequirements.Count == 0
            ? Array.Empty<JobRoleRequirementStatus>()
            : roleRequirements
                .OrderBy(r => r.Importance)
                .ThenBy(r => r.Document)
                .ToArray();

        var displayName = string.IsNullOrWhiteSpace(employee.EmployeeName)
            ? $"{employee.FirstName} {employee.LastName}".Trim()
            : employee.EmployeeName;

        var jobRoleName = employee.JobRole?.Name;

        return new ComplianceEmployeeSummary(employee.EmployeeId, displayName, overall, orderedItems, jobRoleName, orderedRequirements);
    }

    private List<JobRoleRequirementStatus> BuildRoleRequirements(Data.Entities.EmployeeEntity employee, List<ComplianceSnapshot> items, DateOnly today, DateOnly leadDate)
    {
        var requirements = new List<JobRoleRequirementStatus>();
        var role = employee.JobRole;
        if (role is null || role.Requirements is null || role.Requirements.Count == 0)
        {
            return requirements;
        }

        var comparer = StringComparer.OrdinalIgnoreCase;
        foreach (var requirement in role.Requirements.OrderBy(r => r.Importance).ThenBy(r => r.Document))
        {
            var match = items.FirstOrDefault(i => comparer.Equals(i.Document, requirement.Document));
            if (match is null)
            {
                match = new ComplianceSnapshot(
                    Document: requirement.Document,
                    Category: string.IsNullOrWhiteSpace(requirement.Category) ? "General" : requirement.Category,
                    Importance: requirement.Importance,
                    Status: ComplianceStatus.Missing,
                    IssuedDate: null,
                    ExpiryDate: null,
                    IssuedBy: string.Empty,
                    ReferenceNumber: string.Empty,
                    Notes: requirement.Notes ?? string.Empty,
                    Attachment: null);
                items.Add(match);
            }
            var isSatisfied = match.Status == ComplianceStatus.Valid;
            requirements.Add(new JobRoleRequirementStatus(
                Document: requirement.Document,
                Category: string.IsNullOrWhiteSpace(requirement.Category) ? "General" : requirement.Category,
                Importance: requirement.Importance,
                Status: match.Status,
                IsSatisfied: isSatisfied,
                ExpiryDate: match.ExpiryDate,
                Notes: requirement.Notes ?? string.Empty));
        }

        return requirements;
    }

    private ComplianceStatus DetermineOverallStatus(IEnumerable<ComplianceSnapshot> items, IEnumerable<JobRoleRequirementStatus> requirements)
    {
        if (requirements.Any(r => !r.IsSatisfied && r.Importance == 1) || items.Any(i => i.Importance == 1 && i.Status == ComplianceStatus.Missing))
        {
            return ComplianceStatus.Missing;
        }

        if (requirements.Any(r => !r.IsSatisfied) || items.Any(i => i.Status == ComplianceStatus.Missing))
        {
            return ComplianceStatus.Missing;
        }

        if (requirements.Any(r => r.Status == ComplianceStatus.ExpiringSoon && r.Importance <= 2) || items.Any(i => i.Status == ComplianceStatus.ExpiringSoon && i.Importance <= 2))
        {
            return ComplianceStatus.ExpiringSoon;
        }

        return ComplianceStatus.Valid;
    }

    private ComplianceStatus EvaluateStatus(ComplianceStatus current, DateOnly? expiryDate, DateOnly today, DateOnly leadDate)
    {
        if (expiryDate is null)
        {
            return current;
        }

        if (expiryDate.Value < today)
        {
            return ComplianceStatus.Missing;
        }

        if (expiryDate.Value <= leadDate)
        {
            return ComplianceStatus.ExpiringSoon;
        }

        return ComplianceStatus.Valid;
    }

    private static string Escape(object value)
    {
        var s = value?.ToString() ?? string.Empty;
        if (s.Contains(',') || s.Contains('"'))
        {
            return $"\"{s.Replace("\"", "\"\"")}\"";
        }

        return s;
    }
}



