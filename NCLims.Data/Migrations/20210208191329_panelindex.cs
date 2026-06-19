using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class panelindex : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Panel_Name",
                table: "Panel");

            migrationBuilder.CreateIndex(
                name: "IX_Panel_Name_LabId",
                table: "Panel",
                columns: new[] { "Name", "LabId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Panel_Name_LabId",
                table: "Panel");

            migrationBuilder.CreateIndex(
                name: "IX_Panel_Name",
                table: "Panel",
                column: "Name",
                unique: true);
        }
    }
}
