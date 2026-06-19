using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class SamplePanelAnalyteConstituents7 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Computed",
                table: "PanelAnalyte",
                newName: "ComputeReplicate");

            migrationBuilder.AddColumn<bool>(
                name: "ComputeAggregate",
                table: "PanelAnalyte",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ComputeAggregate",
                table: "PanelAnalyte");

            migrationBuilder.RenameColumn(
                name: "ComputeReplicate",
                table: "PanelAnalyte",
                newName: "Computed");
        }
    }
}
