using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class NavMenuItems1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NavMenuItem_LabId_MenuName_ParentItemId_Slug",
                table: "NavMenuItem");

            migrationBuilder.RenameColumn(
                name: "Display",
                table: "NavMenuItem",
                newName: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_NavMenuItem_LabId_MenuName_Slug",
                table: "NavMenuItem",
                columns: new[] { "LabId", "MenuName", "Slug" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NavMenuItem_LabId_MenuName_Slug",
                table: "NavMenuItem");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "NavMenuItem",
                newName: "Display");

            migrationBuilder.CreateIndex(
                name: "IX_NavMenuItem_LabId_MenuName_ParentItemId_Slug",
                table: "NavMenuItem",
                columns: new[] { "LabId", "MenuName", "ParentItemId", "Slug" },
                unique: true);
        }
    }
}
