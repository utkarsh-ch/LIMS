using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class ResultsRegression3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MetrcCsvLine",
                schema: "test",
                table: "RegressionSamplePanelMetrcCsv");

            migrationBuilder.AlterColumn<int>(
                name: "RegressionSamplePanelId",
                schema: "test",
                table: "RegressionSamplePanelMetrcCsv",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "ArchivedCsvFile",
                schema: "test",
                table: "RegressionSamplePanelMetrcCsv",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SampleId",
                schema: "test",
                table: "RegressionSamplePanelMetrcCsv",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "RegressionSamplePanelBlackWhiteList",
                schema: "test",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    LabSlug = table.Column<string>(nullable: true),
                    SamplePanelId = table.Column<int>(nullable: false),
                    Exclude = table.Column<bool>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegressionSamplePanelBlackWhiteList", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RegressionSamplePanelBlackWhiteList_SamplePanelId",
                schema: "test",
                table: "RegressionSamplePanelBlackWhiteList",
                column: "SamplePanelId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RegressionSamplePanelBlackWhiteList",
                schema: "test");

            migrationBuilder.DropColumn(
                name: "ArchivedCsvFile",
                schema: "test",
                table: "RegressionSamplePanelMetrcCsv");

            migrationBuilder.DropColumn(
                name: "SampleId",
                schema: "test",
                table: "RegressionSamplePanelMetrcCsv");

            migrationBuilder.AlterColumn<int>(
                name: "RegressionSamplePanelId",
                schema: "test",
                table: "RegressionSamplePanelMetrcCsv",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MetrcCsvLine",
                schema: "test",
                table: "RegressionSamplePanelMetrcCsv",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
