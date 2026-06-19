using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class FileParserFields1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_FileParserField_FileParserId_FieldName",
                table: "FileParserField");

            migrationBuilder.AlterColumn<string>(
                name: "SectionOrTableName",
                table: "FileParserField",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FileParserField_FileParserId_FieldName_SectionOrTableName",
                table: "FileParserField",
                columns: new[] { "FileParserId", "FieldName", "SectionOrTableName" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_FileParserField_FileParserId_FieldName_SectionOrTableName",
                table: "FileParserField");

            migrationBuilder.AlterColumn<string>(
                name: "SectionOrTableName",
                table: "FileParserField",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FileParserField_FileParserId_FieldName",
                table: "FileParserField",
                columns: new[] { "FileParserId", "FieldName" },
                unique: true);
        }
    }
}
