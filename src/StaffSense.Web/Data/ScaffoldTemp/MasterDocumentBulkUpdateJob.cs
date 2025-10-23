using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class MasterDocumentBulkUpdateJob
{
    public Guid Id { get; set; }

    public string TenantId { get; set; } = null!;

    public string RequestedBy { get; set; } = null!;

    public DateTime RequestedAtUtc { get; set; }

    public string Status { get; set; } = null!;

    public string ManifestPath { get; set; } = null!;

    public string DryRunReportJson { get; set; } = null!;

    public string ResultSummaryJson { get; set; } = null!;

    public DateTime? CompletedAtUtc { get; set; }
}
