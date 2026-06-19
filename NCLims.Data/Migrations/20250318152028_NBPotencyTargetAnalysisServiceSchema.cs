using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class NBPotencyTargetAnalysisServiceSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "SampleAnalyteAggregateResult",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PotencyOffTarget",
                table: "SampleAnalyteAggregateResult",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "PotencyTargetDifference",
                table: "SampleAnalyteAggregateResult",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "PotencyTargetHigh",
                table: "SampleAnalyteAggregateResult",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "PotencyTargetLow",
                table: "SampleAnalyteAggregateResult",
                type: "real",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropColumn(
                name: "PotencyOffTarget",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropColumn(
                name: "PotencyTargetDifference",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropColumn(
                name: "PotencyTargetHigh",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropColumn(
                name: "PotencyTargetLow",
                table: "SampleAnalyteAggregateResult");
        }
    }
}
