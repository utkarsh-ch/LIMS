using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class PanelAnalyteEffectiveDateIndex : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PanelAnalyteConstituent_ComputedPanelAnalyteId_ConstituentPanelAnalyteId",
                table: "PanelAnalyteConstituent");

            migrationBuilder.DropIndex(
                name: "IX_PanelAnalyte_PanelId_AnalyteId",
                table: "PanelAnalyte");

            migrationBuilder.CreateIndex(
                name: "IX_PanelAnalyteConstituent_ComputedPanelAnalyteId_ConstituentPanelAnalyteId_EffectiveStartDate_EffectiveEndDate",
                table: "PanelAnalyteConstituent",
                columns: new[] { "ComputedPanelAnalyteId", "ConstituentPanelAnalyteId", "EffectiveStartDate", "EffectiveEndDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PanelAnalyte_PanelId_AnalyteId_EffectiveStartDate_EffectiveEndDate",
                table: "PanelAnalyte",
                columns: new[] { "PanelId", "AnalyteId", "EffectiveStartDate", "EffectiveEndDate" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PanelAnalyteConstituent_ComputedPanelAnalyteId_ConstituentPanelAnalyteId_EffectiveStartDate_EffectiveEndDate",
                table: "PanelAnalyteConstituent");

            migrationBuilder.DropIndex(
                name: "IX_PanelAnalyte_PanelId_AnalyteId_EffectiveStartDate_EffectiveEndDate",
                table: "PanelAnalyte");

            migrationBuilder.CreateIndex(
                name: "IX_PanelAnalyteConstituent_ComputedPanelAnalyteId_ConstituentPanelAnalyteId",
                table: "PanelAnalyteConstituent",
                columns: new[] { "ComputedPanelAnalyteId", "ConstituentPanelAnalyteId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PanelAnalyte_PanelId_AnalyteId",
                table: "PanelAnalyte",
                columns: new[] { "PanelId", "AnalyteId" },
                unique: true);
        }
    }
}
