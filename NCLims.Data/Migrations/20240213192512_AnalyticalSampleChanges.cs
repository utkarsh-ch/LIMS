using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class AnalyticalSampleChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PrepBatchSample_AssayRequest_AssayRequestId",
                table: "PrepBatchSample");

            migrationBuilder.DropForeignKey(
                name: "FK_PrepBatchSample_Sample_SampleId",
                table: "PrepBatchSample");

            migrationBuilder.DropIndex(
                name: "IX_AnalyticalBatchSample_PrepBatchSampleId",
                table: "AnalyticalBatchSample");

            migrationBuilder.AddColumn<int>(
                name: "PartnerSopControlSampleId",
                table: "PrepBatchSopControlSample",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AnalyticalBatchPrepManifestSampleId",
                table: "PrepBatchSample",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PartnerSampleId",
                table: "PrepBatchSample",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "DuplicateRpd",
                table: "AnalyticalBatchSampleAnalyteResult",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AnalyticalControlSampleName",
                table: "AnalyticalBatchSample",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PrepBatchSopControlSample_PartnerSopControlSampleId",
                table: "PrepBatchSopControlSample",
                column: "PartnerSopControlSampleId");

            migrationBuilder.CreateIndex(
                name: "IX_PrepBatchSample_AnalyticalBatchPrepManifestSampleId",
                table: "PrepBatchSample",
                column: "AnalyticalBatchPrepManifestSampleId");

            migrationBuilder.CreateIndex(
                name: "IX_PrepBatchSample_PartnerSampleId",
                table: "PrepBatchSample",
                column: "PartnerSampleId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticalBatchSample_PrepBatchSampleId",
                table: "AnalyticalBatchSample",
                column: "PrepBatchSampleId");

            migrationBuilder.AddForeignKey(
                name: "FK_PrepBatchSample_AnalyticalBatchSample_AnalyticalBatchPrepManifestSampleId",
                table: "PrepBatchSample",
                column: "AnalyticalBatchPrepManifestSampleId",
                principalTable: "AnalyticalBatchSample",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PrepBatchSample_AssayRequest_AssayRequestId",
                table: "PrepBatchSample",
                column: "AssayRequestId",
                principalTable: "AssayRequest",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PrepBatchSample_PrepBatchSample_PartnerSampleId",
                table: "PrepBatchSample",
                column: "PartnerSampleId",
                principalTable: "PrepBatchSample",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PrepBatchSample_Sample_SampleId",
                table: "PrepBatchSample",
                column: "SampleId",
                principalTable: "Sample",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PrepBatchSopControlSample_PrepBatchSopControlSample_PartnerSopControlSampleId",
                table: "PrepBatchSopControlSample",
                column: "PartnerSopControlSampleId",
                principalTable: "PrepBatchSopControlSample",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PrepBatchSample_AnalyticalBatchSample_AnalyticalBatchPrepManifestSampleId",
                table: "PrepBatchSample");

            migrationBuilder.DropForeignKey(
                name: "FK_PrepBatchSample_AssayRequest_AssayRequestId",
                table: "PrepBatchSample");

            migrationBuilder.DropForeignKey(
                name: "FK_PrepBatchSample_PrepBatchSample_PartnerSampleId",
                table: "PrepBatchSample");

            migrationBuilder.DropForeignKey(
                name: "FK_PrepBatchSample_Sample_SampleId",
                table: "PrepBatchSample");

            migrationBuilder.DropForeignKey(
                name: "FK_PrepBatchSopControlSample_PrepBatchSopControlSample_PartnerSopControlSampleId",
                table: "PrepBatchSopControlSample");

            migrationBuilder.DropIndex(
                name: "IX_PrepBatchSopControlSample_PartnerSopControlSampleId",
                table: "PrepBatchSopControlSample");

            migrationBuilder.DropIndex(
                name: "IX_PrepBatchSample_AnalyticalBatchPrepManifestSampleId",
                table: "PrepBatchSample");

            migrationBuilder.DropIndex(
                name: "IX_PrepBatchSample_PartnerSampleId",
                table: "PrepBatchSample");

            migrationBuilder.DropIndex(
                name: "IX_AnalyticalBatchSample_PrepBatchSampleId",
                table: "AnalyticalBatchSample");

            migrationBuilder.DropColumn(
                name: "PartnerSopControlSampleId",
                table: "PrepBatchSopControlSample");

            migrationBuilder.DropColumn(
                name: "AnalyticalBatchPrepManifestSampleId",
                table: "PrepBatchSample");

            migrationBuilder.DropColumn(
                name: "PartnerSampleId",
                table: "PrepBatchSample");

            migrationBuilder.DropColumn(
                name: "DuplicateRpd",
                table: "AnalyticalBatchSampleAnalyteResult");

            migrationBuilder.DropColumn(
                name: "AnalyticalControlSampleName",
                table: "AnalyticalBatchSample");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticalBatchSample_PrepBatchSampleId",
                table: "AnalyticalBatchSample",
                column: "PrepBatchSampleId",
                unique: true,
                filter: "[PrepBatchSampleId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_PrepBatchSample_AssayRequest_AssayRequestId",
                table: "PrepBatchSample",
                column: "AssayRequestId",
                principalTable: "AssayRequest",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PrepBatchSample_Sample_SampleId",
                table: "PrepBatchSample",
                column: "SampleId",
                principalTable: "Sample",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
