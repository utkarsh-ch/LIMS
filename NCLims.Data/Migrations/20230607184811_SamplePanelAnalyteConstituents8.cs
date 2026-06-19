using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class SamplePanelAnalyteConstituents8 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PanelAnalyteConstituent_ConstituentPanelAnalyteId",
                table: "PanelAnalyteConstituent");

            migrationBuilder.CreateIndex(
                name: "IX_PanelAnalyteConstituent_ConstituentPanelAnalyteId",
                table: "PanelAnalyteConstituent",
                column: "ConstituentPanelAnalyteId",
                unique: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
