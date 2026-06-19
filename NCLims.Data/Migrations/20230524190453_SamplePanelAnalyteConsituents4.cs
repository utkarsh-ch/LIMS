using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class SamplePanelAnalyteConsituents4 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PanelAnalyteConstituent_PanelAnalyte_ChildPanelAnalyteId",
                table: "PanelAnalyteConstituent");

            migrationBuilder.RenameColumn(
                name: "ChildPanelAnalyteId",
                table: "PanelAnalyteConstituent",
                newName: "ConstituentPanelAnalyteId");

            migrationBuilder.RenameIndex(
                name: "IX_PanelAnalyteConstituent_ComputedPanelAnalyteId_ChildPanelAnalyteId",
                table: "PanelAnalyteConstituent",
                newName: "IX_PanelAnalyteConstituent_ComputedPanelAnalyteId_ConstituentPanelAnalyteId");

            migrationBuilder.RenameIndex(
                name: "IX_PanelAnalyteConstituent_ChildPanelAnalyteId",
                table: "PanelAnalyteConstituent",
                newName: "IX_PanelAnalyteConstituent_ConstituentPanelAnalyteId");

            migrationBuilder.AddColumn<bool>(
                name: "ForceManualPresenceToFalse",
                table: "PanelAnalyte",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_PanelAnalyteConstituent_PanelAnalyte_ConstituentPanelAnalyteId",
                table: "PanelAnalyteConstituent",
                column: "ConstituentPanelAnalyteId",
                principalTable: "PanelAnalyte",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PanelAnalyteConstituent_PanelAnalyte_ConstituentPanelAnalyteId",
                table: "PanelAnalyteConstituent");

            migrationBuilder.DropColumn(
                name: "ForceManualPresenceToFalse",
                table: "PanelAnalyte");

            migrationBuilder.RenameColumn(
                name: "ConstituentPanelAnalyteId",
                table: "PanelAnalyteConstituent",
                newName: "ChildPanelAnalyteId");

            migrationBuilder.RenameIndex(
                name: "IX_PanelAnalyteConstituent_ConstituentPanelAnalyteId",
                table: "PanelAnalyteConstituent",
                newName: "IX_PanelAnalyteConstituent_ChildPanelAnalyteId");

            migrationBuilder.RenameIndex(
                name: "IX_PanelAnalyteConstituent_ComputedPanelAnalyteId_ConstituentPanelAnalyteId",
                table: "PanelAnalyteConstituent",
                newName: "IX_PanelAnalyteConstituent_ComputedPanelAnalyteId_ChildPanelAnalyteId");

            migrationBuilder.AddForeignKey(
                name: "FK_PanelAnalyteConstituent_PanelAnalyte_ChildPanelAnalyteId",
                table: "PanelAnalyteConstituent",
                column: "ChildPanelAnalyteId",
                principalTable: "PanelAnalyte",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
