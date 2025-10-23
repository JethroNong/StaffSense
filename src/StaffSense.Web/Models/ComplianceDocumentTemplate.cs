using System.Collections.Generic;

namespace StaffSense.Web.Models;

public sealed record ComplianceDocumentTemplate(string Document, string Category, int Importance, string? Notes)
{
    public static IReadOnlyList<ComplianceDocumentTemplate> Defaults { get; } = new List<ComplianceDocumentTemplate>
    {
        new("Employment Contract", "Contracts", 1, "Signed contract or renewal"),
        new("Background Clearance", "Security", 1, "Latest background screening or police clearance"),
        new("Curriculum Vitae", "Recruitment", 3, "Current CV or resume for audits")
    };
}

