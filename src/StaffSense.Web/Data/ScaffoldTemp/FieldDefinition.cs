using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class FieldDefinition
{
    public int Id { get; set; }

    public string TenantId { get; set; } = null!;

    public string Module { get; set; } = null!;

    public string FieldKey { get; set; } = null!;

    public string Label { get; set; } = null!;

    public string DataType { get; set; } = null!;

    public bool IsRequired { get; set; }

    public bool RequiresApproval { get; set; }

    public string Description { get; set; } = null!;

    public string ValidationRulesJson { get; set; } = null!;

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public virtual ICollection<FieldOption> FieldOptions { get; set; } = new List<FieldOption>();
}
