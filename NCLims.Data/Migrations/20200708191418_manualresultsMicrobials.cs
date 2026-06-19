using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class manualresultsMicrobials : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "ExtractionVolume",
                table: "SamplePanelAnalyte",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SampleWeight",
                table: "SamplePanelAnalyte",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InstrumentTypeId",
                table: "Panel",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Panel_InstrumentTypeId",
                table: "Panel",
                column: "InstrumentTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Panel_InstrumentType_InstrumentTypeId",
                table: "Panel",
                column: "InstrumentTypeId",
                principalTable: "InstrumentType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Panel_InstrumentType_InstrumentTypeId",
                table: "Panel");

            migrationBuilder.DropIndex(
                name: "IX_Panel_InstrumentTypeId",
                table: "Panel");

            migrationBuilder.DropColumn(
                name: "ExtractionVolume",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "SampleWeight",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "InstrumentTypeId",
                table: "Panel");
        }
    }
}
