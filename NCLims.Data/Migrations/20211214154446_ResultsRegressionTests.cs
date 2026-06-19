using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class ResultsRegressionTests : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "test");

            migrationBuilder.CreateTable(
                name: "RegressionSamplePanel",
                schema: "test",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    SamplePanelId = table.Column<int>(nullable: false),
                    ReAnalyze = table.Column<bool>(nullable: false),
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
                    table.PrimaryKey("PK_RegressionSamplePanel", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RegressionSamplePanelAnalyte",
                schema: "test",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    SamplePanelAnalyteId = table.Column<int>(nullable: false),
                    AnalyteId = table.Column<int>(nullable: false),
                    InstrumentTypeId = table.Column<int>(nullable: true),
                    Computed = table.Column<bool>(nullable: false),
                    AverageResult = table.Column<double>(nullable: true),
                    ContainerResult = table.Column<double>(nullable: true),
                    ServingResult = table.Column<double>(nullable: true),
                    AveragePc = table.Column<double>(nullable: true),
                    Loq = table.Column<double>(nullable: true),
                    LoqPc = table.Column<double>(nullable: true),
                    Stdev = table.Column<double>(nullable: true),
                    Rsd = table.Column<double>(nullable: true),
                    Rpd = table.Column<double>(nullable: true),
                    Limit = table.Column<double>(nullable: true),
                    ServingLimitMg = table.Column<double>(nullable: true),
                    ContainerLimitMg = table.Column<double>(nullable: true),
                    Failed = table.Column<bool>(nullable: true),
                    ManualPresence = table.Column<bool>(nullable: true),
                    ManualCount = table.Column<int>(nullable: true),
                    ManualResult = table.Column<double>(nullable: true),
                    PanWeight = table.Column<double>(nullable: true),
                    GrossWetWeight = table.Column<double>(nullable: true),
                    GrossDryWeight = table.Column<double>(nullable: true),
                    Detected = table.Column<bool>(nullable: true),
                    Processed = table.Column<bool>(nullable: false),
                    RegressionSamplePanelId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegressionSamplePanelAnalyte", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegressionSamplePanelAnalyte_RegressionSamplePanel_RegressionSamplePanelId",
                        column: x => x.RegressionSamplePanelId,
                        principalSchema: "test",
                        principalTable: "RegressionSamplePanel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegressionSamplePanelMetrcCsv",
                schema: "test",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    MetrcCsvLine = table.Column<string>(nullable: true),
                    RegressionSamplePanelId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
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

            migrationBuilder.CreateTable(
                name: "RegressionSamplePanelAnalytePropertyFailure",
                schema: "test",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    PropertyName = table.Column<string>(maxLength: 150, nullable: true),
                    LiveValue = table.Column<string>(maxLength: 150, nullable: true),
                    ArchivedValue = table.Column<string>(maxLength: 150, nullable: true),
                    RegressionSamplePanelAnalyteId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegressionSamplePanelAnalytePropertyFailure", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegressionSamplePanelAnalytePropertyFailure_RegressionSamplePanelAnalyte_RegressionSamplePanelAnalyteId",
                        column: x => x.RegressionSamplePanelAnalyteId,
                        principalSchema: "test",
                        principalTable: "RegressionSamplePanelAnalyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RegressionSamplePanel_SamplePanelId",
                schema: "test",
                table: "RegressionSamplePanel",
                column: "SamplePanelId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegressionSamplePanelAnalyte_RegressionSamplePanelId",
                schema: "test",
                table: "RegressionSamplePanelAnalyte",
                column: "RegressionSamplePanelId");

            migrationBuilder.CreateIndex(
                name: "IX_RegressionSamplePanelAnalyte_SamplePanelAnalyteId",
                schema: "test",
                table: "RegressionSamplePanelAnalyte",
                column: "SamplePanelAnalyteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegressionSamplePanelAnalytePropertyFailure_RegressionSamplePanelAnalyteId_PropertyName",
                schema: "test",
                table: "RegressionSamplePanelAnalytePropertyFailure",
                columns: new[] { "RegressionSamplePanelAnalyteId", "PropertyName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegressionSamplePanelMetrcCsv_RegressionSamplePanelId",
                schema: "test",
                table: "RegressionSamplePanelMetrcCsv",
                column: "RegressionSamplePanelId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RegressionSamplePanelAnalytePropertyFailure",
                schema: "test");

            migrationBuilder.DropTable(
                name: "RegressionSamplePanelMetrcCsv",
                schema: "test");

            migrationBuilder.DropTable(
                name: "RegressionSamplePanelAnalyte",
                schema: "test");

            migrationBuilder.DropTable(
                name: "RegressionSamplePanel",
                schema: "test");
        }
    }
}
