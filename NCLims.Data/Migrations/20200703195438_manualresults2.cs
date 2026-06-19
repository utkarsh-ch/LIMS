using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class manualresults2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ManualCount",
                table: "SamplePanelAnalyte",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ManualPresence",
                table: "SamplePanelAnalyte",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ManualCount",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "ManualPresence",
                table: "SamplePanelAnalyte");
        }
    }
}
