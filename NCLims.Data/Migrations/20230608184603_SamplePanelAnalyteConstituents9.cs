using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class SamplePanelAnalyteConstituents9 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Computed",
                table: "SamplePanelAnalyte",
                newName: "ComputeReplicate");

            migrationBuilder.AddColumn<bool>(
                name: "ComputeAggregate",
                table: "SamplePanelAnalyte",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ComputeAggregate",
                table: "SamplePanelAnalyte");

            migrationBuilder.RenameColumn(
                name: "ComputeReplicate",
                table: "SamplePanelAnalyte",
                newName: "Computed");
        }
    }
}
