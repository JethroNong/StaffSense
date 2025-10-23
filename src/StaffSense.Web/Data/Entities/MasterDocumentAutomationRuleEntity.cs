using System.ComponentModel.DataAnnotations;

namespace StaffSense.Web.Data.Entities;

public class MasterDocumentAutomationRuleEntity
{
    public int Id { get; set; }

    [Required]
    [MaxLength(64)]
    public string TenantId { get; set; } = string.Empty;

    [Required]
    [MaxLength(64)]
    public string RuleKey { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    public string RuleType { get; set; } = string.Empty;

    [MaxLength(512)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(64)]
    public string Trigger { get; set; } = string.Empty;

    [MaxLength(64)]
    public string AppliesTo { get; set; } = string.Empty;

    [MaxLength(32)]
    public string Severity { get; set; } = "Medium";

    public bool Enabled { get; set; } = true;

    public bool RequiresApproval { get; set; }

    [MaxLength(2048)]
    public string ConditionJson { get; set; } = "{}";

    [MaxLength(2048)]
    public string ActionJson { get; set; } = "{}";

    [MaxLength(128)]
    public string CreatedBy { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(128)]
    public string UpdatedBy { get; set; } = string.Empty;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
