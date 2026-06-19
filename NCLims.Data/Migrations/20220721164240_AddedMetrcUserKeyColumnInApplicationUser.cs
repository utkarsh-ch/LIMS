using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class AddedMetrcUserKeyColumnInApplicationUser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MetrcUserKey",
                table: "Lab");

            migrationBuilder.AddColumn<string>(
                name: "MetrcUserKey",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MetrcUserKey",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "MetrcUserKey",
                table: "Lab",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
