using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class InstrumentFile : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InstrumentFile",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicationName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicationVersion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicationOutputOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApplicationOutputFilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InstrumentName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InstrumentFileGeneratedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InstrumentFileGeneratedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InstrumentFileModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InstrumentFileModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OperatorName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AnalystName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AcquiredOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ImportedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FileStorageId = table.Column<int>(type: "int", nullable: true),
                    InstrumentId = table.Column<int>(type: "int", nullable: false),
                    ApplicationUserId = table.Column<int>(type: "int", nullable: false),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstrumentFile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstrumentFile_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstrumentFile_FileStorage_FileStorageId",
                        column: x => x.FileStorageId,
                        principalTable: "FileStorage",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InstrumentFile_Instrument_InstrumentId",
                        column: x => x.InstrumentId,
                        principalTable: "Instrument",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstrumentFile_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InstrumentSample",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RawSampleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LabSampleNr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PrepBatchNr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AssayRequestNr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReplicateNumber = table.Column<int>(type: "int", nullable: false),
                    Rack = table.Column<int>(type: "int", nullable: true),
                    Vial = table.Column<int>(type: "int", nullable: true),
                    DetectorName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DetectorId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InstrumentFileId = table.Column<int>(type: "int", nullable: false),
                    PrepBatchId = table.Column<int>(type: "int", nullable: false),
                    AssayRequestId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstrumentSample", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstrumentSample_AssayRequest_AssayRequestId",
                        column: x => x.AssayRequestId,
                        principalTable: "AssayRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstrumentSample_Batch_PrepBatchId",
                        column: x => x.PrepBatchId,
                        principalTable: "Batch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstrumentSample_InstrumentFile_InstrumentFileId",
                        column: x => x.InstrumentFileId,
                        principalTable: "InstrumentFile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InstrumentSampleAnalyte",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PeakIdNr = table.Column<int>(type: "int", nullable: false),
                    InstrumentAnalyteName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MeasuredResult = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DetectorChannel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AnalyteId = table.Column<int>(type: "int", nullable: false),
                    GroupResult = table.Column<bool>(type: "bit", nullable: false),
                    RetentionTime = table.Column<double>(type: "float", nullable: true),
                    StartTime = table.Column<double>(type: "float", nullable: true),
                    EndTime = table.Column<double>(type: "float", nullable: true),
                    PeakArea = table.Column<double>(type: "float", nullable: true),
                    PeakHeight = table.Column<double>(type: "float", nullable: true),
                    Mass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InstrumentSampleId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstrumentSampleAnalyte", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstrumentSampleAnalyte_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstrumentSampleAnalyte_InstrumentSample_InstrumentSampleId",
                        column: x => x.InstrumentSampleId,
                        principalTable: "InstrumentSample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentFile_ApplicationUserId",
                table: "InstrumentFile",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentFile_FileStorageId",
                table: "InstrumentFile",
                column: "FileStorageId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentFile_InstrumentId",
                table: "InstrumentFile",
                column: "InstrumentId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentFile_LabId",
                table: "InstrumentFile",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentSample_AssayRequestId",
                table: "InstrumentSample",
                column: "AssayRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentSample_InstrumentFileId",
                table: "InstrumentSample",
                column: "InstrumentFileId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentSample_PrepBatchId",
                table: "InstrumentSample",
                column: "PrepBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentSampleAnalyte_AnalyteId",
                table: "InstrumentSampleAnalyte",
                column: "AnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentSampleAnalyte_InstrumentSampleId",
                table: "InstrumentSampleAnalyte",
                column: "InstrumentSampleId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InstrumentSampleAnalyte");

            migrationBuilder.DropTable(
                name: "InstrumentSample");

            migrationBuilder.DropTable(
                name: "InstrumentFile");
        }
    }
}
