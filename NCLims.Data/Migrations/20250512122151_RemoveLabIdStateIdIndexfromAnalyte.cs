using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class RemoveLabIdStateIdIndexfromAnalyte : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Analyte_Name_StateId_LabId",
                table: "Analyte");

            migrationBuilder.CreateIndex(
                name: "IX_Analyte_Cas",
                table: "Analyte",
                column: "Cas",
                unique: true,
                filter: "[Cas] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Analyte_Name",
                table: "Analyte",
                column: "Name",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Analyte_Cas",
                table: "Analyte");

            migrationBuilder.DropIndex(
                name: "IX_Analyte_Name",
                table: "Analyte");

            migrationBuilder.CreateIndex(
                name: "IX_Analyte_Name_StateId_LabId",
                table: "Analyte",
                columns: new[] { "Name", "StateId", "LabId" },
                unique: true,
                filter: "[StateId] IS NOT NULL AND [LabId] IS NOT NULL");
        }
    }
}
