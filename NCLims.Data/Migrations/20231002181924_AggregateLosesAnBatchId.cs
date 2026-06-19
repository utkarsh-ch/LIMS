using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class AggregateLosesAnBatchId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SampleAnalyteAggregateResult_Batch_AnalyticalBatchId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropIndex(
                name: "IX_SampleAnalyteAggregateResult_AnalyticalBatchId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropColumn(
                name: "AnalyticalBatchId",
                table: "SampleAnalyteAggregateResult");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AnalyticalBatchId",
                table: "SampleAnalyteAggregateResult",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SampleAnalyteAggregateResult_AnalyticalBatchId",
                table: "SampleAnalyteAggregateResult",
                column: "AnalyticalBatchId");

            migrationBuilder.AddForeignKey(
                name: "FK_SampleAnalyteAggregateResult_Batch_AnalyticalBatchId",
                table: "SampleAnalyteAggregateResult",
                column: "AnalyticalBatchId",
                principalTable: "Batch",
                principalColumn: "Id");
        }
    }
}
