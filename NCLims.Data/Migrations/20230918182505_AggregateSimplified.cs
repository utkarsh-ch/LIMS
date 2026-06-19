using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class AggregateSimplified : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SampleAnalyteAggregateResult_AnalyticalBatchSopAnalyte_AnalyticalBatchSopAnalyteId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropForeignKey(
                name: "FK_SampleAnalyteAggregateResult_AnalyticalBatchSopControlSample_AnalyticalBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropForeignKey(
                name: "FK_SampleAnalyteAggregateResult_AssayRequest_AssayRequestId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropForeignKey(
                name: "FK_SampleAnalyteAggregateResult_AssayRequest_ManifestSampleAnalyteAggregateResult_AssayRequestId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropForeignKey(
                name: "FK_SampleAnalyteAggregateResult_Batch_AnalyticalBatchId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropForeignKey(
                name: "FK_SampleAnalyteAggregateResult_PrepBatchSopControlSample_PrepBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropForeignKey(
                name: "FK_SampleAnalyteAggregateResult_PrepBatchSopControlSample_PrepControlSampleAnalyteAggregateResult_PrepBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropIndex(
                name: "IX_SampleAnalyteAggregateResult_AnalyticalBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropIndex(
                name: "IX_SampleAnalyteAggregateResult_AssayRequestId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropIndex(
                name: "IX_SampleAnalyteAggregateResult_ManifestSampleAnalyteAggregateResult_AssayRequestId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropIndex(
                name: "IX_SampleAnalyteAggregateResult_PrepBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropIndex(
                name: "IX_SampleAnalyteAggregateResult_PrepControlSampleAnalyteAggregateResult_PrepBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropColumn(
                name: "AnalyticalBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropColumn(
                name: "AssayRequestId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropColumn(
                name: "ManifestSampleAnalyteAggregateResult_AssayRequestId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropColumn(
                name: "PrepBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropColumn(
                name: "PrepControlSampleAnalyteAggregateResult_PrepBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropColumn(
                name: "disc",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.RenameColumn(
                name: "AnalyticalBatchSopAnalyteId",
                table: "SampleAnalyteAggregateResult",
                newName: "SamplePanelId");

            migrationBuilder.RenameIndex(
                name: "IX_SampleAnalyteAggregateResult_AnalyticalBatchSopAnalyteId",
                table: "SampleAnalyteAggregateResult",
                newName: "IX_SampleAnalyteAggregateResult_SamplePanelId");

            migrationBuilder.AlterColumn<int>(
                name: "AnalyticalBatchId",
                table: "SampleAnalyteAggregateResult",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "AnalyteId",
                table: "SampleAnalyteAggregateResult",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SampleAnalyteAggregateResult_AnalyteId_SamplePanelId",
                table: "SampleAnalyteAggregateResult",
                columns: new[] { "AnalyteId", "SamplePanelId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SampleAnalyteAggregateResult_Analyte_AnalyteId",
                table: "SampleAnalyteAggregateResult",
                column: "AnalyteId",
                principalTable: "Analyte",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SampleAnalyteAggregateResult_Batch_AnalyticalBatchId",
                table: "SampleAnalyteAggregateResult",
                column: "AnalyticalBatchId",
                principalTable: "Batch",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SampleAnalyteAggregateResult_SamplePanel_SamplePanelId",
                table: "SampleAnalyteAggregateResult",
                column: "SamplePanelId",
                principalTable: "SamplePanel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SampleAnalyteAggregateResult_Analyte_AnalyteId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropForeignKey(
                name: "FK_SampleAnalyteAggregateResult_Batch_AnalyticalBatchId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropForeignKey(
                name: "FK_SampleAnalyteAggregateResult_SamplePanel_SamplePanelId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropIndex(
                name: "IX_SampleAnalyteAggregateResult_AnalyteId_SamplePanelId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.DropColumn(
                name: "AnalyteId",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.RenameColumn(
                name: "SamplePanelId",
                table: "SampleAnalyteAggregateResult",
                newName: "AnalyticalBatchSopAnalyteId");

            migrationBuilder.RenameIndex(
                name: "IX_SampleAnalyteAggregateResult_SamplePanelId",
                table: "SampleAnalyteAggregateResult",
                newName: "IX_SampleAnalyteAggregateResult_AnalyticalBatchSopAnalyteId");

            migrationBuilder.AlterColumn<int>(
                name: "AnalyticalBatchId",
                table: "SampleAnalyteAggregateResult",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AnalyticalBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AssayRequestId",
                table: "SampleAnalyteAggregateResult",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ManifestSampleAnalyteAggregateResult_AssayRequestId",
                table: "SampleAnalyteAggregateResult",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PrepBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PrepControlSampleAnalyteAggregateResult_PrepBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "disc",
                table: "SampleAnalyteAggregateResult",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_SampleAnalyteAggregateResult_AnalyticalBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult",
                column: "AnalyticalBatchSopControlSampleId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleAnalyteAggregateResult_AssayRequestId",
                table: "SampleAnalyteAggregateResult",
                column: "AssayRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleAnalyteAggregateResult_ManifestSampleAnalyteAggregateResult_AssayRequestId",
                table: "SampleAnalyteAggregateResult",
                column: "ManifestSampleAnalyteAggregateResult_AssayRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleAnalyteAggregateResult_PrepBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult",
                column: "PrepBatchSopControlSampleId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleAnalyteAggregateResult_PrepControlSampleAnalyteAggregateResult_PrepBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult",
                column: "PrepControlSampleAnalyteAggregateResult_PrepBatchSopControlSampleId");

            migrationBuilder.AddForeignKey(
                name: "FK_SampleAnalyteAggregateResult_AnalyticalBatchSopAnalyte_AnalyticalBatchSopAnalyteId",
                table: "SampleAnalyteAggregateResult",
                column: "AnalyticalBatchSopAnalyteId",
                principalTable: "AnalyticalBatchSopAnalyte",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SampleAnalyteAggregateResult_AnalyticalBatchSopControlSample_AnalyticalBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult",
                column: "AnalyticalBatchSopControlSampleId",
                principalTable: "AnalyticalBatchSopControlSample",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SampleAnalyteAggregateResult_AssayRequest_AssayRequestId",
                table: "SampleAnalyteAggregateResult",
                column: "AssayRequestId",
                principalTable: "AssayRequest",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SampleAnalyteAggregateResult_AssayRequest_ManifestSampleAnalyteAggregateResult_AssayRequestId",
                table: "SampleAnalyteAggregateResult",
                column: "ManifestSampleAnalyteAggregateResult_AssayRequestId",
                principalTable: "AssayRequest",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SampleAnalyteAggregateResult_Batch_AnalyticalBatchId",
                table: "SampleAnalyteAggregateResult",
                column: "AnalyticalBatchId",
                principalTable: "Batch",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SampleAnalyteAggregateResult_PrepBatchSopControlSample_PrepBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult",
                column: "PrepBatchSopControlSampleId",
                principalTable: "PrepBatchSopControlSample",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SampleAnalyteAggregateResult_PrepBatchSopControlSample_PrepControlSampleAnalyteAggregateResult_PrepBatchSopControlSampleId",
                table: "SampleAnalyteAggregateResult",
                column: "PrepControlSampleAnalyteAggregateResult_PrepBatchSopControlSampleId",
                principalTable: "PrepBatchSopControlSample",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
