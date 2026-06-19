using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class AnalyticalBatchSamples1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AnalyticalBatchSample",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SampleOrder = table.Column<int>(type: "int", nullable: false),
                    RepNumber = table.Column<int>(type: "int", nullable: false),
                    AnalyticalBatchId = table.Column<int>(type: "int", nullable: false),
                    AnalyzedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Excluded = table.Column<bool>(type: "bit", nullable: false),
                    disc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AnalyticalBatchSopControlSampleId = table.Column<int>(type: "int", nullable: true),
                    PrepBatchSampleId = table.Column<int>(type: "int", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnalyticalBatchSample", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnalyticalBatchSample_AnalyticalBatchSopControlSample_AnalyticalBatchSopControlSampleId",
                        column: x => x.AnalyticalBatchSopControlSampleId,
                        principalTable: "AnalyticalBatchSopControlSample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyticalBatchSample_Batch_AnalyticalBatchId",
                        column: x => x.AnalyticalBatchId,
                        principalTable: "Batch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyticalBatchSample_PrepBatchSample_PrepBatchSampleId",
                        column: x => x.PrepBatchSampleId,
                        principalTable: "PrepBatchSample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticalBatchSample_AnalyticalBatchId",
                table: "AnalyticalBatchSample",
                column: "AnalyticalBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticalBatchSample_AnalyticalBatchSopControlSampleId",
                table: "AnalyticalBatchSample",
                column: "AnalyticalBatchSopControlSampleId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticalBatchSample_PrepBatchSampleId",
                table: "AnalyticalBatchSample",
                column: "PrepBatchSampleId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnalyticalBatchSample");
        }
    }
}
