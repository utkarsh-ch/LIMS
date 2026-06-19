using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class NavMenuSpecialProcessing : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SopGroup",
                table: "NavMenuItem",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialProcessingMethod",
                table: "NavMenuItem",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SopGroup",
                table: "BatchSop",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SopGroup",
                table: "NavMenuItem");

            migrationBuilder.DropColumn(
                name: "SpecialProcessingMethod",
                table: "NavMenuItem");

            migrationBuilder.DropColumn(
                name: "SopGroup",
                table: "BatchSop");
        }
    }
}
