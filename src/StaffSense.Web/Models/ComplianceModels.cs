using System;

namespace StaffSense.Web.Models;

public enum ComplianceStatus
{
    Valid,
    ExpiringSoon,
    Missing
}

public sealed record ComplianceDocumentAttachment(
    string StoredFileName,
    string OriginalFileName,
    string ContentType,
    long FileSizeBytes,
    DateTime UploadedAtUtc,
    string StorageProvider,
    string? DocumentChecksum
);



public sealed record ComplianceSnapshot(
    string Document,
    string Category,
    int Importance,
    ComplianceStatus Status,
    DateOnly? IssuedDate,
    DateOnly? ExpiryDate,
    string IssuedBy,
    string ReferenceNumber,
    string Notes,
    ComplianceDocumentAttachment? Attachment
);

public sealed record JobRoleRequirementStatus(
    string Document,
    string Category,
    int Importance,
    ComplianceStatus Status,
    bool IsSatisfied,
    DateOnly? ExpiryDate,
    string Notes
);

public sealed record ComplianceEmployeeSummary(
    string EmployeeId,
    string EmployeeName,
    ComplianceStatus OverallStatus,
    IReadOnlyCollection<ComplianceSnapshot> Items,
    string? JobRoleName,
    IReadOnlyCollection<JobRoleRequirementStatus> RoleRequirements
);

public sealed record ComplianceDashboard(
    int TotalEmployees,
    int FullyCompliantCount,
    int ExpiringSoonCount,
    int CriticalMissingCount,
    IReadOnlyCollection<ComplianceEmployeeSummary> Employees
);



