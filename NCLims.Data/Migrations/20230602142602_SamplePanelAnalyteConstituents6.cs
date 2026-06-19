using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class SamplePanelAnalyteConstituents6 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ForceLloqToZero",
                table: "SamplePanelAnalyte",
                newName: "ForceLoqsToNull");

            migrationBuilder.RenameColumn(
                name: "ForceLloqToZero",
                table: "PanelAnalyte",
                newName: "ForceLoqsToNull");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ForceLoqsToNull",
                table: "SamplePanelAnalyte",
                newName: "ForceLloqToZero");

            migrationBuilder.RenameColumn(
                name: "ForceLoqsToNull",
                table: "PanelAnalyte",
                newName: "ForceLloqToZero");
        }
    }
}
