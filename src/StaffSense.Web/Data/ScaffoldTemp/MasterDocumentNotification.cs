using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class MasterDocumentNotification
{
    public int Id { get; set; }

    public int MasterDocumentId { get; set; }

    public int? MasterDocumentVersionId { get; set; }

    public string NotificationType { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string Recipient { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? DispatchedAtUtc { get; set; }

    public string PayloadJson { get; set; } = null!;

    public virtual MasterDocument MasterDocument { get; set; } = null!;

    public virtual MasterDocumentVersion? MasterDocumentVersion { get; set; }
}
