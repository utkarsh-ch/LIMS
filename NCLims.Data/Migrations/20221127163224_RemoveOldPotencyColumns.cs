using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class RemoveOldPotencyColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PotencyTargetHigh",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "PotencyTargetLow",
                table: "Sample");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "PotencyTargetHigh",
                table: "Sample",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "PotencyTargetLow",
                table: "Sample",
                type: "float",
                nullable: true);
        }
    }
}
