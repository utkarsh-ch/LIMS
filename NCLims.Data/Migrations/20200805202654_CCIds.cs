using System.Data;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class CCIds : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ConfidentCannabisId",
                table: "Sample",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConfidentCannabisId",
                table: "Manifest",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserInitials",
                table: "AspNetUsers",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Sample_ConfidentCannabisId",
                table: "Sample",
                column: "ConfidentCannabisId",
                unique: true,
                filter: "ConfidentCannabisId is not null");

            migrationBuilder.CreateIndex(
                name: "IX_Manifest_ConfidentCannabisId",
                table: "Manifest",
                column: "ConfidentCannabisId",
                unique: true,
                filter: "ConfidentCannabisId is not null");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_UserInitials_LabId",
                table: "AspNetUsers",
                columns: new[] {"UserInitials", "LabId"},
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Sample_ConfidentCannabisId",
                table: "Sample");

            migrationBuilder.DropIndex(
                name: "IX_Manifest_ConfidentCannabisId",
                table: "Manifest");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUser_UserInitials_LabId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "ConfidentCannabisId",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "ConfidentCannabisId",
                table: "Manifest");

            migrationBuilder.DropColumn(
                name: "UserInitials",
                table: "AspNetUsers");
        }
    }
}
