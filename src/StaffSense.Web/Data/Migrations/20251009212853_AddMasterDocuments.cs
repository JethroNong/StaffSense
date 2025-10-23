using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StaffSense.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMasterDocuments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MasterDocumentAuditEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MasterDocumentId = table.Column<int>(type: "int", nullable: false),
                    MasterDocumentVersionId = table.Column<int>(type: "int", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Actor = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    TimestampUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    Channel = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    CorrelationId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterDocumentAuditEntries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MasterDocumentQualityChecklist",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MasterDocumentVersionId = table.Column<int>(type: "int", nullable: false),
                    ChecklistName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Item = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsMandatory = table.Column<bool>(type: "bit", nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    CompletedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    CompletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterDocumentQualityChecklist", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MasterDocumentReferences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MasterDocumentId = table.Column<int>(type: "int", nullable: false),
                    SourceName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ReferenceType = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    ReferenceUri = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    ValidFrom = table.Column<DateOnly>(type: "date", nullable: true),
                    ValidThrough = table.Column<DateOnly>(type: "date", nullable: true),
                    VerificationStatus = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    LastVerifiedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    LastVerifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterDocumentReferences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MasterDocuments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenantId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    DocumentKey = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Owner = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Sensitivity = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    NextReviewDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CurrentVersionId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterDocuments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MasterDocumentVersions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MasterDocumentId = table.Column<int>(type: "int", nullable: false),
                    SemanticVersion = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Stage = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    UploadedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    UploadedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    StoredFileName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                    OriginalFileName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    FileSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    FileChecksum = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ChangeSummary = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    ApprovedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedBy = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterDocumentVersions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MasterDocumentVersions_MasterDocuments_MasterDocumentId",
                        column: x => x.MasterDocumentId,
                        principalTable: "MasterDocuments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentAuditEntries_MasterDocumentId_TimestampUtc",
                table: "MasterDocumentAuditEntries",
                columns: new[] { "MasterDocumentId", "TimestampUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentAuditEntries_MasterDocumentVersionId",
                table: "MasterDocumentAuditEntries",
                column: "MasterDocumentVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentQualityChecklist_MasterDocumentVersionId_Item",
                table: "MasterDocumentQualityChecklist",
                columns: new[] { "MasterDocumentVersionId", "Item" });

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentReferences_MasterDocumentId_SourceName",
                table: "MasterDocumentReferences",
                columns: new[] { "MasterDocumentId", "SourceName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocuments_CurrentVersionId",
                table: "MasterDocuments",
                column: "CurrentVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocuments_TenantId_DocumentKey",
                table: "MasterDocuments",
                columns: new[] { "TenantId", "DocumentKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MasterDocumentVersions_MasterDocumentId_SemanticVersion",
                table: "MasterDocumentVersions",
                columns: new[] { "MasterDocumentId", "SemanticVersion" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MasterDocumentAuditEntries_MasterDocumentVersions_MasterDocumentVersionId",
                table: "MasterDocumentAuditEntries",
                column: "MasterDocumentVersionId",
                principalTable: "MasterDocumentVersions",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_MasterDocumentAuditEntries_MasterDocuments_MasterDocumentId",
                table: "MasterDocumentAuditEntries",
                column: "MasterDocumentId",
                principalTable: "MasterDocuments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MasterDocumentQualityChecklist_MasterDocumentVersions_MasterDocumentVersionId",
                table: "MasterDocumentQualityChecklist",
                column: "MasterDocumentVersionId",
                principalTable: "MasterDocumentVersions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MasterDocumentReferences_MasterDocuments_MasterDocumentId",
                table: "MasterDocumentReferences",
                column: "MasterDocumentId",
                principalTable: "MasterDocuments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MasterDocuments_MasterDocumentVersions_CurrentVersionId",
                table: "MasterDocuments",
                column: "CurrentVersionId",
                principalTable: "MasterDocumentVersions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MasterDocuments_MasterDocumentVersions_CurrentVersionId",
                table: "MasterDocuments");

            migrationBuilder.DropTable(
                name: "MasterDocumentAuditEntries");

            migrationBuilder.DropTable(
                name: "MasterDocumentQualityChecklist");

            migrationBuilder.DropTable(
                name: "MasterDocumentReferences");

            migrationBuilder.DropTable(
                name: "MasterDocumentVersions");

            migrationBuilder.DropTable(
                name: "MasterDocuments");
        }
    }
}


