using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class FileParsingFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FileParser",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Version = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FileType = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    FieldDelimiter = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    SampleMultiplicity = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    InstrumentTypeId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileParser", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FileParser_InstrumentType_InstrumentTypeId",
                        column: x => x.InstrumentTypeId,
                        principalTable: "InstrumentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FileParserField",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FieldName = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Required = table.Column<bool>(type: "bit", nullable: false),
                    FileVersionSignal = table.Column<bool>(type: "bit", nullable: false),
                    BindingProperty = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Minimum = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Maximum = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DefaultValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UseDefaultIfNoParse = table.Column<bool>(type: "bit", nullable: false),
                    RegexFormat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DataFileLevel = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    FileParserId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    disc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SectionOrTableName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ColumnIndex = table.Column<int>(type: "int", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileParserField", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FileParserField_FileParser_FileParserId",
                        column: x => x.FileParserId,
                        principalTable: "FileParser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FileParser_InstrumentTypeId_Version",
                table: "FileParser",
                columns: new[] { "InstrumentTypeId", "Version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FileParserField_FileParserId_FieldName",
                table: "FileParserField",
                columns: new[] { "FileParserId", "FieldName" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FileParserField");

            migrationBuilder.DropTable(
                name: "FileParser");
        }
    }
}
