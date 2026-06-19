using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class Batches : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Batch",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LabBatchId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    StartedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ApplicationUserId = table.Column<int>(type: "int", nullable: false),
                    AnalystNotes = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    disc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AnalyticalBatchSopId = table.Column<int>(type: "int", nullable: true),
                    AnalyticalBatchState = table.Column<int>(type: "int", nullable: true),
                    BatchSopId = table.Column<int>(type: "int", nullable: true),
                    PrepBatchState = table.Column<int>(type: "int", nullable: true),
                    AnalyticalBatchId = table.Column<int>(type: "int", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Batch", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Batch_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Batch_Batch_AnalyticalBatchId",
                        column: x => x.AnalyticalBatchId,
                        principalTable: "Batch",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Batch_BatchSop_AnalyticalBatchSopId",
                        column: x => x.AnalyticalBatchSopId,
                        principalTable: "BatchSop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Batch_BatchSop_BatchSopId",
                        column: x => x.BatchSopId,
                        principalTable: "BatchSop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Batch_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Batch_AnalyticalBatchId",
                table: "Batch",
                column: "AnalyticalBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_Batch_AnalyticalBatchSopId",
                table: "Batch",
                column: "AnalyticalBatchSopId");

            migrationBuilder.CreateIndex(
                name: "IX_Batch_ApplicationUserId",
                table: "Batch",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Batch_BatchSopId",
                table: "Batch",
                column: "BatchSopId");

            migrationBuilder.CreateIndex(
                name: "IX_Batch_LabBatchId_LabId",
                table: "Batch",
                columns: new[] { "LabBatchId", "LabId" },
                unique: true,
                filter: "[LabBatchId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Batch_LabId",
                table: "Batch",
                column: "LabId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Batch");
        }
    }
}
