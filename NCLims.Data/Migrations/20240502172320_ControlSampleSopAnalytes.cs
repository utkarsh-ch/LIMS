using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class ControlSampleSopAnalytes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "QATargetRangeLow",
                table: "PrepBatchSopControlSample",
                newName: "QCTargetRangeLow");

            migrationBuilder.RenameColumn(
                name: "QATargetRangeHigh",
                table: "PrepBatchSopControlSample",
                newName: "QCTargetRangeHigh");

            migrationBuilder.RenameColumn(
                name: "QAFactor",
                table: "PrepBatchSopControlSample",
                newName: "QCFactor");

            migrationBuilder.RenameColumn(
                name: "QATargetRangeLow",
                table: "AnalyticalBatchSopControlSample",
                newName: "QCTargetRangeLow");

            migrationBuilder.RenameColumn(
                name: "QATargetRangeHigh",
                table: "AnalyticalBatchSopControlSample",
                newName: "QCTargetRangeHigh");

            migrationBuilder.RenameColumn(
                name: "QAFactor",
                table: "AnalyticalBatchSopControlSample",
                newName: "QCFactor");

            migrationBuilder.CreateTable(
                name: "ControlSampleAnalyteSopSpecification",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnalyteId = table.Column<int>(type: "int", nullable: false),
                    ExpectedRecovery = table.Column<double>(type: "float", nullable: false),
                    QCType = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    disc = table.Column<string>(type: "nvarchar(55)", maxLength: 55, nullable: false),
                    AnalyticalBatchSopControlSampleId = table.Column<int>(type: "int", nullable: true),
                    PrepBatchSopControlSampleId = table.Column<int>(type: "int", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ControlSampleAnalyteSopSpecification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ControlSampleAnalyteSopSpecification_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ControlSampleAnalyteSopSpecification_AnalyticalBatchSopControlSample_AnalyticalBatchSopControlSampleId",
                        column: x => x.AnalyticalBatchSopControlSampleId,
                        principalTable: "AnalyticalBatchSopControlSample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ControlSampleAnalyteSopSpecification_PrepBatchSopControlSample_PrepBatchSopControlSampleId",
                        column: x => x.PrepBatchSopControlSampleId,
                        principalTable: "PrepBatchSopControlSample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ControlSampleAnalyteSopSpecification_AnalyteId",
                table: "ControlSampleAnalyteSopSpecification",
                column: "AnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_ControlSampleAnalyteSopSpecification_AnalyticalBatchSopControlSampleId",
                table: "ControlSampleAnalyteSopSpecification",
                column: "AnalyticalBatchSopControlSampleId");

            migrationBuilder.CreateIndex(
                name: "IX_ControlSampleAnalyteSopSpecification_PrepBatchSopControlSampleId",
                table: "ControlSampleAnalyteSopSpecification",
                column: "PrepBatchSopControlSampleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ControlSampleAnalyteSopSpecification");

            migrationBuilder.RenameColumn(
                name: "QCTargetRangeLow",
                table: "PrepBatchSopControlSample",
                newName: "QATargetRangeLow");

            migrationBuilder.RenameColumn(
                name: "QCTargetRangeHigh",
                table: "PrepBatchSopControlSample",
                newName: "QATargetRangeHigh");

            migrationBuilder.RenameColumn(
                name: "QCFactor",
                table: "PrepBatchSopControlSample",
                newName: "QAFactor");

            migrationBuilder.RenameColumn(
                name: "QCTargetRangeLow",
                table: "AnalyticalBatchSopControlSample",
                newName: "QATargetRangeLow");

            migrationBuilder.RenameColumn(
                name: "QCTargetRangeHigh",
                table: "AnalyticalBatchSopControlSample",
                newName: "QATargetRangeHigh");

            migrationBuilder.RenameColumn(
                name: "QCFactor",
                table: "AnalyticalBatchSopControlSample",
                newName: "QAFactor");
        }
    }
}
