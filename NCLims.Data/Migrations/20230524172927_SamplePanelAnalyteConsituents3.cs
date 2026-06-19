using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class SamplePanelAnalyteConsituents3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Active",
                table: "SamplePanelAnalyteConstituent");

            migrationBuilder.DropColumn(
                name: "Deleted",
                table: "SamplePanelAnalyteConstituent");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Active",
                table: "SamplePanelAnalyteConstituent",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Deleted",
                table: "SamplePanelAnalyteConstituent",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
