using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUnitsAndLimitedAnalytesToSample : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GrossWeightUnit",
                table: "Sample",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "LimitedAnalytes",
                table: "Sample",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShippedUnit",
                table: "Sample",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SourcePackageUnit",
                table: "Sample",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GrossWeightUnit",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "LimitedAnalytes",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "ShippedUnit",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "SourcePackageUnit",
                table: "Sample");
        }
    }
}
