namespace StaffSense.Web.Models;

public sealed record AuditEntry(
    DateTime TimestampUtc,
    string Source,
    string Action,
    string Details
);
