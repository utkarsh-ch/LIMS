using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class sampleandbatch : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropIndex(
                name: "IX_Sample_SampleNr",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "AnalystBatchId",
                table: "SamplePanel");

            migrationBuilder.DropColumn(
                name: "SampleNr",
                table: "Sample");

            migrationBuilder.AddColumn<int>(
                name: "LabBatchId",
                table: "SamplePanel",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "SamplePanel",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LabId",
                table: "Sample",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LabSampleNr",
                table: "Sample",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LabId",
                table: "Manifest",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LabManifestNr",
                table: "Manifest",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "LabBatch",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    BatchedOn = table.Column<DateTime>(nullable: false),
                    LabBatchNr = table.Column<int>(nullable: false),
                    AnalystId = table.Column<int>(nullable: true),
                    LabId = table.Column<int>(nullable: false),
                    InstrumentTypeId = table.Column<int>(nullable: false),
                    BatchStatus = table.Column<int>(nullable: false),
                    BatchType = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabBatch", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabBatch_AspNetUsers_AnalystId",
                        column: x => x.AnalystId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabBatch_InstrumentType_InstrumentTypeId",
                        column: x => x.InstrumentTypeId,
                        principalTable: "InstrumentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabBatch_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LabBatchSamplePanel",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    LabBatchId = table.Column<int>(nullable: false),
                    SamplePanelId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabBatchSamplePanel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabBatchSamplePanel_LabBatch_LabBatchId",
                        column: x => x.LabBatchId,
                        principalTable: "LabBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabBatchSamplePanel_SamplePanel_SamplePanelId",
                        column: x => x.SamplePanelId,
                        principalTable: "SamplePanel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanel_LabBatchId",
                table: "SamplePanel",
                column: "LabBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_Sample_LabId",
                table: "Sample",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_Sample_LabSampleNr_LabId",
                table: "Sample",
                columns: new[] { "LabSampleNr", "LabId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Manifest_LabId_LabManifestNr",
                table: "Manifest",
                columns: new[] { "LabId", "LabManifestNr" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabBatch_AnalystId",
                table: "LabBatch",
                column: "AnalystId");

            migrationBuilder.CreateIndex(
                name: "IX_LabBatch_InstrumentTypeId",
                table: "LabBatch",
                column: "InstrumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_LabBatch_LabId_LabBatchNr_BatchType",
                table: "LabBatch",
                columns: new[] { "LabId", "LabBatchNr", "BatchType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabBatchSamplePanel_SamplePanelId",
                table: "LabBatchSamplePanel",
                column: "SamplePanelId");

            migrationBuilder.CreateIndex(
                name: "IX_LabBatchSamplePanel_LabBatchId_SamplePanelId",
                table: "LabBatchSamplePanel",
                columns: new[] { "LabBatchId", "SamplePanelId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Manifest_Lab_LabId",
                table: "Manifest",
                column: "LabId",
                principalTable: "Lab",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Sample_Lab_LabId",
                table: "Sample",
                column: "LabId",
                principalTable: "Lab",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SamplePanel_LabBatch_LabBatchId",
                table: "SamplePanel",
                column: "LabBatchId",
                principalTable: "LabBatch",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Manifest_Lab_LabId",
                table: "Manifest");

            migrationBuilder.DropForeignKey(
                name: "FK_Sample_Lab_LabId",
                table: "Sample");

            migrationBuilder.DropForeignKey(
                name: "FK_SamplePanel_LabBatch_LabBatchId",
                table: "SamplePanel");

            migrationBuilder.DropTable(
                name: "LabBatchSamplePanel");

            migrationBuilder.DropTable(
                name: "LabBatch");

            migrationBuilder.DropIndex(
                name: "IX_SamplePanel_LabBatchId",
                table: "SamplePanel");

            migrationBuilder.DropIndex(
                name: "IX_Sample_LabId",
                table: "Sample");

            migrationBuilder.DropIndex(
                name: "IX_Sample_LabSampleNr_LabId",
                table: "Sample");

            migrationBuilder.DropIndex(
                name: "IX_Manifest_LabId_LabManifestNr",
                table: "Manifest");

            migrationBuilder.DropColumn(
                name: "LabBatchId",
                table: "SamplePanel");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "SamplePanel");

            migrationBuilder.DropColumn(
                name: "LabId",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "LabSampleNr",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "LabId",
                table: "Manifest");

            migrationBuilder.DropColumn(
                name: "LabManifestNr",
                table: "Manifest");

            migrationBuilder.AddColumn<int>(
                name: "AnalystBatchId",
                table: "SamplePanel",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SampleNr",
                table: "Sample",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AnalystBatch",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    AnalystId = table.Column<int>(type: "int", nullable: true),
                    BatchStatus = table.Column<int>(type: "int", nullable: false),
                    BatchedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    InstrumentTypeId = table.Column<int>(type: "int", nullable: false),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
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
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    AnalystBatchId = table.Column<int>(type: "int", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    SamplePanelId = table.Column<int>(type: "int", nullable: false)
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
                name: "IX_Sample_SampleNr",
                table: "Sample",
                column: "SampleNr",
                unique: true,
                filter: "[SampleNr] IS NOT NULL");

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
    }
}
