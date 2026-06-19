using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class TargetPotencyRange : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "PotencyTargetHigh",
                table: "SamplePanelAnalyte",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "PotencyTargetLow",
                table: "SamplePanelAnalyte",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PotencyTargetType",
                table: "Sample",
                type: "int",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PotencyTargetHigh",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "PotencyTargetLow",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "PotencyTargetType",
                table: "Sample");
        }
    }
}
