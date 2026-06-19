using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRolePermissionColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SopField_AspNetRoles_ApplicationRoleId",
                table: "SopField");

            migrationBuilder.AddColumn<string>(
                name: "Permission",
                table: "SopField",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "SopField",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SopField_AspNetRoles_ApplicationRoleId",
                table: "SopField",
                column: "ApplicationRoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SopField_AspNetRoles_ApplicationRoleId",
                table: "SopField");

            migrationBuilder.DropColumn(
                name: "Permission",
                table: "SopField");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "SopField");

            migrationBuilder.AddForeignKey(
                name: "FK_SopField_AspNetRoles_ApplicationRoleId",
                table: "SopField",
                column: "ApplicationRoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
