using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class newbatch2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Required",
                schema: "newbatch",
                table: "SopField");

            migrationBuilder.DropColumn(
                name: "SheetLocation",
                schema: "newbatch",
                table: "SopField");

            migrationBuilder.AddColumn<int>(
                name: "FieldConstraint",
                schema: "newbatch",
                table: "SopField",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StandardFieldType",
                schema: "newbatch",
                table: "SopField",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FieldConstraint",
                schema: "newbatch",
                table: "SopField");

            migrationBuilder.DropColumn(
                name: "StandardFieldType",
                schema: "newbatch",
                table: "SopField");

            migrationBuilder.AddColumn<bool>(
                name: "Required",
                schema: "newbatch",
                table: "SopField",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "SheetLocation",
                schema: "newbatch",
                table: "SopField",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApplicationUserRoleRoleId",
                table: "AspNetUsers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApplicationUserRoleUserId",
                table: "AspNetUsers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApplicationRoleId",
                table: "AspNetUserRoles",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_ApplicationUserRoleUserId_ApplicationUserRoleRoleId",
                table: "AspNetUsers",
                columns: new[] { "ApplicationUserRoleUserId", "ApplicationUserRoleRoleId" });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_ApplicationRoleId",
                table: "AspNetUserRoles",
                column: "ApplicationRoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_ApplicationRoleId",
                table: "AspNetUserRoles",
                column: "ApplicationRoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_AspNetUserRoles_ApplicationUserRoleUserId_ApplicationUserRoleRoleId",
                table: "AspNetUsers",
                columns: new[] { "ApplicationUserRoleUserId", "ApplicationUserRoleRoleId" },
                principalTable: "AspNetUserRoles",
                principalColumns: new[] { "UserId", "RoleId" },
                onDelete: ReferentialAction.Restrict);
        }
    }
}
