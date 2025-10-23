using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class FieldOptionEntity
{
    public int Id { get; set; }

    [Required]
    public int FieldDefinitionId { get; set; }

    public FieldDefinitionEntity FieldDefinition { get; set; } = null!;

    [MaxLength(128)]
    public string Value { get; set; } = string.Empty;

    [MaxLength(128)]
    public string Label { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;
}
