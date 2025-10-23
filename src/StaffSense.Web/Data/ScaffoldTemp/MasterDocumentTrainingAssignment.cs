using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class MasterDocumentTrainingAssignment
{
    public int Id { get; set; }

    public int MasterDocumentId { get; set; }

    public int MasterDocumentVersionId { get; set; }

    public string CurriculumId { get; set; } = null!;

    public string AssignedDepartment { get; set; } = null!;

    public string AssignedRole { get; set; } = null!;

    public DateTime? DueDateUtc { get; set; }

    public DateTime? CompletedAtUtc { get; set; }

    public string? CompletedBy { get; set; }

    public string? Notes { get; set; }

    public virtual MasterDocument MasterDocument { get; set; } = null!;

    public virtual MasterDocumentVersion MasterDocumentVersion { get; set; } = null!;
}
