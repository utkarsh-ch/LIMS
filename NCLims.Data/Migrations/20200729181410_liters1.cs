using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class liters1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DefaultExtractionVolumeL",
                table: "Panel");

            migrationBuilder.AddColumn<double>(
                name: "DefaultExtractionVolumeMl",
                table: "Panel",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DefaultExtractionVolumeMl",
                table: "Panel");

            migrationBuilder.AddColumn<double>(
                name: "DefaultExtractionVolumeL",
                table: "Panel",
                type: "float",
                nullable: true);
        }
    }
}
