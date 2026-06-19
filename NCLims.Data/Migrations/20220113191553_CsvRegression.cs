using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class CsvRegression : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RegressionSamplePanelMetrcCsv",
                schema: "test");

            migrationBuilder.AddColumn<int>(
                name: "SampleId",
                schema: "test",
                table: "RegressionSamplePanel",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "RegressionSample",
                schema: "test",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    SampleId = table.Column<int>(nullable: false),
                    ReAnalyze = table.Column<bool>(nullable: false),
                    ReCompare = table.Column<bool>(nullable: false),
                    ReArchive = table.Column<bool>(nullable: false),
                    Fault = table.Column<bool>(nullable: false),
                    Exception = table.Column<string>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegressionSample", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RegressionSampleMetrcCsv",
                schema: "test",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    RegressionSampleId = table.Column<int>(nullable: false),
                    ArchivedCsvFile = table.Column<string>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegressionSampleMetrcCsv", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegressionSampleMetrcCsv_RegressionSample_RegressionSampleId",
                        column: x => x.RegressionSampleId,
                        principalSchema: "test",
                        principalTable: "RegressionSample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegressionSampleMetrcCsvLineFailure",
                schema: "test",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    RegressionSampleMetrcCsvId = table.Column<int>(nullable: false),
                    ArchivedLine = table.Column<string>(nullable: true),
                    LiveLine = table.Column<string>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegressionSampleMetrcCsvLineFailure", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegressionSampleMetrcCsvLineFailure_RegressionSampleMetrcCsv_RegressionSampleMetrcCsvId",
                        column: x => x.RegressionSampleMetrcCsvId,
                        principalSchema: "test",
                        principalTable: "RegressionSampleMetrcCsv",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RegressionSample_SampleId",
                schema: "test",
                table: "RegressionSample",
                column: "SampleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegressionSampleMetrcCsv_RegressionSampleId",
                schema: "test",
                table: "RegressionSampleMetrcCsv",
                column: "RegressionSampleId");

            migrationBuilder.CreateIndex(
                name: "IX_RegressionSampleMetrcCsvLineFailure_RegressionSampleMetrcCsvId",
                schema: "test",
                table: "RegressionSampleMetrcCsvLineFailure",
                column: "RegressionSampleMetrcCsvId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RegressionSampleMetrcCsvLineFailure",
                schema: "test");

            migrationBuilder.DropTable(
                name: "RegressionSampleMetrcCsv",
                schema: "test");

            migrationBuilder.DropTable(
                name: "RegressionSample",
                schema: "test");

            migrationBuilder.DropColumn(
                name: "SampleId",
                schema: "test",
                table: "RegressionSamplePanel");

            migrationBuilder.CreateTable(
                name: "RegressionSamplePanelMetrcCsv",
                schema: "test",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    ArchivedCsvFile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    RegressionSamplePanelId = table.Column<int>(type: "int", nullable: true),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    SampleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegressionSamplePanelMetrcCsv", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegressionSamplePanelMetrcCsv_RegressionSamplePanel_RegressionSamplePanelId",
                        column: x => x.RegressionSamplePanelId,
                        principalSchema: "test",
                        principalTable: "RegressionSamplePanel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RegressionSamplePanelMetrcCsv_RegressionSamplePanelId",
                schema: "test",
                table: "RegressionSamplePanelMetrcCsv",
                column: "RegressionSamplePanelId");
        }
    }
}
