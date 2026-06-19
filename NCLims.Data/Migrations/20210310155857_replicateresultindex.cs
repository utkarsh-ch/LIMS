using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class replicateresultindex : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ReplicateResult_SamplePanelAnalyteId",
                table: "ReplicateResult");

            migrationBuilder.DropIndex(
                name: "IX_RawResult_AnalyteId",
                table: "RawResult");

            migrationBuilder.CreateIndex(
                name: "IX_ReplicateResult_SamplePanelAnalyteId_RawResultId",
                table: "ReplicateResult",
                columns: new[] { "SamplePanelAnalyteId", "RawResultId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RawResult_AnalyteId_RawDataFileId",
                table: "RawResult",
                columns: new[] { "AnalyteId", "RawDataFileId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ReplicateResult_SamplePanelAnalyteId_RawResultId",
                table: "ReplicateResult");

            migrationBuilder.DropIndex(
                name: "IX_RawResult_AnalyteId_RawDataFileId",
                table: "RawResult");

            migrationBuilder.CreateIndex(
                name: "IX_ReplicateResult_SamplePanelAnalyteId",
                table: "ReplicateResult",
                column: "SamplePanelAnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_RawResult_AnalyteId",
                table: "RawResult",
                column: "AnalyteId");
        }
    }
}
