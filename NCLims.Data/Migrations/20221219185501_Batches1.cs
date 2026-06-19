using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class Batches1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Batch_BatchSop_AnalyticalBatchSopId",
                table: "Batch");

            migrationBuilder.DropIndex(
                name: "IX_Batch_AnalyticalBatchSopId",
                table: "Batch");

            migrationBuilder.DropColumn(
                name: "AnalyticalBatchSopId",
                table: "Batch");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AnalyticalBatchSopId",
                table: "Batch",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Batch_AnalyticalBatchSopId",
                table: "Batch",
                column: "AnalyticalBatchSopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Batch_BatchSop_AnalyticalBatchSopId",
                table: "Batch",
                column: "AnalyticalBatchSopId",
                principalTable: "BatchSop",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
