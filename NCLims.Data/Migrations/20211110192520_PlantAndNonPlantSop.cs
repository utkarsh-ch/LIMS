using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class PlantAndNonPlantSop : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Sop",
                table: "Panel",
                newName: "PlantSop");

            migrationBuilder.AddColumn<string>(
                name: "NonPlantSop",
                table: "Panel",
                maxLength: 150,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NonPlantSop",
                table: "Panel");

            migrationBuilder.DropColumn(
                name: "PlantSop",
                table: "Panel");

            migrationBuilder.AddColumn<string>(
                name: "Sop",
                table: "Panel",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);
        }
    }
}
