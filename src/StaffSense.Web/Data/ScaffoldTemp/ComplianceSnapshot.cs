using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class ComplianceSnapshot
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public string Document { get; set; } = null!;

    public int Importance { get; set; }

    public int Status { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public DateTime CapturedAtUtc { get; set; }

    public DateTime? LastRemindedAtUtc { get; set; }

    public string Category { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public long FileSizeBytes { get; set; }

    public string IssuedBy { get; set; } = null!;

    public DateOnly? IssuedDate { get; set; }

    public string Notes { get; set; } = null!;

    public string OriginalFileName { get; set; } = null!;

    public string ReferenceNumber { get; set; } = null!;

    public string StoredFileName { get; set; } = null!;

    public DateTime UploadedAtUtc { get; set; }

    public string DocumentChecksum { get; set; } = null!;

    public string StorageProvider { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;
}
