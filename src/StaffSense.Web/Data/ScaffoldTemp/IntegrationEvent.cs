using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class IntegrationEvent
{
    public int Id { get; set; }

    public string Channel { get; set; } = null!;

    public string Message { get; set; } = null!;

    public string ActorRole { get; set; } = null!;

    public bool Success { get; set; }

    public DateTime TimestampUtc { get; set; }
}
