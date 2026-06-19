using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class potencyTargets : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "PotencyTargetHigh",
                table: "Sample",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "PotencyTargetLow",
                table: "Sample",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PotencyTargetHigh",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "PotencyTargetLow",
                table: "Sample");
        }
    }
}
