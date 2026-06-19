using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class InternalStandards : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ConfidenceStd",
                table: "AnalyticalBatchSopAnalyte",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsInternalStandard",
                table: "AnalyticalBatchSopAnalyte",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "TestStd",
                table: "AnalyticalBatchSopAnalyte",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "WarningStd",
                table: "AnalyticalBatchSopAnalyte",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ConfidenceStd",
                table: "AnalyticalBatchSopAnalyte");

            migrationBuilder.DropColumn(
                name: "IsInternalStandard",
                table: "AnalyticalBatchSopAnalyte");

            migrationBuilder.DropColumn(
                name: "TestStd",
                table: "AnalyticalBatchSopAnalyte");

            migrationBuilder.DropColumn(
                name: "WarningStd",
                table: "AnalyticalBatchSopAnalyte");
        }
    }
}
