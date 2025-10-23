using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StaffSense.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class ExtendComplianceDocuments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "ComplianceSnapshots",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "ComplianceSnapshots",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "FileSizeBytes",
                table: "ComplianceSnapshots",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "IssuedBy",
                table: "ComplianceSnapshots",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateOnly>(
                name: "IssuedDate",
                table: "ComplianceSnapshots",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "ComplianceSnapshots",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "OriginalFileName",
                table: "ComplianceSnapshots",
                type: "nvarchar(260)",
                maxLength: 260,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReferenceNumber",
                table: "ComplianceSnapshots",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StoredFileName",
                table: "ComplianceSnapshots",
                type: "nvarchar(260)",
                maxLength: 260,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "UploadedAtUtc",
                table: "ComplianceSnapshots",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "ComplianceSnapshots");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "ComplianceSnapshots");

            migrationBuilder.DropColumn(
                name: "FileSizeBytes",
                table: "ComplianceSnapshots");

            migrationBuilder.DropColumn(
                name: "IssuedBy",
                table: "ComplianceSnapshots");

            migrationBuilder.DropColumn(
                name: "IssuedDate",
                table: "ComplianceSnapshots");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "ComplianceSnapshots");

            migrationBuilder.DropColumn(
                name: "OriginalFileName",
                table: "ComplianceSnapshots");

            migrationBuilder.DropColumn(
                name: "ReferenceNumber",
                table: "ComplianceSnapshots");

            migrationBuilder.DropColumn(
                name: "StoredFileName",
                table: "ComplianceSnapshots");

            migrationBuilder.DropColumn(
                name: "UploadedAtUtc",
                table: "ComplianceSnapshots");
        }
    }
}
