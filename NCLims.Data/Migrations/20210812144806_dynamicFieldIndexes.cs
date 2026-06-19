using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class dynamicFieldIndexes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_PotencyCategoryId_In~",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteStateFileFormat_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_PotencyCategoryId_Inha~",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteLimit_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_PotencyCategoryId_Inhaled_Solvent",
                table: "AnalyteLimit");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteCoAFormat_LabId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_PotencyCategoryId_Inhaled_Solv~",
                table: "AnalyteCoAFormat");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_ClientLicenseCategoryId_TestCategor~",
                table: "InstrumentTypeAnalyteLoq",
                columns: new[] { "StateId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "ClientLicenseCategoryId", "TestCategoryId", "PotencyCategoryId", "Inhaled", "Solvent" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_ClientLicenseCategoryId_TestCategoryI~",
                table: "AnalyteStateFileFormat",
                columns: new[] { "StateId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "ClientLicenseCategoryId", "TestCategoryId", "PotencyCategoryId", "Inhaled", "Solvent" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_ClientLicenseCategoryId_TestCategoryId_PotencyC~",
                table: "AnalyteLimit",
                columns: new[] { "StateId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "ClientLicenseCategoryId", "TestCategoryId", "PotencyCategoryId", "Inhaled", "Solvent" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteCoAFormat_LabId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_ClientLicenseCategoryId_TestCategoryId_Potenc~",
                table: "AnalyteCoAFormat",
                columns: new[] { "LabId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "ClientLicenseCategoryId", "TestCategoryId", "PotencyCategoryId", "Inhaled", "Solvent" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_ClientLicenseCategoryId_TestCategor~",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteStateFileFormat_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_ClientLicenseCategoryId_TestCategoryI~",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteLimit_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_ClientLicenseCategoryId_TestCategoryId_PotencyC~",
                table: "AnalyteLimit");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteCoAFormat_LabId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_ClientLicenseCategoryId_TestCategoryId_Potenc~",
                table: "AnalyteCoAFormat");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_PotencyCategoryId_In~",
                table: "InstrumentTypeAnalyteLoq",
                columns: new[] { "StateId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "TestCategoryId", "PotencyCategoryId", "Inhaled", "Solvent" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_PotencyCategoryId_Inha~",
                table: "AnalyteStateFileFormat",
                columns: new[] { "StateId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "TestCategoryId", "PotencyCategoryId", "Inhaled", "Solvent" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_PotencyCategoryId_Inhaled_Solvent",
                table: "AnalyteLimit",
                columns: new[] { "StateId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "TestCategoryId", "PotencyCategoryId", "Inhaled", "Solvent" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteCoAFormat_LabId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_PotencyCategoryId_Inhaled_Solv~",
                table: "AnalyteCoAFormat",
                columns: new[] { "LabId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "TestCategoryId", "PotencyCategoryId", "Inhaled", "Solvent" });
        }
    }
}
