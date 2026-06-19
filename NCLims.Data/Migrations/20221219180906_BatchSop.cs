using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class BatchSop : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BatchSop",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Sop = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Version = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false, defaultValue: "1.0.0"),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    disc = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    InstrumentTypeId = table.Column<int>(type: "int", nullable: true),
                    SuppressLoqsForComputedAnalytes = table.Column<bool>(type: "bit", nullable: true),
                    RequiresMoistureCorrection = table.Column<bool>(type: "bit", nullable: true),
                    RequiresServingAndContainerResults = table.Column<bool>(type: "bit", nullable: true),
                    ReportPercentType = table.Column<int>(type: "int", nullable: true),
                    ConcentrationScaleFactor = table.Column<double>(type: "float", nullable: true),
                    PercentScaleFactor = table.Column<double>(type: "float", nullable: true),
                    AnalysisMethodType = table.Column<string>(type: "nvarchar(24)", nullable: true),
                    AggregateRollupMethodType = table.Column<string>(type: "nvarchar(24)", nullable: true),
                    LLoqComparisonType = table.Column<string>(type: "nvarchar(24)", nullable: true),
                    ULoqComparisonType = table.Column<string>(type: "nvarchar(24)", nullable: true),
                    ActionLimitComparisonType = table.Column<string>(type: "nvarchar(24)", nullable: true),
                    RollupRsd = table.Column<bool>(type: "bit", nullable: true),
                    SignificantDigits = table.Column<int>(type: "int", nullable: true),
                    DecimalFormatType = table.Column<int>(type: "int", maxLength: 50, nullable: true),
                    AllowPartialAnalyteResults = table.Column<bool>(type: "bit", nullable: true),
                    MaxSamplesPerBatch = table.Column<int>(type: "int", nullable: true),
                    DefaultDilution = table.Column<double>(type: "float", nullable: true),
                    DefaultExtractionVolumeMl = table.Column<double>(type: "float", nullable: true),
                    DefaultInjectionVolumeUl = table.Column<double>(type: "float", nullable: true),
                    MaxWeightG = table.Column<double>(type: "float", nullable: true),
                    MinWeightG = table.Column<double>(type: "float", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BatchSop", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BatchSop_InstrumentType_InstrumentTypeId",
                        column: x => x.InstrumentTypeId,
                        principalTable: "InstrumentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BatchSop_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BatchSop_InstrumentTypeId",
                table: "BatchSop",
                column: "InstrumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchSop_LabId",
                table: "BatchSop",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchSop_Sop_Version_LabId_disc",
                table: "BatchSop",
                columns: new[] { "Sop", "Version", "LabId", "disc" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BatchSop");
        }
    }
}
