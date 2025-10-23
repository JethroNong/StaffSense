using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class MasterDocumentAutomationRule
{
    public int Id { get; set; }

    public string TenantId { get; set; } = null!;

    public string RuleKey { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string RuleType { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Trigger { get; set; } = null!;

    public string AppliesTo { get; set; } = null!;

    public string Severity { get; set; } = null!;

    public bool Enabled { get; set; }

    public bool RequiresApproval { get; set; }

    public string ConditionJson { get; set; } = null!;

    public string ActionJson { get; set; } = null!;

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }

    public string UpdatedBy { get; set; } = null!;

    public DateTime UpdatedAtUtc { get; set; }
}
