using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class QCValidationSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AnalyticalBatchSample_PrepBatchSampleId",
                table: "AnalyticalBatchSample");

            migrationBuilder.AddColumn<int>(
                name: "HistoricalDays",
                table: "PrepBatchSopControlSample",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HistoricalDays",
                table: "AnalyticalBatchSopControlSample",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "QCPass",
                table: "AnalyticalBatchSampleAnalyteResult",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "QCPercentRecovery",
                table: "AnalyticalBatchSampleAnalyteResult",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QCMethod",
                table: "AnalyticalBatchSample",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "QCPass",
                table: "AnalyticalBatchSample",
                type: "bit",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticalBatchSample_PrepBatchSampleId",
                table: "AnalyticalBatchSample",
                column: "PrepBatchSampleId",
                unique: true,
                filter: "[PrepBatchSampleId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AnalyticalBatchSample_PrepBatchSampleId",
                table: "AnalyticalBatchSample");

            migrationBuilder.DropColumn(
                name: "HistoricalDays",
                table: "PrepBatchSopControlSample");

            migrationBuilder.DropColumn(
                name: "HistoricalDays",
                table: "AnalyticalBatchSopControlSample");

            migrationBuilder.DropColumn(
                name: "QCPass",
                table: "AnalyticalBatchSampleAnalyteResult");

            migrationBuilder.DropColumn(
                name: "QCPercentRecovery",
                table: "AnalyticalBatchSampleAnalyteResult");

            migrationBuilder.DropColumn(
                name: "QCMethod",
                table: "AnalyticalBatchSample");

            migrationBuilder.DropColumn(
                name: "QCPass",
                table: "AnalyticalBatchSample");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticalBatchSample_PrepBatchSampleId",
                table: "AnalyticalBatchSample",
                column: "PrepBatchSampleId");
        }
    }
}
