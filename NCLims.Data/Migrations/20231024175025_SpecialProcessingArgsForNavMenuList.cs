using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class SpecialProcessingArgsForNavMenuList : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SopGroup",
                table: "NavMenuItem");

            migrationBuilder.AddColumn<string>(
                name: "SpecialProcessingArgs",
                table: "NavMenuItem",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SpecialProcessingArgs",
                table: "NavMenuItem");

            migrationBuilder.AddColumn<string>(
                name: "SopGroup",
                table: "NavMenuItem",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }
    }
}
