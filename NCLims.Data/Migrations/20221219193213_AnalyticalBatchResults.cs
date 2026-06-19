using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class AnalyticalBatchResults : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "AnalyticalBatchSample",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "AnalyticalBatchSample",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "AnalyticalBatchSample",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<byte[]>(
                name: "Rowversion",
                table: "AnalyticalBatchSample",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SampleAnalyteAggregateResult",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnalyticalBatchSopAnalyteId = table.Column<int>(type: "int", nullable: false),
                    AnalyticalBatchId = table.Column<int>(type: "int", nullable: false),
                    AverageResult = table.Column<double>(type: "float", nullable: true),
                    ContainerResult = table.Column<double>(type: "float", nullable: true),
                    ServiceResult = table.Column<double>(type: "float", nullable: true),
                    LLoq = table.Column<double>(type: "float", nullable: true),
                    ULoq = table.Column<double>(type: "float", nullable: true),
                    StdDev = table.Column<double>(type: "float", nullable: true),
                    Rsd = table.Column<double>(type: "float", nullable: true),
                    Rpd = table.Column<double>(type: "float", nullable: true),
                    ActionLimit = table.Column<double>(type: "float", nullable: true),
                    ServingLimitMg = table.Column<double>(type: "float", nullable: true),
                    ContainerLimitMg = table.Column<double>(type: "float", nullable: true),
                    BelowLLoq = table.Column<bool>(type: "bit", nullable: true),
                    ExceedsULoq = table.Column<bool>(type: "bit", nullable: true),
                    Failed = table.Column<bool>(type: "bit", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    disc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AnalyticalBatchSopControlSampleId = table.Column<int>(type: "int", nullable: true),
                    ManifestSampleAnalyteAggregateResult_AssayRequestId = table.Column<int>(type: "int", nullable: true),
                    PrepControlSampleAnalyteAggregateResult_PrepBatchSopControlSampleId = table.Column<int>(type: "int", nullable: true),
                    AssayRequestId = table.Column<int>(type: "int", nullable: true),
                    PrepBatchSopControlSampleId = table.Column<int>(type: "int", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SampleAnalyteAggregateResult", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SampleAnalyteAggregateResult_AnalyticalBatchSopAnalyte_AnalyticalBatchSopAnalyteId",
                        column: x => x.AnalyticalBatchSopAnalyteId,
                        principalTable: "AnalyticalBatchSopAnalyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleAnalyteAggregateResult_AnalyticalBatchSopControlSample_AnalyticalBatchSopControlSampleId",
                        column: x => x.AnalyticalBatchSopControlSampleId,
                        principalTable: "AnalyticalBatchSopControlSample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleAnalyteAggregateResult_AssayRequest_AssayRequestId",
                        column: x => x.AssayRequestId,
                        principalTable: "AssayRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleAnalyteAggregateResult_AssayRequest_ManifestSampleAnalyteAggregateResult_AssayRequestId",
                        column: x => x.ManifestSampleAnalyteAggregateResult_AssayRequestId,
                        principalTable: "AssayRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleAnalyteAggregateResult_Batch_AnalyticalBatchId",
                        column: x => x.AnalyticalBatchId,
                        principalTable: "Batch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleAnalyteAggregateResult_PrepBatchSopControlSample_PrepBatchSopControlSampleId",
                        column: x => x.PrepBatchSopControlSampleId,
                        principalTable: "PrepBatchSopControlSample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleAnalyteAggregateResult_PrepBatchSopControlSample_PrepControlSampleAnalyteAggregateResult_PrepBatchSopControlSampleId",
                        column: x => x.PrepControlSampleAnalyteAggregateResult_PrepBatchSopControlSampleId,
                        principalTable: "PrepBatchSopControlSample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AnalyticalBatchSampleAnalyteResult",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnalyticalBatchSopAnalyteId = table.Column<int>(type: "int", nullable: false),
                    AnalyticalBatchSampleId = table.Column<int>(type: "int", nullable: false),
                    MeasuredResult = table.Column<double>(type: "float", nullable: true),
                    InstrumentLLoq = table.Column<double>(type: "float", nullable: true),
                    InstrumentULoq = table.Column<double>(type: "float", nullable: true),
                    Concentration = table.Column<double>(type: "float", nullable: true),
                    ServingConcentration = table.Column<double>(type: "float", nullable: true),
                    ContainerConcentration = table.Column<double>(type: "float", nullable: true),
                    LLoq = table.Column<double>(type: "float", nullable: true),
                    ULoq = table.Column<double>(type: "float", nullable: true),
                    BelowLLoq = table.Column<bool>(type: "bit", nullable: true),
                    AboveULoq = table.Column<bool>(type: "bit", nullable: true),
                    SampleAnalyteAggregateResultId = table.Column<int>(type: "int", nullable: true),
                    GetSetAssayRequestId = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnalyticalBatchSampleAnalyteResult", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnalyticalBatchSampleAnalyteResult_AnalyticalBatchSample_AnalyticalBatchSampleId",
                        column: x => x.AnalyticalBatchSampleId,
                        principalTable: "AnalyticalBatchSample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyticalBatchSampleAnalyteResult_AnalyticalBatchSopAnalyte_AnalyticalBatchSopAnalyteId",
                        column: x => x.AnalyticalBatchSopAnalyteId,
                        principalTable: "AnalyticalBatchSopAnalyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyticalBatchSampleAnalyteResult_SampleAnalyteAggregateResult_SampleAnalyteAggregateResultId",
                        column: x => x.SampleAnalyteAggregateResultId,
                        principalTable: "SampleAnalyteAggregateResult",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticalBatchSampleAnalyteResult_AnalyticalBatchSampleId",
                table: "AnalyticalBatchSampleAnalyteResult",
                column: "AnalyticalBatchSampleId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticalBatchSampleAnalyteResult_AnalyticalBatchSopAnalyteId",
                table: "AnalyticalBatchSampleAnalyteResult",
                column: "AnalyticalBatchSopAnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticalBatchSampleAnalyteResult_SampleAnalyteAggregateResultId",
                table: "AnalyticalBatchSampleAnalyteResult",
                column: "SampleAnalyteAggregateResultId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleAnalyteAggregateResult_AnalyticalBatchId",
                table: "SampleAnalyteAggregateResult",
                column: "AnalyticalBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleAnalyteAggregateResult_AnalyticalBatchSopAnalyteId",
                table: "SampleAnalyteAggregateResult",
                column: "AnalyticalBatchSopAnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleAnalyteAggregateResult_AnalyticalBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult",
                column: "AnalyticalBatchSopControlSampleId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleAnalyteAggregateResult_AssayRequestId",
                table: "SampleAnalyteAggregateResult",
                column: "AssayRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleAnalyteAggregateResult_ManifestSampleAnalyteAggregateResult_AssayRequestId",
                table: "SampleAnalyteAggregateResult",
                column: "ManifestSampleAnalyteAggregateResult_AssayRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleAnalyteAggregateResult_PrepBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult",
                column: "PrepBatchSopControlSampleId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleAnalyteAggregateResult_PrepControlSampleAnalyteAggregateResult_PrepBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult",
                column: "PrepControlSampleAnalyteAggregateResult_PrepBatchSopControlSampleId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnalyticalBatchSampleAnalyteResult");

            migrationBuilder.DropTable(
                name: "SampleAnalyteAggregateResult");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "AnalyticalBatchSample");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "AnalyticalBatchSample");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "AnalyticalBatchSample");

            migrationBuilder.DropColumn(
                name: "Rowversion",
                table: "AnalyticalBatchSample");
        }
    }
}
