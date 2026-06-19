using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class NavMenuItems2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NavMenuItem_LabId_MenuName_Slug",
                table: "NavMenuItem");

            migrationBuilder.DropColumn(
                name: "MenuName",
                table: "NavMenuItem");

            migrationBuilder.DropColumn(
                name: "MenuSlug",
                table: "NavMenuItem");

            migrationBuilder.AddColumn<string>(
                name: "MenuKey",
                table: "NavMenuItem",
                type: "nvarchar(20)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_NavMenuItem_LabId_MenuKey_Slug",
                table: "NavMenuItem",
                columns: new[] { "LabId", "MenuKey", "Slug" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NavMenuItem_LabId_MenuKey_Slug",
                table: "NavMenuItem");

            migrationBuilder.DropColumn(
                name: "MenuKey",
                table: "NavMenuItem");

            migrationBuilder.AddColumn<string>(
                name: "MenuName",
                table: "NavMenuItem",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MenuSlug",
                table: "NavMenuItem",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_NavMenuItem_LabId_MenuName_Slug",
                table: "NavMenuItem",
                columns: new[] { "LabId", "MenuName", "Slug" },
                unique: true);
        }
    }
}
