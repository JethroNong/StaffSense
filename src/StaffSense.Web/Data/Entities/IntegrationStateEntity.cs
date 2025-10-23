namespace StaffSense.Web.Data.Entities;

public class IntegrationStateEntity
{
    public const int DefaultId = 1;

    public int Id { get; set; } = DefaultId;

    public bool OutageMode { get; set; }

    public DateTime? LastFailureUtc { get; set; }
}
