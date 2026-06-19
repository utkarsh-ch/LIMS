using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class MoistureContentSampleFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DryWeightG",
                table: "PrepBatchSample");

            migrationBuilder.DropColumn(
                name: "GrossDryWeightG",
                table: "PrepBatchSample");

            migrationBuilder.DropColumn(
                name: "PercentLossOnDrying",
                table: "PrepBatchSample");

            migrationBuilder.DropColumn(
                name: "Rpd",
                table: "PrepBatchSample");

            migrationBuilder.AddColumn<double>(
                name: "DryWeightG",
                table: "AnalyticalBatchSample",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "GrossDryWeightG",
                table: "AnalyticalBatchSample",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "PercentLossOnDrying",
                table: "AnalyticalBatchSample",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Rpd",
                table: "AnalyticalBatchSample",
                type: "float",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DryWeightG",
                table: "AnalyticalBatchSample");

            migrationBuilder.DropColumn(
                name: "GrossDryWeightG",
                table: "AnalyticalBatchSample");

            migrationBuilder.DropColumn(
                name: "PercentLossOnDrying",
                table: "AnalyticalBatchSample");

            migrationBuilder.DropColumn(
                name: "Rpd",
                table: "AnalyticalBatchSample");

            migrationBuilder.AddColumn<double>(
                name: "DryWeightG",
                table: "PrepBatchSample",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "GrossDryWeightG",
                table: "PrepBatchSample",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "PercentLossOnDrying",
                table: "PrepBatchSample",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Rpd",
                table: "PrepBatchSample",
                type: "float",
                nullable: true);
        }
    }
}
