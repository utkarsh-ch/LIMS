using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class RetestInStateFileFormat : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AnalyteStateFileFormat_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_ClientLicenseCategoryId_TestCategoryI~",
                table: "AnalyteStateFileFormat");

            migrationBuilder.AddColumn<bool>(
                name: "Retest",
                table: "AnalyteStateFileFormat",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_ClientLicenseCategoryId_TestCategoryI~",
                table: "AnalyteStateFileFormat",
                columns: new[] { "StateId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "ClientLicenseCategoryId", "TestCategoryId", "PotencyCategoryId", "Inhaled", "Solvent", "Retest" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AnalyteStateFileFormat_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_ClientLicenseCategoryId_TestCategoryI~",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropColumn(
                name: "Retest",
                table: "AnalyteStateFileFormat");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_ClientLicenseCategoryId_TestCategoryI~",
                table: "AnalyteStateFileFormat",
                columns: new[] { "StateId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "ClientLicenseCategoryId", "TestCategoryId", "PotencyCategoryId", "Inhaled", "Solvent" },
                unique: true);
        }
    }
}
