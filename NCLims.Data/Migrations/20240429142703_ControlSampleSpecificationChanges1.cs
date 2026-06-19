using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class ControlSampleSpecificationChanges1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "QAFactor",
                table: "PrepBatchSopControlSample",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QATargetRangeHigh",
                table: "PrepBatchSopControlSample",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QATargetRangeLow",
                table: "PrepBatchSopControlSample",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QAFactor",
                table: "AnalyticalBatchSopControlSample",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QATargetRangeHigh",
                table: "AnalyticalBatchSopControlSample",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QATargetRangeLow",
                table: "AnalyticalBatchSopControlSample",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QAFactor",
                table: "PrepBatchSopControlSample");

            migrationBuilder.DropColumn(
                name: "QATargetRangeHigh",
                table: "PrepBatchSopControlSample");

            migrationBuilder.DropColumn(
                name: "QATargetRangeLow",
                table: "PrepBatchSopControlSample");

            migrationBuilder.DropColumn(
                name: "QAFactor",
                table: "AnalyticalBatchSopControlSample");

            migrationBuilder.DropColumn(
                name: "QATargetRangeHigh",
                table: "AnalyticalBatchSopControlSample");

            migrationBuilder.DropColumn(
                name: "QATargetRangeLow",
                table: "AnalyticalBatchSopControlSample");
        }
    }
}
