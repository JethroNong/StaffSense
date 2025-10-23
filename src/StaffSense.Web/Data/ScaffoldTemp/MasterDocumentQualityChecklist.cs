using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class MasterDocumentQualityChecklist
{
    public int Id { get; set; }

    public int MasterDocumentVersionId { get; set; }

    public string ChecklistName { get; set; } = null!;

    public string Item { get; set; } = null!;

    public bool IsMandatory { get; set; }

    public bool IsCompleted { get; set; }

    public string? CompletedBy { get; set; }

    public DateTime? CompletedAtUtc { get; set; }

    public string? Notes { get; set; }

    public string Category { get; set; } = null!;

    public string? RequiredRole { get; set; }

    public int Sequence { get; set; }

    public string Severity { get; set; } = null!;

    public virtual MasterDocumentVersion MasterDocumentVersion { get; set; } = null!;
}
