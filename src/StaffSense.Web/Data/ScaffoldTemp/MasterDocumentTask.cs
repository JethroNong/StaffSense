using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class MasterDocumentTask
{
    public int Id { get; set; }

    public int MasterDocumentVersionId { get; set; }

    public string Description { get; set; } = null!;

    public string Category { get; set; } = null!;

    public string Severity { get; set; } = null!;

    public string AssignedRole { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime? DueDateUtc { get; set; }

    public DateTime? ResolvedAtUtc { get; set; }

    public string? ResolvedBy { get; set; }

    public string? ResolutionNotes { get; set; }

    public virtual MasterDocumentVersion MasterDocumentVersion { get; set; } = null!;
}
