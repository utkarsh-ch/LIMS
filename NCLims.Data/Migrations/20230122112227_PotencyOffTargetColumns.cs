using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class PotencyOffTargetColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "PotenctTargetDifference",
                table: "SamplePanelAnalyte",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PotencyOffTarget",
                table: "SamplePanelAnalyte",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "PotencyTargetType",
                table: "SamplePanelAnalyte",
                type: "int",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PotenctTargetDifference",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "PotencyOffTarget",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "PotencyTargetType",
                table: "SamplePanelAnalyte");
        }
    }
}
