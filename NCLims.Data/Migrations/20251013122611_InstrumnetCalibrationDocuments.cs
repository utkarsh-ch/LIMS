using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class InstrumnetCalibrationDocuments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InstrumentCalibrationDocument",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InstrumentCalibrationId = table.Column<int>(type: "int", nullable: false),
                    FileStorageId = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UploadedByUserId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InstrumentCalibrationDocument");
        }
    }
}
