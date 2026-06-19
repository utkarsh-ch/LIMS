using Microsoft.EntityFrameworkCore.Migrations;
using NCLims.Models.Enums;

namespace NCLims.Data.Migrations
{
    public partial class decimalformating : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DecimalFormatType",
                table: "Panel",
                nullable: false,
                defaultValue: DecimalFormatType.SignificantDigits);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DecimalFormatType",
                table: "Panel");
        }
    }
}
