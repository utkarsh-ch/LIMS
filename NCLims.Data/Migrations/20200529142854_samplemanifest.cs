using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class samplemanifest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "GrossWeightG",
                table: "Sample",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "Sample",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ReceivedWeightG",
                table: "Sample",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "ShippedQty",
                table: "Sample",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ShippedWeightG",
                table: "Sample",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "SourceHarvestInfo",
                table: "Sample",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GrossWeightG",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "ReceivedWeightG",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "ShippedQty",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "ShippedWeightG",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "SourceHarvestInfo",
                table: "Sample");
        }
    }
}
