using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class ResultsRegressionTests2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RegressionSamplePanelAnalyte_SamplePanelAnalyteId",
                schema: "test",
                table: "RegressionSamplePanelAnalyte");

            migrationBuilder.CreateIndex(
                name: "IX_RegressionSamplePanelAnalyte_SamplePanelAnalyteId_RegressionSamplePanelId",
                schema: "test",
                table: "RegressionSamplePanelAnalyte",
                columns: new[] { "SamplePanelAnalyteId", "RegressionSamplePanelId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RegressionSamplePanelAnalyte_SamplePanelAnalyteId_RegressionSamplePanelId",
                schema: "test",
                table: "RegressionSamplePanelAnalyte");

            migrationBuilder.CreateIndex(
                name: "IX_RegressionSamplePanelAnalyte_SamplePanelAnalyteId",
                schema: "test",
                table: "RegressionSamplePanelAnalyte",
                column: "SamplePanelAnalyteId",
                unique: true);
        }
    }
}
