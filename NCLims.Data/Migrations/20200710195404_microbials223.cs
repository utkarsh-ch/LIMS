using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class microbials223 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DrySampleWeight",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "MoistureContent",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "WetSampleWeight",
                table: "SamplePanelAnalyte");

            migrationBuilder.AddColumn<double>(
                name: "Dilution",
                table: "SamplePanel",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Dilution",
                table: "SamplePanel");

            migrationBuilder.AddColumn<double>(
                name: "DrySampleWeight",
                table: "SamplePanelAnalyte",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "MoistureContent",
                table: "SamplePanelAnalyte",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "WetSampleWeight",
                table: "SamplePanelAnalyte",
                type: "float",
                nullable: true);
        }
    }
}
