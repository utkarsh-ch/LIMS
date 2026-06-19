using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class AddSuperscrptToCoaTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "CoaName",
                table: "AnalyteCoAFormat",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Superscript",
                table: "AnalyteCoAFormat",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Superscript",
                table: "AnalyteCoAFormat");

            migrationBuilder.AlterColumn<string>(
                name: "CoaName",
                table: "AnalyteCoAFormat",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150,
                oldNullable: true);
        }
    }
}
