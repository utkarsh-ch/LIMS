using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class batchanalyst : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SamplePanel_PanelBatch_PanelBatchId",
                table: "SamplePanel");

            migrationBuilder.DropTable(
                name: "PanelBatch");

            migrationBuilder.DropIndex(
                name: "IX_SamplePanel_PanelBatchId",
                table: "SamplePanel");

            migrationBuilder.DropColumn(
                name: "PanelBatchId",
                table: "SamplePanel");

            migrationBuilder.AddColumn<int>(
                name: "AnalystBatchId",
                table: "SamplePanel",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AnalystBatch",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    BatchedOn = table.Column<DateTime>(nullable: false),
                    AnalystId = table.Column<int>(nullable: true),
                    LabId = table.Column<int>(nullable: false),
                    InstrumentTypeId = table.Column<int>(nullable: false),
                    BatchStatus = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnalystBatch", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnalystBatch_AspNetUsers_AnalystId",
                        column: x => x.AnalystId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalystBatch_InstrumentType_InstrumentTypeId",
                        column: x => x.InstrumentTypeId,
                        principalTable: "InstrumentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalystBatch_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BatchSamplePanel",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    AnalystBatchId = table.Column<int>(nullable: false),
                    SamplePanelId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BatchSamplePanel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BatchSamplePanel_AnalystBatch_AnalystBatchId",
                        column: x => x.AnalystBatchId,
                        principalTable: "AnalystBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BatchSamplePanel_SamplePanel_SamplePanelId",
                        column: x => x.SamplePanelId,
                        principalTable: "SamplePanel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanel_AnalystBatchId",
                table: "SamplePanel",
                column: "AnalystBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalystBatch_AnalystId",
                table: "AnalystBatch",
                column: "AnalystId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalystBatch_InstrumentTypeId",
                table: "AnalystBatch",
                column: "InstrumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalystBatch_LabId",
                table: "AnalystBatch",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchSamplePanel_AnalystBatchId",
                table: "BatchSamplePanel",
                column: "AnalystBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchSamplePanel_SamplePanelId",
                table: "BatchSamplePanel",
                column: "SamplePanelId");

            migrationBuilder.AddForeignKey(
                name: "FK_SamplePanel_AnalystBatch_AnalystBatchId",
                table: "SamplePanel",
                column: "AnalystBatchId",
                principalTable: "AnalystBatch",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SamplePanel_AnalystBatch_AnalystBatchId",
                table: "SamplePanel");

            migrationBuilder.DropTable(
                name: "BatchSamplePanel");

            migrationBuilder.DropTable(
                name: "AnalystBatch");

            migrationBuilder.DropIndex(
                name: "IX_SamplePanel_AnalystBatchId",
                table: "SamplePanel");

            migrationBuilder.DropColumn(
                name: "AnalystBatchId",
                table: "SamplePanel");

            migrationBuilder.AddColumn<int>(
                name: "PanelBatchId",
                table: "SamplePanel",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PanelBatch",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Analyst = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BatchState = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PanelBatch", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanel_PanelBatchId",
                table: "SamplePanel",
                column: "PanelBatchId");

            migrationBuilder.AddForeignKey(
                name: "FK_SamplePanel_PanelBatch_PanelBatchId",
                table: "SamplePanel",
                column: "PanelBatchId",
                principalTable: "PanelBatch",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
