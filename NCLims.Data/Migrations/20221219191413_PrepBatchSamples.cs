using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class PrepBatchSamples : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ManifestSampleTypeId",
                table: "Sample",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ManifestSampleType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Slug = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    EffectiveOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManifestSampleType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ManifestSampleType_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reason",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    EffectiveOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValue: new DateTime(2020, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reason", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reason_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AssayRequest",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnalystId = table.Column<int>(type: "int", maxLength: 150, nullable: true),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Dilution = table.Column<double>(type: "float", nullable: true),
                    ExtractionVolumeMl = table.Column<double>(type: "float", nullable: true),
                    ManifestSampleTypeId = table.Column<int>(type: "int", nullable: false),
                    NeededBy = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NominalWeightG = table.Column<double>(type: "float", nullable: true),
                    NumberOfReplicates = table.Column<int>(type: "int", nullable: false),
                    ReasonId = table.Column<int>(type: "int", nullable: false),
                    Rush = table.Column<bool>(type: "bit", nullable: false),
                    SamplePanelId = table.Column<int>(type: "int", nullable: false),
                    PrepBatchId = table.Column<int>(type: "int", nullable: true),
                    PassFailComplete = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssayRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssayRequest_AspNetUsers_AnalystId",
                        column: x => x.AnalystId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AssayRequest_Batch_PrepBatchId",
                        column: x => x.PrepBatchId,
                        principalTable: "Batch",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AssayRequest_ManifestSampleType_ManifestSampleTypeId",
                        column: x => x.ManifestSampleTypeId,
                        principalTable: "ManifestSampleType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssayRequest_Reason_ReasonId",
                        column: x => x.ReasonId,
                        principalTable: "Reason",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssayRequest_SamplePanel_SamplePanelId",
                        column: x => x.SamplePanelId,
                        principalTable: "SamplePanel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrepBatchSample",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchSampleNr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RepNumber = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SampleWeightG = table.Column<double>(type: "float", nullable: true),
                    SampleWeightRequired = table.Column<bool>(type: "bit", nullable: false),
                    Dilution = table.Column<double>(type: "float", nullable: true),
                    ExtractionVolumeMl = table.Column<double>(type: "float", nullable: true),
                    InjectionVolumeUl = table.Column<double>(type: "float", nullable: true),
                    AliquotInfoRequired = table.Column<bool>(type: "bit", nullable: false),
                    Vessel = table.Column<int>(type: "int", nullable: true),
                    PanTareG = table.Column<double>(type: "float", nullable: true),
                    GrossWetWeightG = table.Column<double>(type: "float", nullable: true),
                    GrossDryWeightG = table.Column<double>(type: "float", nullable: true),
                    DryWeightG = table.Column<double>(type: "float", nullable: true),
                    PercentLossOnDrying = table.Column<double>(type: "float", nullable: true),
                    Rpd = table.Column<double>(type: "float", nullable: true),
                    PrepMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ExtractionSolution = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PrepBatchId = table.Column<int>(type: "int", nullable: false),
                    BatchPosition = table.Column<int>(type: "int", nullable: false),
                    AssayRequestId = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    disc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrepBatchSopControlSampleId = table.Column<int>(type: "int", nullable: true),
                    SampleId = table.Column<int>(type: "int", nullable: true),
                    GetSetAssayRequestId = table.Column<int>(type: "int", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrepBatchSample", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrepBatchSample_AssayRequest_AssayRequestId",
                        column: x => x.AssayRequestId,
                        principalTable: "AssayRequest",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PrepBatchSample_Batch_PrepBatchId",
                        column: x => x.PrepBatchId,
                        principalTable: "Batch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrepBatchSample_PrepBatchSopControlSample_PrepBatchSopControlSampleId",
                        column: x => x.PrepBatchSopControlSampleId,
                        principalTable: "PrepBatchSopControlSample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrepBatchSample_Sample_SampleId",
                        column: x => x.SampleId,
                        principalTable: "Sample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Sample_ManifestSampleTypeId",
                table: "Sample",
                column: "ManifestSampleTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AssayRequest_AnalystId",
                table: "AssayRequest",
                column: "AnalystId");

            migrationBuilder.CreateIndex(
                name: "IX_AssayRequest_ManifestSampleTypeId",
                table: "AssayRequest",
                column: "ManifestSampleTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AssayRequest_PrepBatchId",
                table: "AssayRequest",
                column: "PrepBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_AssayRequest_ReasonId",
                table: "AssayRequest",
                column: "ReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_AssayRequest_SamplePanelId",
                table: "AssayRequest",
                column: "SamplePanelId");

            migrationBuilder.CreateIndex(
                name: "IX_ManifestSampleType_LabId",
                table: "ManifestSampleType",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_PrepBatchSample_AssayRequestId",
                table: "PrepBatchSample",
                column: "AssayRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_PrepBatchSample_PrepBatchId",
                table: "PrepBatchSample",
                column: "PrepBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_PrepBatchSample_PrepBatchSopControlSampleId",
                table: "PrepBatchSample",
                column: "PrepBatchSopControlSampleId");

            migrationBuilder.CreateIndex(
                name: "IX_PrepBatchSample_SampleId",
                table: "PrepBatchSample",
                column: "SampleId");

            migrationBuilder.CreateIndex(
                name: "IX_Reason_LabId_Name",
                table: "Reason",
                columns: new[] { "LabId", "Name" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Sample_ManifestSampleType_ManifestSampleTypeId",
                table: "Sample",
                column: "ManifestSampleTypeId",
                principalTable: "ManifestSampleType",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sample_ManifestSampleType_ManifestSampleTypeId",
                table: "Sample");

            migrationBuilder.DropTable(
                name: "PrepBatchSample");

            migrationBuilder.DropTable(
                name: "AssayRequest");

            migrationBuilder.DropTable(
                name: "ManifestSampleType");

            migrationBuilder.DropTable(
                name: "Reason");

            migrationBuilder.DropIndex(
                name: "IX_Sample_ManifestSampleTypeId",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "ManifestSampleTypeId",
                table: "Sample");
        }
    }
}
