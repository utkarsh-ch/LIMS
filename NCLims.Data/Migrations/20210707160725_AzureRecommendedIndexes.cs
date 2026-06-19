using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class AzureRecommendedIndexes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ReplicateResult",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "ReplicateResult",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "ReplicateResult",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<byte[]>(
                name: "Rowversion",
                table: "ReplicateResult",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "RawResult",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "RawResult",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "RawResult",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<byte[]>(
                name: "Rowversion",
                table: "RawResult",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "LabCounter",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "LabCounter",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "LabCounter",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<byte[]>(
                name: "Rowversion",
                table: "LabCounter",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "LabBatchSamplePanel",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "LabBatchSamplePanel",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "LabBatchSamplePanel",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<byte[]>(
                name: "Rowversion",
                table: "LabBatchSamplePanel",
                rowVersion: true,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanel_SampleId_Deleted",
                table: "SamplePanel",
                columns: new[] { "SampleId", "Deleted" })
                .Annotation("SqlServer:Include", new[] { "Active", "Exclude", "PanelId" });

            migrationBuilder.CreateIndex(
                name: "IX_RawDataFile_InstrumentFileType_Error",
                table: "RawDataFile",
                columns: new[] { "InstrumentFileType", "Error" })
                .Annotation("SqlServer:Include", new[] { "FullFilePath", "Processed" });

            migrationBuilder.CreateIndex(
                name: "IX_LabBatchSamplePanel_BatchType_Deleted",
                table: "LabBatchSamplePanel",
                columns: new[] { "BatchType", "Deleted" })
                .Annotation("SqlServer:Include", new[] { "Active", "LabBatchId", "SamplePanelId", "Status" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SamplePanel_SampleId_Deleted",
                table: "SamplePanel");

            migrationBuilder.DropIndex(
                name: "IX_RawDataFile_InstrumentFileType_Error",
                table: "RawDataFile");

            migrationBuilder.DropIndex(
                name: "IX_LabBatchSamplePanel_BatchType_Deleted",
                table: "LabBatchSamplePanel");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ReplicateResult");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "ReplicateResult");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "ReplicateResult");

            migrationBuilder.DropColumn(
                name: "Rowversion",
                table: "ReplicateResult");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "RawResult");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "RawResult");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "RawResult");

            migrationBuilder.DropColumn(
                name: "Rowversion",
                table: "RawResult");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "LabCounter");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "LabCounter");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "LabCounter");

            migrationBuilder.DropColumn(
                name: "Rowversion",
                table: "LabCounter");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "LabBatchSamplePanel");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "LabBatchSamplePanel");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "LabBatchSamplePanel");

            migrationBuilder.DropColumn(
                name: "Rowversion",
                table: "LabBatchSamplePanel");
        }
    }
}
