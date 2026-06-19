using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class RenamePotencyOffTargetColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PotenctTargetDifference",
                table: "SamplePanelAnalyte",
                newName: "PotencyTargetDifference");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PotencyTargetDifference",
                table: "SamplePanelAnalyte",
                newName: "PotenctTargetDifference");
        }
    }
}
