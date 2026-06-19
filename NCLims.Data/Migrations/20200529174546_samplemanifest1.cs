using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class samplemanifest1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LabId",
                table: "Panel",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Panel_LabId",
                table: "Panel",
                column: "LabId");

            migrationBuilder.AddForeignKey(
                name: "FK_Panel_Lab_LabId",
                table: "Panel",
                column: "LabId",
                principalTable: "Lab",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Panel_Lab_LabId",
                table: "Panel");

            migrationBuilder.DropIndex(
                name: "IX_Panel_LabId",
                table: "Panel");

            migrationBuilder.DropColumn(
                name: "LabId",
                table: "Panel");
        }
    }
}
