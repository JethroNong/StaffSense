using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StaffSense.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMasterDocumentToolbox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MasterDocumentVersions_MasterDocumentId_SemanticVersion",
                table: "MasterDocumentVersions");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "MasterDocumentVersions");

            migrationBuilder.RenameColumn(
                name: "SemanticVersion",
                table: "MasterDocumentVersions",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "Sensitivity",
                table: "MasterDocuments",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "Category",
                table: "MasterDocuments",
                newName: "UpdatedBy");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UploadedAtUtc",
                table: "MasterDocumentVersions",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<string>(
                name: "ApprovedBySummary",
                table: "MasterDocumentVersions",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ControlledCopyGenerated",
                table: "MasterDocumentVersions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ControlledCopyGeneratedAtUtc",
                table: "MasterDocumentVersions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "MasterDocumentVersions",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<string>(
                name: "DiffSummaryJson",
                table: "MasterDocumentVersions",
                type: "nvarchar(1024)",
                maxLength: 1024,
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<DateOnly>(
                name: "EffectiveDate",
                table: "MasterDocumentVersions",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "NextReviewDate",
                table: "MasterDocumentVersions",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OcrTextLocation",
                table: "MasterDocumentVersions",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReasonForChange",
                table: "MasterDocumentVersions",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewCompletedAtUtc",
                table: "MasterDocumentVersions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewerSummary",
                table: "MasterDocumentVersions",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SourceLocation",
                table: "MasterDocumentVersions",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SupersedesVersionId",
                table: "MasterDocumentVersions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrainingCurriculumJson",
                table: "MasterDocumentVersions",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<bool>(
                name: "TrainingRequired",
                table: "MasterDocumentVersions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "VersionLabel",
                table: "MasterDocumentVersions",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "MasterDocuments",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64);

            migrationBuilder.AddColumn<string>(
                name: "ArchiveReason",
                table: "MasterDocuments",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ArchivedAtUtc",
                table: "MasterDocuments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ArchivedBy",
                table: "MasterDocuments",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "MasterDocuments",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "MasterDocuments",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DocNumber",
                table: "MasterDocuments",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "MasterDocuments",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetadataJson",
                table: "MasterDocuments",
                type: "nvarchar(2048)",
                maxLength: 2048,
                nullable: false,
                defaultValue: "{}");

            migrationBuilder.AddColumn<string>(
                name: "OwnerContact",
                table: "MasterDocuments",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ReviewCycleMonths",
                table: "MasterDocuments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "TagsJson",
                table: "MasterDocuments",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<bool>(
                name: "TrainingRequired",
                table: "MasterDocuments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "MasterDocumentReferences",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BacklinkCount",
                table: "MasterDocumentReferences",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "LinkMetadataJson",
                table: "MasterDocumentReferences",
                type: "nvarchar(1024)",
                maxLength: 1024,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "MasterDocumentQualityChecklist",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RequiredRole",
                table: "MasterDocumentQualityChecklist",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Sequence",
                table: "MasterDocumentQualityChecklist",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Severity",
                table: "MasterDocumentQualityChecklist",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EntryHash",
                table: "MasterDocumentAuditEntries",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetadataJson",
                table: "MasterDocumentAuditEntries",
                type: "nvarchar(2048)",
                maxLength: 2048,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PreviousHash",
                table: "MasterDocumentAuditEntries",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MasterDocumentApprovalRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MasterDocumentVersionId = table.Column<int>(type: "int", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    SignedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SignatureEnvelopeId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ChecklistSnapshotJson = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterDocumentApprovalRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MasterDocumentApprovalRecords_MasterDocumentVersions_MasterDocumentVersionId",
                        column: x => x.MasterDocumentVersionId,
                        principalTable: "MasterDocumentVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MasterDocumentBulkUpdateJobs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RequestedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    RequestedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    ManifestPath = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    DryRunReportJson = table.Column<string>(type: "nvarchar(max)", maxLength: 4096, nullable: false),
                    ResultSummaryJson = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    CompletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterDocumentBulkUpdateJobs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MasterDocumentConformanceReports",
                columns: table => new
                {
                    MasterDocumentVersionId = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Classification = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    RegulatoryStandard = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    StructuralFindingsJson = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    FormattingFindingsJson = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    RegulatoryFindingsJson = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    SuggestedFixesJson = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    AnalyzedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterDocumentConformanceReports", x => x.MasterDocumentVersionId);
                    table.ForeignKey(
                        name: "FK_MasterDocumentConformanceReports_MasterDocumentVersions_MasterDocumentVersionId",
                        column: x => x.MasterDocumentVersionId,
                        principalTable: "MasterDocumentVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MasterDocumentDistributionLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MasterDocumentId = table.Column<int>(type: "int", nullable: false),
                    MasterDocumentVersionId = table.Column<int>(type: "int", nullable: false),
                    RecipientType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    RecipientReference = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Channel = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    WatermarkToken = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    DistributedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterDocumentDistributionLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MasterDocumentDistributionLogs_MasterDocumentVersions_MasterDocumentVersionId",
                        column: x => x.MasterDocumentVersionId,
                        principalTable: "MasterDocumentVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MasterDocumentDistributionLogs_MasterDocuments_MasterDocumentId",
                        column: x => x.MasterDocumentId,
                        principalTable: "MasterDocuments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MasterDocumentFiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MasterDocumentVersionId = table.Column<int>(type: "int", nullable: false),
                    StorageProvider = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    StorageKey = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    MimeType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    FileSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    PageCount = table.Column<int>(type: "int", nullable: true),
                    IsOcrAble = table.Column<bool>(type: "bit", nullable: false),
                    VirusScanStatus = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Checksum = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterDocumentFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MasterDocumentFiles_MasterDocumentVersions_MasterDocumentVersionId",
                        column: x => x.MasterDocumentVersionId,
                        principalTable: "MasterDocumentVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MasterDocumentNotifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MasterDocumentId = table.Column<int>(type: "int", nullable: false),
                    MasterDocumentVersionId = table.Column<int>(type: "int", nullable: true),
                    NotificationType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Recipient = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DispatchedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PayloadJson = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterDocumentNotifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MasterDocumentNotifications_MasterDocumentVersions_MasterDocumentVersionId",
                        column: x => x.MasterDocumentVersionId,
                        principalTable: "MasterDocumentVersions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MasterDocumentNotifications_MasterDocuments_MasterDocumentId",
                        column: x => x.MasterDocumentId,
                        principalTable: "MasterDocuments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MasterDocumentRelevanceLinks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MasterDocumentId = table.Column<int>(type: "int", nullable: false),
                    MasterDocumentVersionId = table.Column<int>(type: "int", nullable: true),
                    LinkType = table.Column<string>(type: "nvarchar(48)", maxLength: 48, nullable: false),
                    TargetId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    TargetDisplay = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    BacklinkCount = table.Column<int>(type: "int", nullable: false),
                    AccessScope = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    MetadataJson = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterDocumentRelevanceLinks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MasterDocumentRelevanceLinks_MasterDocumentVersions_MasterDocumentVersionId",
                        column: x => x.MasterDocumentVersionId,
                        principalTable: "MasterDocumentVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_MasterDocumentRelevanceLinks_MasterDocuments_MasterDocumentId",
                        column: x => x.MasterDocumentId,
                        principalTable: "MasterDocuments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MasterDocumentTasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MasterDocumentVersionId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Severity = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    AssignedRole = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    DueDateUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ResolvedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ResolvedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    ResolutionNotes = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterDocumentTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MasterDocumentTasks_MasterDocumentVersions_MasterDocumentVersionId",
                        column: x => x.MasterDocumentVersionId,
                        principalTable: "MasterDocumentVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MasterDocumentTrainingAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MasterDocumentId = table.Column<int>(type: "int", nullable: false),
                    MasterDocumentVersionId = table.Column<int>(type: "int", nullable: false),
                    CurriculumId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    AssignedDepartment = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    AssignedRole = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    DueDateUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterDocumentTrainingAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MasterDocumentTrainingAssignments_MasterDocumentVersions_MasterDocumentVersionId",
                        column: x => x.MasterDocumentVersionId,
                        principalTable: "MasterDocumentVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MasterDocumentTrainingAssignments_MasterDocuments_MasterDocumentId",
                        column: x => x.MasterDocumentId,
                        principalTable: "MasterDocuments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentVersions_MasterDocumentId_VersionLabel",
                table: "MasterDocumentVersions",
                columns: new[] { "MasterDocumentId", "VersionLabel" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentVersions_SupersedesVersionId",
                table: "MasterDocumentVersions",
                column: "SupersedesVersionId");

            migrationBuilder.Sql("UPDATE MasterDocuments SET DocNumber = CASE WHEN DocNumber IS NULL OR DocNumber = '' THEN DocumentKey ELSE DocNumber END;");

        migrationBuilder.CreateIndex(
            name: "IX_MasterDocuments_TenantId_DocNumber",
                table: "MasterDocuments",
                columns: new[] { "TenantId", "DocNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentApprovalRecords_MasterDocumentVersionId_Role",
                table: "MasterDocumentApprovalRecords",
                columns: new[] { "MasterDocumentVersionId", "Role" });

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentBulkUpdateJobs_TenantId_RequestedAtUtc",
                table: "MasterDocumentBulkUpdateJobs",
                columns: new[] { "TenantId", "RequestedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentDistributionLogs_MasterDocumentId",
                table: "MasterDocumentDistributionLogs",
                column: "MasterDocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentDistributionLogs_MasterDocumentVersionId_RecipientReference_DistributedAtUtc",
                table: "MasterDocumentDistributionLogs",
                columns: new[] { "MasterDocumentVersionId", "RecipientReference", "DistributedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentFiles_MasterDocumentVersionId_StorageProvider",
                table: "MasterDocumentFiles",
                columns: new[] { "MasterDocumentVersionId", "StorageProvider" });

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentNotifications_MasterDocumentId",
                table: "MasterDocumentNotifications",
                column: "MasterDocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentNotifications_MasterDocumentVersionId",
                table: "MasterDocumentNotifications",
                column: "MasterDocumentVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentNotifications_NotificationType_Status_CreatedAtUtc",
                table: "MasterDocumentNotifications",
                columns: new[] { "NotificationType", "Status", "CreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentRelevanceLinks_MasterDocumentId_LinkType_TargetId",
                table: "MasterDocumentRelevanceLinks",
                columns: new[] { "MasterDocumentId", "LinkType", "TargetId" });

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentRelevanceLinks_MasterDocumentVersionId",
                table: "MasterDocumentRelevanceLinks",
                column: "MasterDocumentVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentTasks_MasterDocumentVersionId_Status",
                table: "MasterDocumentTasks",
                columns: new[] { "MasterDocumentVersionId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentTrainingAssignments_MasterDocumentId",
                table: "MasterDocumentTrainingAssignments",
                column: "MasterDocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentTrainingAssignments_MasterDocumentVersionId_CurriculumId_AssignedRole",
                table: "MasterDocumentTrainingAssignments",
                columns: new[] { "MasterDocumentVersionId", "CurriculumId", "AssignedRole" });

            migrationBuilder.AddForeignKey(
                name: "FK_MasterDocumentVersions_MasterDocumentVersions_SupersedesVersionId",
                table: "MasterDocumentVersions",
                column: "SupersedesVersionId",
                principalTable: "MasterDocumentVersions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MasterDocumentVersions_MasterDocumentVersions_SupersedesVersionId",
                table: "MasterDocumentVersions");

            migrationBuilder.DropTable(
                name: "MasterDocumentApprovalRecords");

            migrationBuilder.DropTable(
                name: "MasterDocumentBulkUpdateJobs");

            migrationBuilder.DropTable(
                name: "MasterDocumentConformanceReports");

            migrationBuilder.DropTable(
                name: "MasterDocumentDistributionLogs");

            migrationBuilder.DropTable(
                name: "MasterDocumentFiles");

            migrationBuilder.DropTable(
                name: "MasterDocumentNotifications");

            migrationBuilder.DropTable(
                name: "MasterDocumentRelevanceLinks");

            migrationBuilder.DropTable(
                name: "MasterDocumentTasks");

            migrationBuilder.DropTable(
                name: "MasterDocumentTrainingAssignments");

            migrationBuilder.DropIndex(
                name: "IX_MasterDocumentVersions_MasterDocumentId_VersionLabel",
                table: "MasterDocumentVersions");

            migrationBuilder.DropIndex(
                name: "IX_MasterDocumentVersions_SupersedesVersionId",
                table: "MasterDocumentVersions");

            migrationBuilder.DropIndex(
                name: "IX_MasterDocuments_TenantId_DocNumber",
                table: "MasterDocuments");

            migrationBuilder.DropColumn(
                name: "ApprovedBySummary",
                table: "MasterDocumentVersions");

            migrationBuilder.DropColumn(
                name: "ControlledCopyGenerated",
                table: "MasterDocumentVersions");

            migrationBuilder.DropColumn(
                name: "ControlledCopyGeneratedAtUtc",
                table: "MasterDocumentVersions");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "MasterDocumentVersions");

            migrationBuilder.DropColumn(
                name: "DiffSummaryJson",
                table: "MasterDocumentVersions");

            migrationBuilder.DropColumn(
                name: "EffectiveDate",
                table: "MasterDocumentVersions");

            migrationBuilder.DropColumn(
                name: "NextReviewDate",
                table: "MasterDocumentVersions");

            migrationBuilder.DropColumn(
                name: "OcrTextLocation",
                table: "MasterDocumentVersions");

            migrationBuilder.DropColumn(
                name: "ReasonForChange",
                table: "MasterDocumentVersions");

            migrationBuilder.DropColumn(
                name: "ReviewCompletedAtUtc",
                table: "MasterDocumentVersions");

            migrationBuilder.DropColumn(
                name: "ReviewerSummary",
                table: "MasterDocumentVersions");

            migrationBuilder.DropColumn(
                name: "SourceLocation",
                table: "MasterDocumentVersions");

            migrationBuilder.DropColumn(
                name: "SupersedesVersionId",
                table: "MasterDocumentVersions");

            migrationBuilder.DropColumn(
                name: "TrainingCurriculumJson",
                table: "MasterDocumentVersions");

            migrationBuilder.DropColumn(
                name: "TrainingRequired",
                table: "MasterDocumentVersions");

            migrationBuilder.DropColumn(
                name: "VersionLabel",
                table: "MasterDocumentVersions");

            migrationBuilder.DropColumn(
                name: "ArchiveReason",
                table: "MasterDocuments");

            migrationBuilder.DropColumn(
                name: "ArchivedAtUtc",
                table: "MasterDocuments");

            migrationBuilder.DropColumn(
                name: "ArchivedBy",
                table: "MasterDocuments");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "MasterDocuments");

            migrationBuilder.DropColumn(
                name: "Department",
                table: "MasterDocuments");

            migrationBuilder.DropColumn(
                name: "DocNumber",
                table: "MasterDocuments");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "MasterDocuments");

            migrationBuilder.DropColumn(
                name: "MetadataJson",
                table: "MasterDocuments");

            migrationBuilder.DropColumn(
                name: "OwnerContact",
                table: "MasterDocuments");

            migrationBuilder.DropColumn(
                name: "ReviewCycleMonths",
                table: "MasterDocuments");

            migrationBuilder.DropColumn(
                name: "TagsJson",
                table: "MasterDocuments");

            migrationBuilder.DropColumn(
                name: "TrainingRequired",
                table: "MasterDocuments");

            migrationBuilder.DropColumn(
                name: "BacklinkCount",
                table: "MasterDocumentReferences");

            migrationBuilder.DropColumn(
                name: "LinkMetadataJson",
                table: "MasterDocumentReferences");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "MasterDocumentQualityChecklist");

            migrationBuilder.DropColumn(
                name: "RequiredRole",
                table: "MasterDocumentQualityChecklist");

            migrationBuilder.DropColumn(
                name: "Sequence",
                table: "MasterDocumentQualityChecklist");

            migrationBuilder.DropColumn(
                name: "Severity",
                table: "MasterDocumentQualityChecklist");

            migrationBuilder.DropColumn(
                name: "EntryHash",
                table: "MasterDocumentAuditEntries");

            migrationBuilder.DropColumn(
                name: "MetadataJson",
                table: "MasterDocumentAuditEntries");

            migrationBuilder.DropColumn(
                name: "PreviousHash",
                table: "MasterDocumentAuditEntries");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "MasterDocumentVersions",
                newName: "SemanticVersion");

            migrationBuilder.RenameColumn(
                name: "UpdatedBy",
                table: "MasterDocuments",
                newName: "Category");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "MasterDocuments",
                newName: "Sensitivity");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UploadedAtUtc",
                table: "MasterDocumentVersions",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "ApprovedBy",
                table: "MasterDocumentVersions",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "MasterDocuments",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(32)",
                oldMaxLength: 32);

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "MasterDocumentReferences",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(512)",
                oldMaxLength: 512,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentVersions_MasterDocumentId_SemanticVersion",
                table: "MasterDocumentVersions",
                columns: new[] { "MasterDocumentId", "SemanticVersion" },
                unique: true);
        }
    }
}



