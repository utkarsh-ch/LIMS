using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddInstrumentConfigurationFiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InstrumentCalibrationDocument");

            migrationBuilder.CreateTable(
                name: "InstrumentConfigurationFile",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InstrumentId = table.Column<int>(type: "int", nullable: false),
                    FileStorageId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    FileType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    InstrumentCalibrationId = table.Column<int>(type: "int", nullable: true),
                    Version = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EffectiveOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UploadedByUserId = table.Column<int>(type: "int", nullable: false),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstrumentConfigurationFile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstrumentConfigurationFile_AspNetUsers_UploadedByUserId",
                        column: x => x.UploadedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstrumentConfigurationFile_FileStorage_FileStorageId",
                        column: x => x.FileStorageId,
                        principalTable: "FileStorage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstrumentConfigurationFile_InstrumentCalibration_InstrumentCalibrationId",
                        column: x => x.InstrumentCalibrationId,
                        principalTable: "InstrumentCalibration",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InstrumentConfigurationFile_Instrument_InstrumentId",
                        column: x => x.InstrumentId,
                        principalTable: "Instrument",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstrumentConfigurationFile_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentConfigurationFile_FileStorageId",
                table: "InstrumentConfigurationFile",
                column: "FileStorageId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentConfigurationFile_InstrumentCalibrationId",
                table: "InstrumentConfigurationFile",
                column: "InstrumentCalibrationId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentConfigurationFile_InstrumentId",
                table: "InstrumentConfigurationFile",
                column: "InstrumentId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentConfigurationFile_LabId",
                table: "InstrumentConfigurationFile",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentConfigurationFile_UploadedByUserId",
                table: "InstrumentConfigurationFile",
                column: "UploadedByUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InstrumentConfigurationFile");

            migrationBuilder.CreateTable(
                name: "InstrumentCalibrationDocument",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileStorageId = table.Column<int>(type: "int", nullable: false),
                    InstrumentCalibrationId = table.Column<int>(type: "int", nullable: false),
                    UploadedByUserId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstrumentCalibrationDocument", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstrumentCalibrationDocument_AspNetUsers_UploadedByUserId",
                        column: x => x.UploadedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstrumentCalibrationDocument_FileStorage_FileStorageId",
                        column: x => x.FileStorageId,
                        principalTable: "FileStorage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstrumentCalibrationDocument_InstrumentCalibration_InstrumentCalibrationId",
                        column: x => x.InstrumentCalibrationId,
                        principalTable: "InstrumentCalibration",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentCalibrationDocument_FileStorageId",
                table: "InstrumentCalibrationDocument",
                column: "FileStorageId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentCalibrationDocument_InstrumentCalibrationId",
                table: "InstrumentCalibrationDocument",
                column: "InstrumentCalibrationId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentCalibrationDocument_UploadedByUserId",
                table: "InstrumentCalibrationDocument",
                column: "UploadedByUserId");
        }
    }
}
