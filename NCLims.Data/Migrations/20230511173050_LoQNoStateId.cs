using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class LoQNoStateId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InstrumentTypeAnalyteLoq_State_StateId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_AnalyteId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_StateId_AnalyteId_InstrumentTypeId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_ClientLicenseCateg~",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropColumn(
                name: "StateId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_AnalyteId_InstrumentTypeId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_ClientLicenseCategoryId_Te~",
                table: "InstrumentTypeAnalyteLoq",
                columns: new[] { "AnalyteId", "InstrumentTypeId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "ClientLicenseCategoryId", "TestCategoryId", "PotencyCategoryId", "Inhaled", "Solvent" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_AnalyteId_InstrumentTypeId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_ClientLicenseCategoryId_Te~",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.AddColumn<int>(
                name: "StateId",
                table: "InstrumentTypeAnalyteLoq",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_AnalyteId",
                table: "InstrumentTypeAnalyteLoq",
                column: "AnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_StateId_AnalyteId_InstrumentTypeId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_ClientLicenseCateg~",
                table: "InstrumentTypeAnalyteLoq",
                columns: new[] { "StateId", "AnalyteId", "InstrumentTypeId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "ClientLicenseCategoryId", "TestCategoryId", "PotencyCategoryId", "Inhaled", "Solvent" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_InstrumentTypeAnalyteLoq_State_StateId",
                table: "InstrumentTypeAnalyteLoq",
                column: "StateId",
                principalTable: "State",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
