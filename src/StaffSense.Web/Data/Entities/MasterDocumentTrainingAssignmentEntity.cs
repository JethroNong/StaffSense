using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class MasterDocumentTrainingAssignmentEntity
{
    public int Id { get; set; }

    [Required]
    public int MasterDocumentId { get; set; }

    public MasterDocumentEntity MasterDocument { get; set; } = null!;

    [Required]
    public int MasterDocumentVersionId { get; set; }

    public MasterDocumentVersionEntity MasterDocumentVersion { get; set; } = null!;

    [MaxLength(128)]
    public string CurriculumId { get; set; } = string.Empty;

    [MaxLength(128)]
    public string AssignedDepartment { get; set; } = string.Empty;

    [MaxLength(128)]
    public string AssignedRole { get; set; } = string.Empty;

    public DateTime? DueDateUtc { get; set; } = null;

    public DateTime? CompletedAtUtc { get; set; } = null;

    [MaxLength(128)]
    public string? CompletedBy { get; set; } = null;

    [MaxLength(512)]
    public string? Notes { get; set; } = null;
}
