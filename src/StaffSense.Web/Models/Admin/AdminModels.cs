using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Models.Admin;

public sealed record AdminRoleSummary(
    int Id,
    string RoleKey,
    string RoleName,
    string Department,
    string RiskTier,
    string Description,
    int AssignedEmployees,
    IReadOnlyCollection<string> ComplianceRequirements
);

public sealed record AdminTeamSummary(
    string Department,
    int Headcount,
    int ActiveEmployees,
    int PendingCompliance,
    string PrimaryManager,
    decimal ComplianceRate
);

public sealed record AdminFieldOptionSummary(
    string Value,
    string Label,
    int SortOrder,
    bool IsActive
);

public sealed record AdminFieldDefinitionSummary(
    string FieldKey,
    string Label,
    string Module,
    string DataType,
    bool IsRequired,
    bool RequiresApproval,
    string Description,
    IReadOnlyCollection<AdminFieldOptionSummary> Options
);

public sealed record AdminApprovalQueueItem(
    int DocumentId,
    string DocNumber,
    string Title,
    string Stage,
    DateTime SubmittedAtUtc,
    IReadOnlyCollection<string> OutstandingRoles
);

public sealed record AdminOptionSetSummary(
    string FieldKey,
    string Label,
    IReadOnlyCollection<AdminFieldOptionSummary> Options
);

public sealed record RoleRequirementDetail(
    int RequirementId,
    string Document,
    string? Category,
    int Importance,
    string? Notes
);

public sealed record RoleDetail(
    int Id,
    string RoleKey,
    string Name,
    string Department,
    string RiskTier,
    string Description,
    IReadOnlyCollection<RoleRequirementDetail> Requirements
);

public sealed record RoleDeletionResult(bool Succeeded, string Message)
{
    public static RoleDeletionResult Success(string message) => new(true, message);
    public static RoleDeletionResult Failure(string message) => new(false, message);
}

public sealed class RoleRequirementInput
{
    [Required]
    [MaxLength(128)]
    public string Document { get; set; } = string.Empty;

    [MaxLength(64)]
    public string? Category { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Importance { get; set; } = 1;

    [MaxLength(256)]
    public string? Notes { get; set; } = string.Empty;
}

public sealed class RoleInputModel
{
    [Required]
    [MaxLength(64)]
    public string RoleId { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(128)]
    public string Department { get; set; } = string.Empty;

    [MaxLength(64)]
    public string RiskTier { get; set; } = string.Empty;

    [MaxLength(256)]
    public string Description { get; set; } = string.Empty;

    [MinLength(0)]
    public List<RoleRequirementInput> Requirements { get; set; } = new();
}

