using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StaffSense.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class SyncModelAfterAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_UserAccountEntity",
                table: "UserAccountEntity");

            migrationBuilder.RenameTable(
                name: "UserAccountEntity",
                newName: "UserAccounts");

            migrationBuilder.RenameIndex(
                name: "IX_UserAccountEntity_TenantId_NormalizedEmail",
                table: "UserAccounts",
                newName: "IX_UserAccounts_TenantId_NormalizedEmail");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserAccounts",
                table: "UserAccounts",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_UserAccounts",
                table: "UserAccounts");

            migrationBuilder.RenameTable(
                name: "UserAccounts",
                newName: "UserAccountEntity");

            migrationBuilder.RenameIndex(
                name: "IX_UserAccounts_TenantId_NormalizedEmail",
                table: "UserAccountEntity",
                newName: "IX_UserAccountEntity_TenantId_NormalizedEmail");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserAccountEntity",
                table: "UserAccountEntity",
                column: "Id");
        }
    }
}
