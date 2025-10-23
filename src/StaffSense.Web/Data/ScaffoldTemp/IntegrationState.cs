using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class IntegrationState
{
    public int Id { get; set; }

    public bool OutageMode { get; set; }

    public DateTime? LastFailureUtc { get; set; }
}
