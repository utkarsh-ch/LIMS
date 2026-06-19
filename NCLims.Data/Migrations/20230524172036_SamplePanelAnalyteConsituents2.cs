using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class SamplePanelAnalyteConsituents2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ForceLloqToZero",
                table: "SamplePanelAnalyte",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ForceLloqToZero",
                table: "PanelAnalyte",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ForceLloqToZero",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "ForceLloqToZero",
                table: "PanelAnalyte");
        }
    }
}
