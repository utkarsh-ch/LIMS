using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class ThcAndCbdTargetColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "CbdPotencyTargetHigh",
                table: "Sample",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "CbdPotencyTargetLow",
                table: "Sample",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PotencyTargetUnit",
                table: "Sample",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "ThcPotencyTargetHigh",
                table: "Sample",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "ThcPotencyTargetLow",
                table: "Sample",
                type: "real",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CbdPotencyTargetHigh",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "CbdPotencyTargetLow",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "PotencyTargetUnit",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "ThcPotencyTargetHigh",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "ThcPotencyTargetLow",
                table: "Sample");
        }
    }
}
