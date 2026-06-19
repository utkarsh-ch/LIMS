using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations;

public partial class PanelAnalyteConstituents1 : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "ChildPanelAnalyteId",
            table: "PanelAnalyteConstituent",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateIndex(
            name: "IX_PanelAnalyteConstituent_ChildPanelAnalyteId",
            table: "PanelAnalyteConstituent",
            column: "ChildPanelAnalyteId",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_PanelAnalyteConstituent_PanelAnalyte_ChildPanelAnalyteId",
            table: "PanelAnalyteConstituent",
            column: "ChildPanelAnalyteId",
            principalTable: "PanelAnalyte",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_PanelAnalyteConstituent_PanelAnalyte_ChildPanelAnalyteId",
            table: "PanelAnalyteConstituent");

        migrationBuilder.DropIndex(
            name: "IX_PanelAnalyteConstituent_ChildPanelAnalyteId",
            table: "PanelAnalyteConstituent");

        migrationBuilder.DropColumn(
            name: "ChildPanelAnalyteId",
            table: "PanelAnalyteConstituent");
    }
}