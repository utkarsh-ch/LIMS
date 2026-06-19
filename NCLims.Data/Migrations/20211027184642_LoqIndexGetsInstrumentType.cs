using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class LoqIndexGetsInstrumentType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_ClientLicenseCategoryId_TestCategor~",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_StateId_AnalyteId_InstrumentTypeId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_ClientLicenseCateg~",
                table: "InstrumentTypeAnalyteLoq",
                columns: new[] { "StateId", "AnalyteId", "InstrumentTypeId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "ClientLicenseCategoryId", "TestCategoryId", "PotencyCategoryId", "Inhaled", "Solvent" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_StateId_AnalyteId_InstrumentTypeId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_ClientLicenseCateg~",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_ClientLicenseCategoryId_TestCategor~",
                table: "InstrumentTypeAnalyteLoq",
                columns: new[] { "StateId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "ClientLicenseCategoryId", "TestCategoryId", "PotencyCategoryId", "Inhaled", "Solvent" },
                unique: true);
        }
    }
}
