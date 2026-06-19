using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class moisturecontent : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "DrySampleWeight",
                table: "SamplePanelAnalyte",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "GrossDryWeight",
                table: "SamplePanelAnalyte",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "GrossWetWeight",
                table: "SamplePanelAnalyte",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "MoistureContent",
                table: "SamplePanelAnalyte",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "PanWeight",
                table: "SamplePanelAnalyte",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "WetSampleWeight",
                table: "SamplePanelAnalyte",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DrySampleWeight",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "GrossDryWeight",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "GrossWetWeight",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "MoistureContent",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "PanWeight",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "WetSampleWeight",
                table: "SamplePanelAnalyte");
        }
    }
}
