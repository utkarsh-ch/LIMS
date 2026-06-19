using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class TestCategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PanelType",
                table: "Analyte");

            migrationBuilder.AddColumn<int>(
                name: "TestCategoryId",
                table: "Sample",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TestCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TestCategoryId",
                table: "AnalyteStateFileFormat",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TestCategoryId",
                table: "AnalyteLimit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TestCategoryId",
                table: "AnalyteCoAFormat",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TestCategory",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(maxLength: 50, nullable: false),
                    Description = table.Column<string>(maxLength: 250, nullable: true),
                    StateId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestCategory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestCategory_State_StateId",
                        column: x => x.StateId,
                        principalTable: "State",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Sample_TestCategoryId",
                table: "Sample",
                column: "TestCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_TestCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                column: "TestCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_TestCategoryId",
                table: "AnalyteStateFileFormat",
                column: "TestCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_TestCategoryId",
                table: "AnalyteLimit",
                column: "TestCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteCoAFormat_TestCategoryId",
                table: "AnalyteCoAFormat",
                column: "TestCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_TestCategory_StateId",
                table: "TestCategory",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_TestCategory_Name_StateId",
                table: "TestCategory",
                columns: new[] { "Name", "StateId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyteCoAFormat_TestCategory_TestCategoryId",
                table: "AnalyteCoAFormat",
                column: "TestCategoryId",
                principalTable: "TestCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyteLimit_TestCategory_TestCategoryId",
                table: "AnalyteLimit",
                column: "TestCategoryId",
                principalTable: "TestCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyteStateFileFormat_TestCategory_TestCategoryId",
                table: "AnalyteStateFileFormat",
                column: "TestCategoryId",
                principalTable: "TestCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InstrumentTypeAnalyteLoq_TestCategory_TestCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                column: "TestCategoryId",
                principalTable: "TestCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Sample_TestCategory_TestCategoryId",
                table: "Sample",
                column: "TestCategoryId",
                principalTable: "TestCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnalyteCoAFormat_TestCategory_TestCategoryId",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropForeignKey(
                name: "FK_AnalyteLimit_TestCategory_TestCategoryId",
                table: "AnalyteLimit");

            migrationBuilder.DropForeignKey(
                name: "FK_AnalyteStateFileFormat_TestCategory_TestCategoryId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropForeignKey(
                name: "FK_InstrumentTypeAnalyteLoq_TestCategory_TestCategoryId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropForeignKey(
                name: "FK_Sample_TestCategory_TestCategoryId",
                table: "Sample");

            migrationBuilder.DropTable(
                name: "TestCategory");

            migrationBuilder.DropIndex(
                name: "IX_Sample_TestCategoryId",
                table: "Sample");

            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_TestCategoryId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteStateFileFormat_TestCategoryId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteLimit_TestCategoryId",
                table: "AnalyteLimit");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteCoAFormat_TestCategoryId",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropColumn(
                name: "TestCategoryId",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "TestCategoryId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropColumn(
                name: "TestCategoryId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropColumn(
                name: "TestCategoryId",
                table: "AnalyteLimit");

            migrationBuilder.DropColumn(
                name: "TestCategoryId",
                table: "AnalyteCoAFormat");

            migrationBuilder.AddColumn<string>(
                name: "PanelType",
                table: "Analyte",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }
    }
}
