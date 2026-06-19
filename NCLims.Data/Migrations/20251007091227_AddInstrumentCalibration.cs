using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddInstrumentCalibration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InstrumentCalibration",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InstrumentId = table.Column<int>(type: "int", nullable: false),
                    CalibrationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CorrelationCoefficient = table.Column<double>(type: "float", nullable: false),
                    PerformedByUserId = table.Column<int>(type: "int", nullable: false),
                    ElectronicSignatureName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    AffirmationText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    RecordedDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RecordedByUserId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstrumentCalibration", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstrumentCalibration_AspNetUsers_PerformedByUserId",
                        column: x => x.PerformedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstrumentCalibration_AspNetUsers_RecordedByUserId",
                        column: x => x.RecordedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstrumentCalibration_Instrument_InstrumentId",
                        column: x => x.InstrumentId,
                        principalTable: "Instrument",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentCalibration_InstrumentId",
                table: "InstrumentCalibration",
                column: "InstrumentId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentCalibration_PerformedByUserId",
                table: "InstrumentCalibration",
                column: "PerformedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentCalibration_RecordedByUserId",
                table: "InstrumentCalibration",
                column: "RecordedByUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InstrumentCalibration");
        }
    }
}
