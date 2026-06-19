using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class defaultdilutionandextraction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "DefaultDilution",
                table: "Panel",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "DefaultExtractionVolumeMl",
                table: "Panel",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DefaultDilution",
                table: "Panel");

            migrationBuilder.DropColumn(
                name: "DefaultExtractionVolumeMl",
                table: "Panel");
        }
    }
}
