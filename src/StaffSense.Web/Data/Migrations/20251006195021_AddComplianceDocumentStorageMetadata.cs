using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StaffSense.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddComplianceDocumentStorageMetadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DocumentChecksum",
                table: "ComplianceSnapshots",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.AddColumn<string>(
                name: "StorageProvider",
                table: "ComplianceSnapshots",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "Local");

            migrationBuilder.Sql("UPDATE ComplianceSnapshots SET StorageProvider = 'Local' WHERE StorageProvider IS NULL OR StorageProvider = '';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DocumentChecksum",
                table: "ComplianceSnapshots");

            migrationBuilder.DropColumn(
                name: "StorageProvider",
                table: "ComplianceSnapshots");
        }
    }
}
