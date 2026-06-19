using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class AnalyticalBatchSopControlSamples : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AnalyticalBatchSopAnalyte",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnalyteId = table.Column<int>(type: "int", nullable: false),
                    Computed = table.Column<bool>(type: "bit", nullable: false),
                    ComputeAggregateAnalyte = table.Column<bool>(type: "bit", maxLength: 4096, nullable: false),
                    AnalyticalBatchSopId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnalyticalBatchSopAnalyte", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnalyticalBatchSopAnalyte_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyticalBatchSopAnalyte_BatchSop_AnalyticalBatchSopId",
                        column: x => x.AnalyticalBatchSopId,
                        principalTable: "BatchSop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AnalyticalBatchSopControlSample",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SopBatchPositionType = table.Column<int>(type: "int", nullable: false),
                    EveryNSamples = table.Column<int>(type: "int", nullable: false),
                    ControlSampleOrder = table.Column<int>(type: "int", nullable: false),
                    AnalyticalBatchSopId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnalyticalBatchSopControlSample", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnalyticalBatchSopControlSample_BatchSop_AnalyticalBatchSopId",
                        column: x => x.AnalyticalBatchSopId,
                        principalTable: "BatchSop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticalBatchSopAnalyte_AnalyteId_AnalyticalBatchSopId",
                table: "AnalyticalBatchSopAnalyte",
                columns: new[] { "AnalyteId", "AnalyticalBatchSopId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticalBatchSopAnalyte_AnalyticalBatchSopId",
                table: "AnalyticalBatchSopAnalyte",
                column: "AnalyticalBatchSopId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticalBatchSopControlSample_AnalyticalBatchSopId",
                table: "AnalyticalBatchSopControlSample",
                column: "AnalyticalBatchSopId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnalyticalBatchSopAnalyte");

            migrationBuilder.DropTable(
                name: "AnalyticalBatchSopControlSample");
        }
    }
}
