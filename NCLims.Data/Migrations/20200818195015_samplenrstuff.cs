using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class samplenrstuff : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LabBatch_LabId_LabBatchNr_BatchType",
                table: "LabBatch");

            migrationBuilder.DropColumn(
                name: "AnalystInitials",
                table: "RawDataFile");

            migrationBuilder.DropColumn(
                name: "AnalyzedOn",
                table: "RawDataFile");

            migrationBuilder.DropColumn(
                name: "Qc",
                table: "RawDataFile");

            migrationBuilder.DropColumn(
                name: "DateLastUpdatedLocal",
                table: "LabCounter");

            migrationBuilder.AddColumn<DateTime>(
                name: "AcquiredOn",
                table: "RawDataFile",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "InstrumentFileType",
                table: "RawDataFile",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LabBatchId",
                table: "RawDataFile",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LabSampleNr",
                table: "RawDataFile",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateLastUpdatedUtc",
                table: "LabCounter",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BatchType",
                table: "LabBatchSamplePanel",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "LabBatchNr",
                table: "LabBatch",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_RawDataFile_LabBatchId",
                table: "RawDataFile",
                column: "LabBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_LabBatchSamplePanel_BatchType_SamplePanelId",
                table: "LabBatchSamplePanel",
                columns: new[] { "BatchType", "SamplePanelId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabBatch_LabId_LabBatchNr",
                table: "LabBatch",
                columns: new[] { "LabId", "LabBatchNr" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RawDataFile_LabBatch_LabBatchId",
                table: "RawDataFile",
                column: "LabBatchId",
                principalTable: "LabBatch",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RawDataFile_LabBatch_LabBatchId",
                table: "RawDataFile");

            migrationBuilder.DropIndex(
                name: "IX_RawDataFile_LabBatchId",
                table: "RawDataFile");

            migrationBuilder.DropIndex(
                name: "IX_LabBatchSamplePanel_BatchType_SamplePanelId",
                table: "LabBatchSamplePanel");

            migrationBuilder.DropIndex(
                name: "IX_LabBatch_LabId_LabBatchNr",
                table: "LabBatch");

            migrationBuilder.DropColumn(
                name: "AcquiredOn",
                table: "RawDataFile");

            migrationBuilder.DropColumn(
                name: "InstrumentFileType",
                table: "RawDataFile");

            migrationBuilder.DropColumn(
                name: "LabBatchId",
                table: "RawDataFile");

            migrationBuilder.DropColumn(
                name: "LabSampleNr",
                table: "RawDataFile");

            migrationBuilder.DropColumn(
                name: "DateLastUpdatedUtc",
                table: "LabCounter");

            migrationBuilder.DropColumn(
                name: "BatchType",
                table: "LabBatchSamplePanel");

            migrationBuilder.AddColumn<string>(
                name: "AnalystInitials",
                table: "RawDataFile",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AnalyzedOn",
                table: "RawDataFile",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Qc",
                table: "RawDataFile",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateLastUpdatedLocal",
                table: "LabCounter",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "LabBatchNr",
                table: "LabBatch",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 50);

            migrationBuilder.CreateIndex(
                name: "IX_LabBatch_LabId_LabBatchNr_BatchType",
                table: "LabBatch",
                columns: new[] { "LabId", "LabBatchNr", "BatchType" },
                unique: true);
        }
    }
}
