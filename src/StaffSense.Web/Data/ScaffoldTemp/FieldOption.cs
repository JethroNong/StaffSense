using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class FieldOption
{
    public int Id { get; set; }

    public int FieldDefinitionId { get; set; }

    public string Value { get; set; } = null!;

    public string Label { get; set; } = null!;

    public int SortOrder { get; set; }

    public bool IsActive { get; set; }

    public virtual FieldDefinition FieldDefinition { get; set; } = null!;
}
