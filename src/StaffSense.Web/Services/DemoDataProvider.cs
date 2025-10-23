using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StaffSense.Web.Data;
using StaffSense.Web.Data.Entities;
using StaffSense.Web.Models;

namespace StaffSense.Web.Services;

public interface IDemoDataProvider
{
    DemoDataSnapshot GetSnapshot();
    IReadOnlyCollection<DemoPreset> GetPresets();
    void Refresh(string? presetId = null);
}

public sealed class DemoDataProvider : IDemoDataProvider
{
    private const string DefaultPresetId = "default";
    private const string DefaultTenantId = "demo";

    private readonly IWebHostEnvironment _environment;
    private readonly StaffSenseDbContext _dbContext;
    private readonly ILogger<DemoDataProvider> _logger;
    private readonly object _lock = new();

    private string _currentPresetId = DefaultPresetId;
    private decimal _maxAutoApprovalDays = 5;

    public DemoDataProvider(IWebHostEnvironment environment, StaffSenseDbContext dbContext, ILogger<DemoDataProvider> logger)
    {
        _environment = environment;
        _dbContext = dbContext;
        _logger = logger;
    }

    public DemoDataSnapshot GetSnapshot()
    {
        lock (_lock)
        {
            var employees = _dbContext.Employees
                .AsNoTracking()
                .Include(e => e.LeaveBalances)
                .Include(e => e.CalendarEntries)
                .Include(e => e.Compliance)
                .Where(e => e.TenantId == DefaultTenantId)
                .OrderBy(e => e.EmployeeName)
                .ToArray();

            var snapshots = employees.Select(employee =>
            {
                var displayName = string.IsNullOrWhiteSpace(employee.EmployeeName)
                    ? $"{employee.FirstName} {employee.LastName}".Trim()
                    : employee.EmployeeName;

                var balances = employee.LeaveBalances
                    .OrderBy(b => b.LeaveType)
                    .Select(b => new LeaveBalanceSummary(b.LeaveType, b.TotalAllocated, b.Used, b.Pending, b.Remaining))
                    .ToArray();

                var calendar = employee.CalendarEntries
                    .OrderBy(c => c.StartDate)
                    .Select(c => new LeaveCalendarEvent(c.StartDate, c.EndDate, c.DisplayName, c.LeaveType))
                    .ToArray();

                                var compliance = employee.Compliance
                    .OrderBy(c => c.Importance)
                    .Select(c => new ComplianceSnapshot(
                        Document: c.Document,
                        Category: string.IsNullOrWhiteSpace(c.Category) ? "General" : c.Category,
                        Importance: c.Importance,
                        Status: c.Status,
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
                                DocumentChecksum: string.IsNullOrWhiteSpace(c.DocumentChecksum) ? null : c.DocumentChecksum))
                    ).ToArray();

                return new EmployeeProfileSnapshot(employee.EmployeeId, displayName, balances, calendar, compliance);
            }).ToArray();

            return new DemoDataSnapshot(_maxAutoApprovalDays, snapshots);
        }
    }

    public IReadOnlyCollection<DemoPreset> GetPresets()
    {
        var presets = new List<DemoPreset>
        {
            new("default", "Standard SME", "Balanced compliance mix", "demo-data.json"),
            new("high-automation", "High Automation", "Mostly auto-approved scenarios", "preset-high-automation.json"),
            new("high-risk", "High Risk", "Multiple missing critical documents", "preset-high-risk.json")
        };

        return presets
            .Where(p => File.Exists(Path.Combine(GetPresetDirectory(), p.FileName)))
            .ToArray();
    }

    public void Refresh(string? presetId = null)
    {
        lock (_lock)
        {
            _currentPresetId = presetId ?? _currentPresetId;
            var model = LoadPreset(_currentPresetId);
            if (model is null)
            {
                _logger.LogWarning("Unable to load preset '{PresetId}'.", _currentPresetId);
                return;
            }

            using var transaction = _dbContext.Database.BeginTransaction();

            _logger.LogInformation("Clearing existing demo data from database.");

            var employees = _dbContext.Employees
                .Where(e => e.TenantId == DefaultTenantId)
                .ToArray();

            if (employees.Length > 0)
            {
                _dbContext.Employees.RemoveRange(employees);
            }

            _dbContext.LeaveRequests.RemoveRange(_dbContext.LeaveRequests.Where(r => r.TenantId == DefaultTenantId));

            var existingRoleSet = _dbContext.JobRoles
                .Include(r => r.Requirements)
                .Where(r => r.TenantId == DefaultTenantId)
                .ToArray();
            if (existingRoleSet.Length > 0)
            {
                _dbContext.JobRoleComplianceRequirements.RemoveRange(existingRoleSet.SelectMany(r => r.Requirements));
                _dbContext.JobRoles.RemoveRange(existingRoleSet);
            }

            _dbContext.SaveChanges();

            _logger.LogInformation("Seeding {Count} employees from preset '{PresetId}'.", model.Employees.Count, _currentPresetId);

            var roleDefinitions = GetJobRoleDefinitions();
            var jobRoleCache = new Dictionary<string, JobRoleEntity>(StringComparer.OrdinalIgnoreCase);

            var managerId = model.Employees.FirstOrDefault()?.EmployeeId ?? string.Empty;
            for (var index = 0; index < model.Employees.Count; index++)
            {
                var employeeModel = model.Employees[index];
                var (firstName, lastName) = SplitName(employeeModel.EmployeeName);
                var email = GenerateEmail(firstName, lastName, employeeModel.EmployeeId);
                var hireDate = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddYears(-3).AddDays(index * 37 % 720));
                var birthDate = new DateOnly(1985, 1, 1).AddDays((index * 173) % 7000);
                var employmentType = (EmploymentType)((index) % Enum.GetValues<EmploymentType>().Length);

                var jobRole = EnsureJobRole(employeeModel.PrimaryRole, employeeModel.Department, jobRoleCache, roleDefinitions);

                var employee = new EmployeeEntity
                {
                    TenantId = DefaultTenantId,
                    EmployeeId = employeeModel.EmployeeId,
                    FirstName = firstName,
                    LastName = lastName,
                    EmployeeName = $"{firstName} {lastName}".Trim(),
                    Email = email,
                    PhoneNumber = $"+27-555-{3000 + index:D4}",
                    JobTitle = jobRole.Name,
                    PrimaryRole = jobRole.Name,
                    Department = string.IsNullOrWhiteSpace(employeeModel.Department) ? jobRole.Department : employeeModel.Department!,
                    ManagerEmployeeId = index == 0 ? string.Empty : managerId,
                    EmploymentType = employmentType,
                    EmploymentStatus = EmploymentStatus.Active,
                    Location = $"Office {index % 3 + 1}",
                    HireDate = hireDate,
                    ProbationEndDate = hireDate.AddMonths(3),
                    TerminationDate = null,
                    DateOfBirth = birthDate,
                    EmergencyContactName = $"{firstName} {lastName} Emergency",
                    EmergencyContactPhone = $"+27-555-{6000 + index:D4}",
                    EmergencyContactRelationship = "Spouse",
                    AzureAdObjectId = Guid.NewGuid().ToString(),
                    JobRole = jobRole,
                    LeaveBalances = employeeModel.Balances.Select(balance => new LeaveBalanceEntity
                    {
                        LeaveType = Enum.Parse<LeaveType>(balance.LeaveType, ignoreCase: true),
                        TotalAllocated = balance.TotalAllocated,
                        Used = balance.Used,
                        Pending = balance.Pending,
                        Remaining = balance.Remaining
                    }).ToList(),
                    CalendarEntries = employeeModel.TeamCalendar.Select(calendar => new TeamCalendarEntryEntity
                    {
                        LeaveType = Enum.Parse<LeaveType>(calendar.LeaveType, ignoreCase: true),
                        StartDate = DateOnly.FromDateTime(calendar.StartDate),
                        EndDate = DateOnly.FromDateTime(calendar.EndDate),
                        DisplayName = calendar.EmployeeName
                    }).ToList(),
                                        Compliance = employeeModel.Compliance.Select(compliance => new ComplianceSnapshotEntity
                    {
                        Document = compliance.Document,
                        Category = string.IsNullOrWhiteSpace(compliance.Category) ? "General" : compliance.Category!,
                        Importance = compliance.Importance,
                        Status = Enum.Parse<ComplianceStatus>(compliance.Status, ignoreCase: true),
                        IssuedDate = compliance.IssuedDate is null ? null : DateOnly.FromDateTime(compliance.IssuedDate.Value),
                        ExpiryDate = compliance.ExpiryDate is null ? null : DateOnly.FromDateTime(compliance.ExpiryDate.Value),
                        IssuedBy = compliance.IssuedBy ?? string.Empty,
                        ReferenceNumber = compliance.Reference ?? string.Empty,
                        Notes = compliance.Notes ?? string.Empty
                    }).ToList()
                };

                _dbContext.Employees.Add(employee);
            }

            _dbContext.SaveChanges();
            transaction.Commit();

            _maxAutoApprovalDays = model.MaxAutoApprovalDays;
        }
    }

    private DemoDataModel? LoadPreset(string presetId)
    {
        var preset = GetPresets().FirstOrDefault(p => p.Id.Equals(presetId, StringComparison.OrdinalIgnoreCase))
                     ?? GetPresets().First(p => p.Id == DefaultPresetId);

        var filePath = Path.Combine(GetPresetDirectory(), preset.FileName);
        if (!File.Exists(filePath))
        {
            return null;
        }

        using var stream = File.OpenRead(filePath);
        return JsonSerializer.Deserialize<DemoDataModel>(stream, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        });
    }

    private static (string firstName, string lastName) SplitName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return ("Alex", "Johnson");
        }

        var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 1)
        {
            return (parts[0], string.Empty);
        }

        return (parts[0], string.Join(' ', parts.Skip(1)));
    }

    private static string GenerateEmail(string firstName, string lastName, string employeeId)
    {
        var prefix = string.IsNullOrWhiteSpace(firstName)
            ? employeeId.ToLowerInvariant()
            : $"{firstName}.{(string.IsNullOrWhiteSpace(lastName) ? employeeId : lastName)}".ToLowerInvariant();

        return $"{prefix.Replace(' ', '.')}@demo.staffsense.local";
    }

    private string GetPresetDirectory()
        => Path.Combine(_environment.ContentRootPath, "Data");

    private JobRoleEntity EnsureJobRole(
        string? roleName,
        string? department,
        Dictionary<string, JobRoleEntity> cache,
        IReadOnlyDictionary<string, JobRoleDefinition> definitions)
    {
        var normalizedName = string.IsNullOrWhiteSpace(roleName) ? "Employee" : roleName.Trim();
        if (cache.TryGetValue(normalizedName, out var existing))
        {
            return existing;
        }

        var roleDefinition = definitions.TryGetValue(normalizedName, out var definition)
            ? definition
            : definitions["Employee"];

        var slug = Slugify(normalizedName);
        var role = new JobRoleEntity
        {
            TenantId = DefaultTenantId,
            RoleId = slug,
            Name = normalizedName,
            Department = string.IsNullOrWhiteSpace(department)
                ? roleDefinition.Department
                : department!,
            Description = roleDefinition.Description,
            RiskTier = roleDefinition.RiskTier,
            Requirements = roleDefinition.Requirements.Select(requirement => new JobRoleComplianceRequirementEntity
            {
                Document = requirement.Document,
                Category = requirement.Category ?? "General",
                Importance = requirement.Importance,
                Notes = requirement.Notes ?? string.Empty,
                ReminderLeadDays = requirement.ReminderLeadDays
            }).ToList()
        };

        _dbContext.JobRoles.Add(role);
        cache[normalizedName] = role;
        return role;
    }

    private static string Slugify(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "role";
        }

        var cleaned = new string(value.ToLowerInvariant().Select(ch => char.IsLetterOrDigit(ch) ? ch : '-').ToArray());
        while (cleaned.Contains("--"))
        {
            cleaned = cleaned.Replace("--", "-");
        }

        return cleaned.Trim('-');
    }

    private static IReadOnlyDictionary<string, JobRoleDefinition> GetJobRoleDefinitions()
    {
        var definitions = new List<JobRoleDefinition>
        {
            new(
                Name: "Employee",
                Department: "Operations",
                RiskTier: "Standard",
                Description: "General employee role",
                Requirements: new List<JobRoleRequirementDefinition>
                {
                    new("ID Document", "Identity", 1, "Verified ID document (passport or national ID)"),
                    new("Work Permit", "Immigration", 1, "Valid work permit or right-to-work evidence", 45),
                    new("Employment Contract", "Contracts", 2, "Signed employment agreement", 60)
                }),
            new(
                Name: "Compliance Specialist",
                Department: "Risk & Compliance",
                RiskTier: "High",
                Description: "Staff responsible for compliance oversight",
                Requirements: new List<JobRoleRequirementDefinition>
                {
                    new("ID Document", "Identity", 1, "Verified ID document"),
                    new("Work Permit", "Immigration", 1, "Valid work permit or right-to-work", 45),
                    new("Employment Contract", "Contracts", 2, "Signed employment agreement", 60),
                    new("Compliance Accreditation", "Training", 1, "Latest compliance or regulatory accreditation", 90),
                    new("Data Protection Training", "Training", 2, "Annual data protection awareness training", 30)
                }),
            new(
                Name: "Operations Manager",
                Department: "Operations",
                RiskTier: "High",
                Description: "Oversees frontline operations and teams",
                Requirements: new List<JobRoleRequirementDefinition>
                {
                    new("ID Document", "Identity", 1, "Verified ID document"),
                    new("Work Permit", "Immigration", 1, "Valid work permit or right-to-work", 45),
                    new("Employment Contract", "Contracts", 2, "Signed employment agreement", 60),
                    new("First Aid Certificate", "Safety", 2, "Senior first aid certification", 60),
                    new("Leadership Training", "Training", 3, "Management or leadership credential", 180)
                }),
            new(
                Name: "Driver",
                Department: "Logistics",
                RiskTier: "High",
                Description: "Responsible for fleet operations and deliveries",
                Requirements: new List<JobRoleRequirementDefinition>
                {
                    new("ID Document", "Identity", 1, "Verified ID document"),
                    new("Driver's Licence", "Licensing", 1, "Valid driver's licence for vehicle class", 30),
                    new("Vehicle Insurance", "Insurance", 2, "Proof of fleet insurance coverage", 30),
                    new("Employment Contract", "Contracts", 2, "Signed employment agreement", 60),
                    new("Defensive Driving Training", "Training", 2, "Annual defensive driving course", 60)
                }),
            new(
                Name: "Warehouse Supervisor",
                Department: "Logistics",
                RiskTier: "Elevated",
                Description: "Leads warehouse teams and oversees safety",
                Requirements: new List<JobRoleRequirementDefinition>
                {
                    new("ID Document", "Identity", 1, "Verified ID document"),
                    new("Forklift Licence", "Licensing", 1, "Valid forklift or heavy equipment licence", 30),
                    new("Employment Contract", "Contracts", 2, "Signed employment agreement", 60),
                    new("Safety Induction", "Safety", 1, "Warehouse safety and hazard training", 45),
                    new("First Aid Certificate", "Safety", 2, "Basic first aid certification", 60)
                })
        };

        return definitions.ToDictionary(def => def.Name, StringComparer.OrdinalIgnoreCase);
    }
    private sealed record JobRoleDefinition(
        string Name,
        string Department,
        string RiskTier,
        string Description,
        IReadOnlyCollection<JobRoleRequirementDefinition> Requirements);

    private sealed record JobRoleRequirementDefinition(
        string Document,
        string? Category,
        int Importance,
        string? Notes,
        int ReminderLeadDays = 30);
    private sealed class DemoDataModel
    {
        [JsonPropertyName("maxAutoApprovalDays")]
        public decimal MaxAutoApprovalDays { get; set; } = 5;

        [JsonPropertyName("employees")]
        public List<EmployeeModel> Employees { get; set; } = new();
    }

    private sealed class EmployeeModel
    {
        [JsonPropertyName("employeeId")]
        public string EmployeeId { get; set; } = string.Empty;

        [JsonPropertyName("employeeName")]
        public string EmployeeName { get; set; } = string.Empty;

        [JsonPropertyName("primaryRole")]
        public string? PrimaryRole { get; set; }
            = string.Empty;

        [JsonPropertyName("department")]
        public string? Department { get; set; }
            = string.Empty;

        [JsonPropertyName("balances")]
        public List<LeaveBalanceModel> Balances { get; set; } = new();

        [JsonPropertyName("teamCalendar")]
        public List<CalendarModel> TeamCalendar { get; set; } = new();

        [JsonPropertyName("compliance")]
        public List<ComplianceModel> Compliance { get; set; } = new();
    }

    private sealed class LeaveBalanceModel
    {
        [JsonPropertyName("leaveType")]
        public string LeaveType { get; set; } = string.Empty;

        [JsonPropertyName("totalAllocated")]
        public decimal TotalAllocated { get; set; }
            = 0m;

        [JsonPropertyName("used")]
        public decimal Used { get; set; }
            = 0m;

        [JsonPropertyName("pending")]
        public decimal Pending { get; set; }
            = 0m;

        [JsonPropertyName("remaining")]
        public decimal Remaining { get; set; }
            = 0m;
    }

    private sealed class CalendarModel
    {
        [JsonPropertyName("startDate")]
        public DateTime StartDate { get; set; }
            = DateTime.Today;

        [JsonPropertyName("endDate")]
        public DateTime EndDate { get; set; }
            = DateTime.Today;

        [JsonPropertyName("employeeName")]
        public string EmployeeName { get; set; } = string.Empty;

        [JsonPropertyName("leaveType")]
        public string LeaveType { get; set; } = string.Empty;
    }

    private sealed class ComplianceModel
    {
        [JsonPropertyName("document")]
        public string Document { get; set; } = string.Empty;

        [JsonPropertyName("category")]
        public string? Category { get; set; }
            = "General";

        [JsonPropertyName("importance")]
        public int Importance { get; set; }
            = 1;

        [JsonPropertyName("status")]
        public string Status { get; set; } = nameof(ComplianceStatus.Valid);

        [JsonPropertyName("issuedDate")]
        public DateTime? IssuedDate { get; set; }
            = null;

        [JsonPropertyName("expiryDate")]
        public DateTime? ExpiryDate { get; set; }
            = null;

        [JsonPropertyName("issuedBy")]
        public string? IssuedBy { get; set; }
            = string.Empty;

        [JsonPropertyName("reference")]
        public string? Reference { get; set; }
            = string.Empty;

        [JsonPropertyName("notes")]
        public string? Notes { get; set; }
            = string.Empty;
    }
}

public sealed record DemoDataSnapshot(
    decimal MaxAutoApprovalDays,
    IReadOnlyCollection<EmployeeProfileSnapshot> Employees
)
{
    public static DemoDataSnapshot Empty { get; } = new DemoDataSnapshot(0, Array.Empty<EmployeeProfileSnapshot>());
};

public sealed record EmployeeProfileSnapshot(
    string EmployeeId,
    string EmployeeName,
    IReadOnlyCollection<LeaveBalanceSummary> Balances,
    IReadOnlyCollection<LeaveCalendarEvent> TeamCalendar,
    IReadOnlyCollection<ComplianceSnapshot> Compliance
);















