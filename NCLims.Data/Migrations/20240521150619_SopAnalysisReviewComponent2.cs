using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class SopAnalysisReviewComponent2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SopId",
                table: "SopAnalysisReviewComponent",
                newName: "AnalyticalBatchSopId");

            migrationBuilder.RenameIndex(
                name: "IX_SopAnalysisReviewComponent_SopId_ComponentName_DisplayName",
                table: "SopAnalysisReviewComponent",
                newName: "IX_SopAnalysisReviewComponent_AnalyticalBatchSopId_ComponentName_DisplayName");

            migrationBuilder.AddForeignKey(
                name: "FK_SopAnalysisReviewComponent_BatchSop_AnalyticalBatchSopId",
                table: "SopAnalysisReviewComponent",
                column: "AnalyticalBatchSopId",
                principalTable: "BatchSop",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SopAnalysisReviewComponent_BatchSop_AnalyticalBatchSopId",
                table: "SopAnalysisReviewComponent");

            migrationBuilder.RenameColumn(
                name: "AnalyticalBatchSopId",
                table: "SopAnalysisReviewComponent",
                newName: "SopId");

            migrationBuilder.RenameIndex(
                name: "IX_SopAnalysisReviewComponent_AnalyticalBatchSopId_ComponentName_DisplayName",
                table: "SopAnalysisReviewComponent",
                newName: "IX_SopAnalysisReviewComponent_SopId_ComponentName_DisplayName");
        }
    }
}
