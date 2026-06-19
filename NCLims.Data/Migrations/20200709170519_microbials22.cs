using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class microbials22 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExtractionVolume",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "SampleWeight",
                table: "SamplePanelAnalyte");

            migrationBuilder.AddColumn<double>(
                name: "ExtractionVolume",
                table: "SamplePanel",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SampleWeight",
                table: "SamplePanel",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExtractionVolume",
                table: "SamplePanel");

            migrationBuilder.DropColumn(
                name: "SampleWeight",
                table: "SamplePanel");

            migrationBuilder.AddColumn<double>(
                name: "ExtractionVolume",
                table: "SamplePanelAnalyte",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SampleWeight",
                table: "SamplePanelAnalyte",
                type: "float",
                nullable: true);
        }
    }
}
