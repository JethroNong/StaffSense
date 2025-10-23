using System;
using System.Collections.Generic;

namespace StaffSense.Web.Data.ScaffoldTemp;

public partial class MasterDocumentApprovalRecord
{
    public int Id { get; set; }

    public int MasterDocumentVersionId { get; set; }

    public string Role { get; set; } = null!;

    public string UserName { get; set; } = null!;

    public string? UserId { get; set; }

    public DateTime SignedAtUtc { get; set; }

    public string SignatureEnvelopeId { get; set; } = null!;

    public string ChecklistSnapshotJson { get; set; } = null!;

    public string? Notes { get; set; }

    public virtual MasterDocumentVersion MasterDocumentVersion { get; set; } = null!;
}
