using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class panelanalytecomputed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Computed",
                table: "SamplePanelAnalyte",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Computed",
                table: "PanelAnalyte",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Computed",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "Computed",
                table: "PanelAnalyte");
        }
    }
}
