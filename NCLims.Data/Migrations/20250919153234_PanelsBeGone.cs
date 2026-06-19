using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class PanelsBeGone : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnalyticalBatchSampleAnalyteResult_SampleAnalyteAggregateResult_SampleAnalyteAggregateResultId",
                table: "AnalyticalBatchSampleAnalyteResult");

            migrationBuilder.DropForeignKey(
                name: "FK_AssayRequest_SamplePanel_SamplePanelId",
                table: "AssayRequest");

            // Drop FK constraints that reference Panel table (must be done before dropping Panel)
            migrationBuilder.DropForeignKey(
                name: "FK_PanelAnalyte_Panel_PanelId",
                table: "PanelAnalyte");

            migrationBuilder.DropForeignKey(
                name: "FK_PanelPanel_Panel_ChildPanelId",
                table: "PanelPanel");

            migrationBuilder.DropForeignKey(
                name: "FK_PanelPanel_Panel_ParentPanelId",
                table: "PanelPanel");

            migrationBuilder.DropForeignKey(
                name: "FK_Pricing_Panel_PanelId",
                table: "Pricing");

            migrationBuilder.DropForeignKey(
                name: "FK_SamplePanel_Panel_PanelId",
                table: "SamplePanel");

            // Drop FK constraints FROM Panel table (must be done before dropping Panel)
            migrationBuilder.DropForeignKey(
                name: "FK_Panel_InstrumentType_InstrumentTypeId",
                table: "Panel");

            migrationBuilder.DropForeignKey(
                name: "FK_Panel_Lab_LabId",
                table: "Panel");

            migrationBuilder.DropForeignKey(
                name: "FK_Panel_PanelGroup_PanelGroupId",
                table: "Panel");

            migrationBuilder.DropForeignKey(
                name: "FK_FileStorage_RawDataFile_RawDataFileId",
                table: "FileStorage");

            migrationBuilder.DropForeignKey(
                name: "FK_LabBatchSamplePanel_SamplePanel_SamplePanelId",
                table: "LabBatchSamplePanel");

            migrationBuilder.DropForeignKey(
                name: "FK_ManifestSampleTypePrepBatchSop_PanelGroup_PanelGroupId",
                table: "ManifestSampleTypePrepBatchSop");

            migrationBuilder.DropForeignKey(
                name: "FK_ReplicateRequest_SamplePanel_SamplePanelId",
                table: "ReplicateRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_ReportHistory_SamplePanel_SamplePanelId",
                table: "ReportHistory");

            migrationBuilder.DropTable(
                name: "PanelAnalyteConstituent");

            migrationBuilder.DropTable(
                name: "PanelPanel");

            migrationBuilder.DropTable(
                name: "RawDataFileError");

            migrationBuilder.DropTable(
                name: "RegressionSampleMetrcCsvLineFailure",
                schema: "test");

            migrationBuilder.DropTable(
                name: "RegressionSamplePanelAnalytePropertyFailure",
                schema: "test");

            migrationBuilder.DropTable(
                name: "RegressionSamplePanelBlackWhiteList",
                schema: "test");

            migrationBuilder.DropTable(
                name: "ReplicateResult");

            migrationBuilder.DropTable(
                name: "SampleAnalyteAggregateResult");

            migrationBuilder.DropTable(
                name: "SamplePanelAnalyteConstituent");

            migrationBuilder.DropTable(
                name: "PanelAnalyte");

            migrationBuilder.DropTable(
                name: "RegressionSampleMetrcCsv",
                schema: "test");

            migrationBuilder.DropTable(
                name: "RegressionSamplePanelAnalyte",
                schema: "test");

            migrationBuilder.DropTable(
                name: "RawResult");

            migrationBuilder.DropTable(
                name: "SamplePanelAnalyte");

            migrationBuilder.DropTable(
                name: "RegressionSample",
                schema: "test");

            migrationBuilder.DropTable(
                name: "RegressionSamplePanel",
                schema: "test");

            migrationBuilder.DropTable(
                name: "RawDataFile");

            migrationBuilder.DropTable(
                name: "SamplePanel");

            migrationBuilder.DropTable(
                name: "Panel");

            migrationBuilder.DropTable(
                name: "PanelGroup");

            migrationBuilder.DropIndex(
                name: "IX_ReportHistory_SamplePanelId",
                table: "ReportHistory");

            migrationBuilder.DropIndex(
                name: "IX_ReplicateRequest_SamplePanelId",
                table: "ReplicateRequest");

            migrationBuilder.DropIndex(
                name: "IX_LabBatchSamplePanel_SamplePanelId",
                table: "LabBatchSamplePanel");

            migrationBuilder.DropIndex(
                name: "IX_FileStorage_RawDataFileId",
                table: "FileStorage");

            // NOTE: ClientPricing does not have PanelId column or related indexes
            // The following operations were removed as they reference non-existent columns:
            // - IX_ClientPricing_ClientId_PanelId
            // - IX_ClientPricing_PanelId
            // - PanelId column

            migrationBuilder.RenameColumn(
                name: "PanelGroupId",
                table: "ManifestSampleTypePrepBatchSop",
                newName: "AssayId");

            migrationBuilder.RenameIndex(
                name: "IX_ManifestSampleTypePrepBatchSop_PanelGroupId",
                table: "ManifestSampleTypePrepBatchSop",
                newName: "IX_ManifestSampleTypePrepBatchSop_AssayId");

            migrationBuilder.RenameIndex(
                name: "IX_ManifestSampleTypePrepBatchSop_ManifestSampleTypeId_PanelGroupId_PrepBatchSopId_EffectiveOn",
                table: "ManifestSampleTypePrepBatchSop",
                newName: "IX_ManifestSampleTypePrepBatchSop_ManifestSampleTypeId_AssayId_PrepBatchSopId_EffectiveOn");

            migrationBuilder.RenameColumn(
                name: "SamplePanelId",
                table: "AssayRequest",
                newName: "SampleAssayId");

            migrationBuilder.RenameIndex(
                name: "IX_AssayRequest_SamplePanelId",
                table: "AssayRequest",
                newName: "IX_AssayRequest_SampleAssayId");

            migrationBuilder.RenameColumn(
                name: "SampleAnalyteAggregateResultId",
                table: "AnalyticalBatchSampleAnalyteResult",
                newName: "SampleAnalyteReportableResultId");

            migrationBuilder.RenameIndex(
                name: "IX_AnalyticalBatchSampleAnalyteResult_SampleAnalyteAggregateResultId",
                table: "AnalyticalBatchSampleAnalyteResult",
                newName: "IX_AnalyticalBatchSampleAnalyteResult_SampleAnalyteReportableResultId");

            migrationBuilder.AddColumn<int>(
                name: "ManifestSampleTypeId1",
                table: "ManifestSampleTypePrepBatchSop",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PrepBatchSopId1",
                table: "ManifestSampleTypePrepBatchSop",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "Deleted",
                table: "ClientPricing",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "Active",
                table: "ClientPricing",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "AnalyticalBatchSampleId1",
                table: "AnalyticalBatchSampleAnalyteResult",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AnalyticalBatchSopAnalyteId1",
                table: "AnalyticalBatchSampleAnalyteResult",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Assay",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TestCategoryId = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assay", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Assay_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Assay_TestCategory_TestCategoryId",
                        column: x => x.TestCategoryId,
                        principalTable: "TestCategory",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AssayBundle",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_AssayBundle", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssayBundle_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SampleAssay",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PassFailComplete = table.Column<int>(type: "int", nullable: false),
                    SampleId = table.Column<int>(type: "int", nullable: false),
                    PrepBatchSopId = table.Column<int>(type: "int", nullable: false),
                    AnalyticalBatchSopId = table.Column<int>(type: "int", nullable: false),
                    AssayId = table.Column<int>(type: "int", nullable: false),
                    TestCategoryId = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    SampleId1 = table.Column<int>(type: "int", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SampleAssay", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SampleAssay_Assay_AssayId",
                        column: x => x.AssayId,
                        principalTable: "Assay",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleAssay_BatchSop_AnalyticalBatchSopId",
                        column: x => x.AnalyticalBatchSopId,
                        principalTable: "BatchSop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleAssay_BatchSop_PrepBatchSopId",
                        column: x => x.PrepBatchSopId,
                        principalTable: "BatchSop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleAssay_Sample_SampleId",
                        column: x => x.SampleId,
                        principalTable: "Sample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleAssay_Sample_SampleId1",
                        column: x => x.SampleId1,
                        principalTable: "Sample",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SampleAssay_TestCategory_TestCategoryId",
                        column: x => x.TestCategoryId,
                        principalTable: "TestCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AssayBundleAssay",
                columns: table => new
                {
                    AssayId = table.Column<int>(type: "int", nullable: false),
                    AssayBundleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssayBundleAssay", x => new { x.AssayId, x.AssayBundleId });
                    table.ForeignKey(
                        name: "FK_AssayBundleAssay_AssayBundle_AssayBundleId",
                        column: x => x.AssayBundleId,
                        principalTable: "AssayBundle",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssayBundleAssay_Assay_AssayId",
                        column: x => x.AssayId,
                        principalTable: "Assay",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SampleAnalyteReportableResult",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AverageResult = table.Column<double>(type: "float", nullable: true),
                    ContainerResult = table.Column<double>(type: "float", nullable: true),
                    ServingResult = table.Column<double>(type: "float", nullable: true),
                    LLoq = table.Column<double>(type: "float", nullable: true),
                    ULoq = table.Column<double>(type: "float", nullable: true),
                    PercentScaling = table.Column<double>(type: "float", nullable: true),
                    ReportPercent = table.Column<bool>(type: "bit", nullable: false),
                    StdDev = table.Column<double>(type: "float", nullable: true),
                    Rsd = table.Column<double>(type: "float", nullable: true),
                    Rpd = table.Column<double>(type: "float", nullable: true),
                    ActionLimit = table.Column<double>(type: "float", nullable: true),
                    ServingLimitMg = table.Column<double>(type: "float", nullable: true),
                    ContainerLimitMg = table.Column<double>(type: "float", nullable: true),
                    BelowLLoq = table.Column<bool>(type: "bit", nullable: true),
                    ExceedsULoq = table.Column<bool>(type: "bit", nullable: true),
                    CompleteResultSet = table.Column<bool>(type: "bit", nullable: false),
                    Failed = table.Column<bool>(type: "bit", nullable: true),
                    PotencyOffTarget = table.Column<bool>(type: "bit", nullable: true),
                    PotencyTargetDifference = table.Column<double>(type: "float", nullable: true),
                    PotencyTargetLow = table.Column<float>(type: "real", nullable: true),
                    PotencyTargetHigh = table.Column<float>(type: "real", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: true),
                    AnalyteId = table.Column<int>(type: "int", nullable: false),
                    SampleAssayId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SampleAnalyteReportableResult", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SampleAnalyteReportableResult_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleAnalyteReportableResult_SampleAssay_SampleAssayId",
                        column: x => x.SampleAssayId,
                        principalTable: "SampleAssay",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ManifestSampleTypePrepBatchSop_ManifestSampleTypeId1",
                table: "ManifestSampleTypePrepBatchSop",
                column: "ManifestSampleTypeId1");

            migrationBuilder.CreateIndex(
                name: "IX_ManifestSampleTypePrepBatchSop_PrepBatchSopId1",
                table: "ManifestSampleTypePrepBatchSop",
                column: "PrepBatchSopId1");

            migrationBuilder.CreateIndex(
                name: "IX_ClientPricing_ClientId",
                table: "ClientPricing",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticalBatchSampleAnalyteResult_AnalyticalBatchSampleId1",
                table: "AnalyticalBatchSampleAnalyteResult",
                column: "AnalyticalBatchSampleId1");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticalBatchSampleAnalyteResult_AnalyticalBatchSopAnalyteId1",
                table: "AnalyticalBatchSampleAnalyteResult",
                column: "AnalyticalBatchSopAnalyteId1");

            migrationBuilder.CreateIndex(
                name: "IX_Assay_LabId_Slug",
                table: "Assay",
                columns: new[] { "LabId", "Slug" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Assay_TestCategoryId",
                table: "Assay",
                column: "TestCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AssayBundle_LabId_Slug",
                table: "AssayBundle",
                columns: new[] { "LabId", "Slug" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AssayBundleAssay_AssayBundleId",
                table: "AssayBundleAssay",
                column: "AssayBundleId");

            migrationBuilder.CreateIndex(
                name: "IX_AssayBundleAssay_AssayId_AssayBundleId",
                table: "AssayBundleAssay",
                columns: new[] { "AssayId", "AssayBundleId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SampleAnalyteReportableResult_AnalyteId",
                table: "SampleAnalyteReportableResult",
                column: "AnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleAnalyteReportableResult_SampleAssayId_AnalyteId",
                table: "SampleAnalyteReportableResult",
                columns: new[] { "SampleAssayId", "AnalyteId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SampleAssay_AnalyticalBatchSopId",
                table: "SampleAssay",
                column: "AnalyticalBatchSopId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleAssay_AssayId",
                table: "SampleAssay",
                column: "AssayId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleAssay_PrepBatchSopId",
                table: "SampleAssay",
                column: "PrepBatchSopId");

            migrationBuilder.CreateIndex(
                name: "IX_SampleAssay_SampleId_AssayId",
                table: "SampleAssay",
                columns: new[] { "SampleId", "AssayId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SampleAssay_SampleId1",
                table: "SampleAssay",
                column: "SampleId1");

            migrationBuilder.CreateIndex(
                name: "IX_SampleAssay_TestCategoryId",
                table: "SampleAssay",
                column: "TestCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyticalBatchSampleAnalyteResult_AnalyticalBatchSample_AnalyticalBatchSampleId1",
                table: "AnalyticalBatchSampleAnalyteResult",
                column: "AnalyticalBatchSampleId1",
                principalTable: "AnalyticalBatchSample",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyticalBatchSampleAnalyteResult_AnalyticalBatchSopAnalyte_AnalyticalBatchSopAnalyteId1",
                table: "AnalyticalBatchSampleAnalyteResult",
                column: "AnalyticalBatchSopAnalyteId1",
                principalTable: "AnalyticalBatchSopAnalyte",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyticalBatchSampleAnalyteResult_SampleAnalyteReportableResult_SampleAnalyteReportableResultId",
                table: "AnalyticalBatchSampleAnalyteResult",
                column: "SampleAnalyteReportableResultId",
                principalTable: "SampleAnalyteReportableResult",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssayRequest_SampleAssay_SampleAssayId",
                table: "AssayRequest",
                column: "SampleAssayId",
                principalTable: "SampleAssay",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ManifestSampleTypePrepBatchSop_Assay_AssayId",
                table: "ManifestSampleTypePrepBatchSop",
                column: "AssayId",
                principalTable: "Assay",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ManifestSampleTypePrepBatchSop_BatchSop_PrepBatchSopId1",
                table: "ManifestSampleTypePrepBatchSop",
                column: "PrepBatchSopId1",
                principalTable: "BatchSop",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ManifestSampleTypePrepBatchSop_ManifestSampleType_ManifestSampleTypeId1",
                table: "ManifestSampleTypePrepBatchSop",
                column: "ManifestSampleTypeId1",
                principalTable: "ManifestSampleType",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnalyticalBatchSampleAnalyteResult_AnalyticalBatchSample_AnalyticalBatchSampleId1",
                table: "AnalyticalBatchSampleAnalyteResult");

            migrationBuilder.DropForeignKey(
                name: "FK_AnalyticalBatchSampleAnalyteResult_AnalyticalBatchSopAnalyte_AnalyticalBatchSopAnalyteId1",
                table: "AnalyticalBatchSampleAnalyteResult");

            migrationBuilder.DropForeignKey(
                name: "FK_AnalyticalBatchSampleAnalyteResult_SampleAnalyteReportableResult_SampleAnalyteReportableResultId",
                table: "AnalyticalBatchSampleAnalyteResult");

            migrationBuilder.DropForeignKey(
                name: "FK_AssayRequest_SampleAssay_SampleAssayId",
                table: "AssayRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_ManifestSampleTypePrepBatchSop_Assay_AssayId",
                table: "ManifestSampleTypePrepBatchSop");

            migrationBuilder.DropForeignKey(
                name: "FK_ManifestSampleTypePrepBatchSop_BatchSop_PrepBatchSopId1",
                table: "ManifestSampleTypePrepBatchSop");

            migrationBuilder.DropForeignKey(
                name: "FK_ManifestSampleTypePrepBatchSop_ManifestSampleType_ManifestSampleTypeId1",
                table: "ManifestSampleTypePrepBatchSop");

            migrationBuilder.DropTable(
                name: "AssayBundleAssay");

            migrationBuilder.DropTable(
                name: "SampleAnalyteReportableResult");

            migrationBuilder.DropTable(
                name: "AssayBundle");

            migrationBuilder.DropTable(
                name: "SampleAssay");

            migrationBuilder.DropTable(
                name: "Assay");

            migrationBuilder.DropIndex(
                name: "IX_ManifestSampleTypePrepBatchSop_ManifestSampleTypeId1",
                table: "ManifestSampleTypePrepBatchSop");

            migrationBuilder.DropIndex(
                name: "IX_ManifestSampleTypePrepBatchSop_PrepBatchSopId1",
                table: "ManifestSampleTypePrepBatchSop");

            migrationBuilder.DropIndex(
                name: "IX_ClientPricing_ClientId",
                table: "ClientPricing");

            migrationBuilder.DropIndex(
                name: "IX_AnalyticalBatchSampleAnalyteResult_AnalyticalBatchSampleId1",
                table: "AnalyticalBatchSampleAnalyteResult");

            migrationBuilder.DropIndex(
                name: "IX_AnalyticalBatchSampleAnalyteResult_AnalyticalBatchSopAnalyteId1",
                table: "AnalyticalBatchSampleAnalyteResult");

            migrationBuilder.DropColumn(
                name: "ManifestSampleTypeId1",
                table: "ManifestSampleTypePrepBatchSop");

            migrationBuilder.DropColumn(
                name: "PrepBatchSopId1",
                table: "ManifestSampleTypePrepBatchSop");

            migrationBuilder.DropColumn(
                name: "AnalyticalBatchSampleId1",
                table: "AnalyticalBatchSampleAnalyteResult");

            migrationBuilder.DropColumn(
                name: "AnalyticalBatchSopAnalyteId1",
                table: "AnalyticalBatchSampleAnalyteResult");

            migrationBuilder.EnsureSchema(
                name: "test");

            migrationBuilder.RenameColumn(
                name: "AssayId",
                table: "ManifestSampleTypePrepBatchSop",
                newName: "PanelGroupId");

            migrationBuilder.RenameIndex(
                name: "IX_ManifestSampleTypePrepBatchSop_ManifestSampleTypeId_AssayId_PrepBatchSopId_EffectiveOn",
                table: "ManifestSampleTypePrepBatchSop",
                newName: "IX_ManifestSampleTypePrepBatchSop_ManifestSampleTypeId_PanelGroupId_PrepBatchSopId_EffectiveOn");

            migrationBuilder.RenameIndex(
                name: "IX_ManifestSampleTypePrepBatchSop_AssayId",
                table: "ManifestSampleTypePrepBatchSop",
                newName: "IX_ManifestSampleTypePrepBatchSop_PanelGroupId");

            migrationBuilder.RenameColumn(
                name: "SampleAssayId",
                table: "AssayRequest",
                newName: "SamplePanelId");

            migrationBuilder.RenameIndex(
                name: "IX_AssayRequest_SampleAssayId",
                table: "AssayRequest",
                newName: "IX_AssayRequest_SamplePanelId");

            migrationBuilder.RenameColumn(
                name: "SampleAnalyteReportableResultId",
                table: "AnalyticalBatchSampleAnalyteResult",
                newName: "SampleAnalyteAggregateResultId");

            migrationBuilder.RenameIndex(
                name: "IX_AnalyticalBatchSampleAnalyteResult_SampleAnalyteReportableResultId",
                table: "AnalyticalBatchSampleAnalyteResult",
                newName: "IX_AnalyticalBatchSampleAnalyteResult_SampleAnalyteAggregateResultId");

            migrationBuilder.AlterColumn<bool>(
                name: "Deleted",
                table: "ClientPricing",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "Active",
                table: "ClientPricing",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            // NOTE: Removed AddColumn operations for ClientPricing
            // ClientPricing does not have PanelId, CreatedOn, ModifiedOn, ModifiedBy, or Rowversion columns

            migrationBuilder.CreateTable(
                name: "PanelGroup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PanelGroup", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RawDataFile",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InstrumentTypeId = table.Column<int>(type: "int", nullable: false),
                    LabBatchId = table.Column<int>(type: "int", nullable: true),
                    SampleId = table.Column<int>(type: "int", nullable: true),
                    AcquiredOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Error = table.Column<bool>(type: "bit", nullable: false),
                    Exclude = table.Column<bool>(type: "bit", nullable: false),
                    ExcludeReason = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    ExtractionVolumeL = table.Column<double>(type: "float", nullable: true),
                    FileCreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FinalDilutionFactor = table.Column<double>(type: "float", nullable: true),
                    FullFilePath = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ImportedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InjectionVolumeUl = table.Column<double>(type: "float", nullable: true),
                    InstrumentFileType = table.Column<int>(type: "int", nullable: false),
                    LabSampleNr = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Processed = table.Column<bool>(type: "bit", nullable: false),
                    ProductVolumeUl = table.Column<double>(type: "float", nullable: true),
                    Qualitative = table.Column<bool>(type: "bit", nullable: false),
                    ReplicateNumber = table.Column<int>(type: "int", nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    SampleNameSuffix = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WetWeightG = table.Column<double>(type: "float", nullable: true),
                    ZippedFile = table.Column<byte[]>(type: "varbinary(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RawDataFile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RawDataFile_InstrumentType_InstrumentTypeId",
                        column: x => x.InstrumentTypeId,
                        principalTable: "InstrumentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RawDataFile_LabBatch_LabBatchId",
                        column: x => x.LabBatchId,
                        principalTable: "LabBatch",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RawDataFile_Sample_SampleId",
                        column: x => x.SampleId,
                        principalTable: "Sample",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RegressionSample",
                schema: "test",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Exception = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fault = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ReAnalyze = table.Column<bool>(type: "bit", nullable: false),
                    ReArchive = table.Column<bool>(type: "bit", nullable: false),
                    ReCompare = table.Column<bool>(type: "bit", nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    SampleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegressionSample", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RegressionSamplePanel",
                schema: "test",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Exception = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fault = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ReAnalyze = table.Column<bool>(type: "bit", nullable: false),
                    ReArchive = table.Column<bool>(type: "bit", nullable: false),
                    ReCompare = table.Column<bool>(type: "bit", nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    SampleId = table.Column<int>(type: "int", nullable: false),
                    SamplePanelId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegressionSamplePanel", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RegressionSamplePanelBlackWhiteList",
                schema: "test",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Exclude = table.Column<bool>(type: "bit", nullable: false),
                    LabSlug = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    SamplePanelId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegressionSamplePanelBlackWhiteList", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Panel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InstrumentTypeId = table.Column<int>(type: "int", nullable: true),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    PanelGroupId = table.Column<int>(type: "int", nullable: true),
                    AccreditationImage = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    AllowPartialAnalytes = table.Column<bool>(type: "bit", nullable: false),
                    Category = table.Column<int>(type: "int", nullable: true),
                    CcCategoryName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CcTestPackageId = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    DecimalFormatType = table.Column<int>(type: "int", nullable: false),
                    DefaultDilution = table.Column<double>(type: "float", nullable: true),
                    DefaultExtractionVolumeMl = table.Column<double>(type: "float", nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    LimitUnits = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    MeasuredUnits = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    MinimumSampleSize = table.Column<double>(type: "float", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    NonPlantSop = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    PanelGroupName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PanelType = table.Column<int>(type: "int", maxLength: 150, nullable: false),
                    PlantSop = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    QualitativeFirst = table.Column<bool>(type: "bit", nullable: false),
                    RequiresMoistureContent = table.Column<bool>(type: "bit", nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    ScaleFactor = table.Column<double>(type: "float", nullable: false),
                    SignificantDigits = table.Column<int>(type: "int", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    SubordinateToPanelGroup = table.Column<bool>(type: "bit", nullable: false),
                    TestCategoryId = table.Column<int>(type: "int", nullable: true),
                    Units = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    WithinScope = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Panel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Panel_InstrumentType_InstrumentTypeId",
                        column: x => x.InstrumentTypeId,
                        principalTable: "InstrumentType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Panel_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Panel_PanelGroup_PanelGroupId",
                        column: x => x.PanelGroupId,
                        principalTable: "PanelGroup",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RawDataFileError",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RawDataFileId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    ErrorText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ErroredOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RawDataFileError", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RawDataFileError_RawDataFile_RawDataFileId",
                        column: x => x.RawDataFileId,
                        principalTable: "RawDataFile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RawResult",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnalyteId = table.Column<int>(type: "int", nullable: false),
                    InstrumentTypeId = table.Column<int>(type: "int", nullable: false),
                    RawDataFileId = table.Column<int>(type: "int", nullable: false),
                    SampleId = table.Column<int>(type: "int", nullable: false),
                    AcquiredOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ParsedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Processed = table.Column<bool>(type: "bit", nullable: false),
                    RawAnalyteName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RawValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RawResult", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RawResult_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RawResult_InstrumentType_InstrumentTypeId",
                        column: x => x.InstrumentTypeId,
                        principalTable: "InstrumentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RawResult_RawDataFile_RawDataFileId",
                        column: x => x.RawDataFileId,
                        principalTable: "RawDataFile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RawResult_Sample_SampleId",
                        column: x => x.SampleId,
                        principalTable: "Sample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegressionSampleMetrcCsv",
                schema: "test",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RegressionSampleId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    ArchivedCsvFile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegressionSampleMetrcCsv", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegressionSampleMetrcCsv_RegressionSample_RegressionSampleId",
                        column: x => x.RegressionSampleId,
                        principalSchema: "test",
                        principalTable: "RegressionSample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegressionSamplePanelAnalyte",
                schema: "test",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RegressionSamplePanelId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    AnalyteId = table.Column<int>(type: "int", nullable: false),
                    AveragePc = table.Column<double>(type: "float", nullable: true),
                    AverageResult = table.Column<double>(type: "float", nullable: true),
                    Computed = table.Column<bool>(type: "bit", nullable: false),
                    ContainerLimitMg = table.Column<double>(type: "float", nullable: true),
                    ContainerResult = table.Column<double>(type: "float", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Detected = table.Column<bool>(type: "bit", nullable: true),
                    Failed = table.Column<bool>(type: "bit", nullable: true),
                    GrossDryWeight = table.Column<double>(type: "float", nullable: true),
                    GrossWetWeight = table.Column<double>(type: "float", nullable: true),
                    InstrumentTypeId = table.Column<int>(type: "int", nullable: true),
                    Limit = table.Column<double>(type: "float", nullable: true),
                    Loq = table.Column<double>(type: "float", nullable: true),
                    LoqPc = table.Column<double>(type: "float", nullable: true),
                    ManualCount = table.Column<int>(type: "int", nullable: true),
                    ManualPresence = table.Column<bool>(type: "bit", nullable: true),
                    ManualResult = table.Column<double>(type: "float", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    PanWeight = table.Column<double>(type: "float", nullable: true),
                    Processed = table.Column<bool>(type: "bit", nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Rpd = table.Column<double>(type: "float", nullable: true),
                    Rsd = table.Column<double>(type: "float", nullable: true),
                    SamplePanelAnalyteId = table.Column<int>(type: "int", nullable: false),
                    ServingLimitMg = table.Column<double>(type: "float", nullable: true),
                    ServingResult = table.Column<double>(type: "float", nullable: true),
                    Stdev = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegressionSamplePanelAnalyte", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegressionSamplePanelAnalyte_RegressionSamplePanel_RegressionSamplePanelId",
                        column: x => x.RegressionSamplePanelId,
                        principalSchema: "test",
                        principalTable: "RegressionSamplePanel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PanelAnalyte",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnalyteId = table.Column<int>(type: "int", nullable: false),
                    PanelId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    ComputeAggregate = table.Column<bool>(type: "bit", nullable: false),
                    ComputeReplicate = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: true),
                    EffectiveEndDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValue: new DateTime(9999, 12, 31, 23, 59, 59, 999, DateTimeKind.Unspecified).AddTicks(9999)),
                    EffectiveStartDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)),
                    ForceLoqsToNull = table.Column<bool>(type: "bit", nullable: false),
                    ForceManualPresenceToFalse = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PanelAnalyte", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PanelAnalyte_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PanelAnalyte_Panel_PanelId",
                        column: x => x.PanelId,
                        principalTable: "Panel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PanelPanel",
                columns: table => new
                {
                    ParentPanelId = table.Column<int>(type: "int", nullable: false),
                    ChildPanelId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PanelPanel", x => new { x.ParentPanelId, x.ChildPanelId });
                    table.ForeignKey(
                        name: "FK_PanelPanel_Panel_ChildPanelId",
                        column: x => x.ChildPanelId,
                        principalTable: "Panel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PanelPanel_Panel_ParentPanelId",
                        column: x => x.ParentPanelId,
                        principalTable: "Panel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SamplePanel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LabBatchId = table.Column<int>(type: "int", nullable: true),
                    PanelId = table.Column<int>(type: "int", nullable: false),
                    SampleId = table.Column<int>(type: "int", nullable: false),
                    TestCategoryId = table.Column<int>(type: "int", nullable: true),
                    AcquiredOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    AnalystName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Dilution = table.Column<double>(type: "float", nullable: true),
                    Exclude = table.Column<bool>(type: "bit", nullable: false),
                    ExternalNotes = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    ExtractionVolume = table.Column<double>(type: "float", nullable: true),
                    GoalDue = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InternalNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsEarlyStart = table.Column<bool>(type: "bit", nullable: false),
                    LimitUnits = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    MeasuredUnits = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    NBPassFailComplete = table.Column<string>(type: "nvarchar(24)", nullable: false),
                    NeededBy = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NoCharge = table.Column<bool>(type: "bit", nullable: false),
                    NonPlantSop = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    PanelPassFail = table.Column<int>(type: "int", nullable: false),
                    PlantSop = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Rush = table.Column<bool>(type: "bit", nullable: false),
                    SampleWeight = table.Column<double>(type: "float", nullable: true),
                    ScaleFactor = table.Column<double>(type: "float", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Units = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SamplePanel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SamplePanel_LabBatch_LabBatchId",
                        column: x => x.LabBatchId,
                        principalTable: "LabBatch",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SamplePanel_Panel_PanelId",
                        column: x => x.PanelId,
                        principalTable: "Panel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SamplePanel_Sample_SampleId",
                        column: x => x.SampleId,
                        principalTable: "Sample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SamplePanel_TestCategory_TestCategoryId",
                        column: x => x.TestCategoryId,
                        principalTable: "TestCategory",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RegressionSampleMetrcCsvLineFailure",
                schema: "test",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RegressionSampleMetrcCsvId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    ArchivedLine = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    LiveLine = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegressionSampleMetrcCsvLineFailure", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegressionSampleMetrcCsvLineFailure_RegressionSampleMetrcCsv_RegressionSampleMetrcCsvId",
                        column: x => x.RegressionSampleMetrcCsvId,
                        principalSchema: "test",
                        principalTable: "RegressionSampleMetrcCsv",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegressionSamplePanelAnalytePropertyFailure",
                schema: "test",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RegressionSamplePanelAnalyteId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    ArchivedValue = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    LiveValue = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    PropertyName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegressionSamplePanelAnalytePropertyFailure", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegressionSamplePanelAnalytePropertyFailure_RegressionSamplePanelAnalyte_RegressionSamplePanelAnalyteId",
                        column: x => x.RegressionSamplePanelAnalyteId,
                        principalSchema: "test",
                        principalTable: "RegressionSamplePanelAnalyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PanelAnalyteConstituent",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ComputedPanelAnalyteId = table.Column<int>(type: "int", nullable: false),
                    ConstituentPanelAnalyteId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    EffectiveEndDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValue: new DateTime(9999, 12, 31, 23, 59, 59, 999, DateTimeKind.Unspecified).AddTicks(9999)),
                    EffectiveStartDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified)),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Weighting = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PanelAnalyteConstituent", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PanelAnalyteConstituent_PanelAnalyte_ComputedPanelAnalyteId",
                        column: x => x.ComputedPanelAnalyteId,
                        principalTable: "PanelAnalyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PanelAnalyteConstituent_PanelAnalyte_ConstituentPanelAnalyteId",
                        column: x => x.ConstituentPanelAnalyteId,
                        principalTable: "PanelAnalyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SampleAnalyteAggregateResult",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnalyteId = table.Column<int>(type: "int", nullable: false),
                    SamplePanelId = table.Column<int>(type: "int", nullable: false),
                    ActionLimit = table.Column<double>(type: "float", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    AverageResult = table.Column<double>(type: "float", nullable: true),
                    BelowLLoq = table.Column<bool>(type: "bit", nullable: true),
                    CompleteResultSet = table.Column<bool>(type: "bit", nullable: false),
                    ContainerLimitMg = table.Column<double>(type: "float", nullable: true),
                    ContainerResult = table.Column<double>(type: "float", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: true),
                    ExceedsULoq = table.Column<bool>(type: "bit", nullable: true),
                    Failed = table.Column<bool>(type: "bit", nullable: true),
                    LLoq = table.Column<double>(type: "float", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    PercentScaling = table.Column<double>(type: "float", nullable: true),
                    PotencyOffTarget = table.Column<bool>(type: "bit", nullable: true),
                    PotencyTargetDifference = table.Column<double>(type: "float", nullable: true),
                    PotencyTargetHigh = table.Column<float>(type: "real", nullable: true),
                    PotencyTargetLow = table.Column<float>(type: "real", nullable: true),
                    ReportPercent = table.Column<bool>(type: "bit", nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Rpd = table.Column<double>(type: "float", nullable: true),
                    Rsd = table.Column<double>(type: "float", nullable: true),
                    ServingLimitMg = table.Column<double>(type: "float", nullable: true),
                    ServingResult = table.Column<double>(type: "float", nullable: true),
                    StdDev = table.Column<double>(type: "float", nullable: true),
                    ULoq = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SampleAnalyteAggregateResult", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SampleAnalyteAggregateResult_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SampleAnalyteAggregateResult_SamplePanel_SamplePanelId",
                        column: x => x.SamplePanelId,
                        principalTable: "SamplePanel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SamplePanelAnalyte",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnalyteId = table.Column<int>(type: "int", nullable: false),
                    InstrumentTypeId = table.Column<int>(type: "int", nullable: true),
                    SamplePanelId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    AveragePc = table.Column<double>(type: "float", nullable: true),
                    AverageResult = table.Column<double>(type: "float", nullable: true),
                    ComputeAggregate = table.Column<bool>(type: "bit", nullable: false),
                    ComputeReplicate = table.Column<bool>(type: "bit", nullable: false),
                    ContainerLimitMg = table.Column<double>(type: "float", nullable: true),
                    ContainerResult = table.Column<double>(type: "float", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: true),
                    ExceedsULoq = table.Column<bool>(type: "bit", nullable: false),
                    Failed = table.Column<bool>(type: "bit", nullable: true),
                    ForceLoqsToNull = table.Column<bool>(type: "bit", nullable: false),
                    GrossDryWeight = table.Column<double>(type: "float", nullable: true),
                    GrossWetWeight = table.Column<double>(type: "float", nullable: true),
                    LLoq = table.Column<double>(type: "float", nullable: true),
                    LLoqPc = table.Column<double>(type: "float", nullable: true),
                    Limit = table.Column<double>(type: "float", nullable: true),
                    ManualCount = table.Column<int>(type: "int", nullable: true),
                    ManualPresence = table.Column<bool>(type: "bit", nullable: true),
                    ManualResult = table.Column<double>(type: "float", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    PanWeight = table.Column<double>(type: "float", nullable: true),
                    PotencyOffTarget = table.Column<bool>(type: "bit", nullable: false),
                    PotencyTargetDifference = table.Column<double>(type: "float", nullable: true),
                    PotencyTargetHigh = table.Column<float>(type: "real", nullable: true),
                    PotencyTargetLow = table.Column<float>(type: "real", nullable: true),
                    PotencyTargetType = table.Column<int>(type: "int", nullable: true),
                    Processed = table.Column<bool>(type: "bit", nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Rpd = table.Column<double>(type: "float", nullable: true),
                    Rsd = table.Column<double>(type: "float", nullable: true),
                    ServingLimitMg = table.Column<double>(type: "float", nullable: true),
                    ServingResult = table.Column<double>(type: "float", nullable: true),
                    Stdev = table.Column<double>(type: "float", nullable: true),
                    ULoq = table.Column<double>(type: "float", nullable: true),
                    ULoqPc = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SamplePanelAnalyte", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SamplePanelAnalyte_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SamplePanelAnalyte_InstrumentType_InstrumentTypeId",
                        column: x => x.InstrumentTypeId,
                        principalTable: "InstrumentType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SamplePanelAnalyte_SamplePanel_SamplePanelId",
                        column: x => x.SamplePanelId,
                        principalTable: "SamplePanel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReplicateResult",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnalyteId = table.Column<int>(type: "int", nullable: false),
                    InstrumentTypeId = table.Column<int>(type: "int", nullable: false),
                    RawResultId = table.Column<int>(type: "int", nullable: false),
                    SamplePanelAnalyteId = table.Column<int>(type: "int", nullable: false),
                    AcquiredOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    AnalyzedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Concentration = table.Column<double>(type: "float", nullable: true),
                    ContainerResult = table.Column<double>(type: "float", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Detectable = table.Column<double>(type: "float", nullable: true),
                    DrySampleWeight = table.Column<double>(type: "float", nullable: true),
                    ExceedsUloq = table.Column<bool>(type: "bit", nullable: true),
                    InstrumentFileType = table.Column<int>(type: "int", nullable: false),
                    InstrumentLLoq = table.Column<double>(type: "float", nullable: false),
                    InstrumentULoq = table.Column<double>(type: "float", nullable: true),
                    LLoq = table.Column<double>(type: "float", nullable: true),
                    ManualResult = table.Column<double>(type: "float", nullable: true),
                    MeasuredResult = table.Column<double>(type: "float", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Processed = table.Column<bool>(type: "bit", nullable: false),
                    RequiresMoistureContent = table.Column<bool>(type: "bit", nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    ServingResult = table.Column<double>(type: "float", nullable: true),
                    ULoq = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReplicateResult", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReplicateResult_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReplicateResult_InstrumentType_InstrumentTypeId",
                        column: x => x.InstrumentTypeId,
                        principalTable: "InstrumentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReplicateResult_RawResult_RawResultId",
                        column: x => x.RawResultId,
                        principalTable: "RawResult",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReplicateResult_SamplePanelAnalyte_SamplePanelAnalyteId",
                        column: x => x.SamplePanelAnalyteId,
                        principalTable: "SamplePanelAnalyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SamplePanelAnalyteConstituent",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ComputedSamplePanelAnalyteId = table.Column<int>(type: "int", nullable: false),
                    ConstituentSamplePanelAnalyteId = table.Column<int>(type: "int", nullable: false),
                    Weighting = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SamplePanelAnalyteConstituent", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SamplePanelAnalyteConstituent_SamplePanelAnalyte_ComputedSamplePanelAnalyteId",
                        column: x => x.ComputedSamplePanelAnalyteId,
                        principalTable: "SamplePanelAnalyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SamplePanelAnalyteConstituent_SamplePanelAnalyte_ConstituentSamplePanelAnalyteId",
                        column: x => x.ConstituentSamplePanelAnalyteId,
                        principalTable: "SamplePanelAnalyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReportHistory_SamplePanelId",
                table: "ReportHistory",
                column: "SamplePanelId");

            migrationBuilder.CreateIndex(
                name: "IX_ReplicateRequest_SamplePanelId",
                table: "ReplicateRequest",
                column: "SamplePanelId");

            migrationBuilder.CreateIndex(
                name: "IX_LabBatchSamplePanel_SamplePanelId",
                table: "LabBatchSamplePanel",
                column: "SamplePanelId");

            migrationBuilder.CreateIndex(
                name: "IX_FileStorage_RawDataFileId",
                table: "FileStorage",
                column: "RawDataFileId",
                unique: true,
                filter: "[RawDataFileId] IS NOT NULL");

            // NOTE: Removed CreateIndex operations for ClientPricing PanelId indexes
            // ClientPricing does not have PanelId column

            migrationBuilder.CreateIndex(
                name: "IX_Panel_InstrumentTypeId",
                table: "Panel",
                column: "InstrumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Panel_LabId",
                table: "Panel",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_Panel_Name_LabId",
                table: "Panel",
                columns: new[] { "Name", "LabId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Panel_PanelGroupId",
                table: "Panel",
                column: "PanelGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_PanelAnalyte_AnalyteId",
                table: "PanelAnalyte",
                column: "AnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_PanelAnalyte_PanelId_AnalyteId_EffectiveStartDate_EffectiveEndDate",
                table: "PanelAnalyte",
                columns: new[] { "PanelId", "AnalyteId", "EffectiveStartDate", "EffectiveEndDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PanelAnalyteConstituent_ComputedPanelAnalyteId_ConstituentPanelAnalyteId_EffectiveStartDate_EffectiveEndDate",
                table: "PanelAnalyteConstituent",
                columns: new[] { "ComputedPanelAnalyteId", "ConstituentPanelAnalyteId", "EffectiveStartDate", "EffectiveEndDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PanelAnalyteConstituent_ConstituentPanelAnalyteId",
                table: "PanelAnalyteConstituent",
                column: "ConstituentPanelAnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_PanelGroup_Name_LabId",
                table: "PanelGroup",
                columns: new[] { "Name", "LabId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PanelPanel_ChildPanelId",
                table: "PanelPanel",
                column: "ChildPanelId");

            migrationBuilder.CreateIndex(
                name: "IX_RawDataFile_InstrumentFileType_Error",
                table: "RawDataFile",
                columns: new[] { "InstrumentFileType", "Error" })
                .Annotation("SqlServer:Include", new[] { "FullFilePath", "Processed" });

            migrationBuilder.CreateIndex(
                name: "IX_RawDataFile_InstrumentTypeId",
                table: "RawDataFile",
                column: "InstrumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RawDataFile_LabBatchId",
                table: "RawDataFile",
                column: "LabBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_RawDataFile_SampleId",
                table: "RawDataFile",
                column: "SampleId");

            migrationBuilder.CreateIndex(
                name: "IX_RawDataFileError_RawDataFileId",
                table: "RawDataFileError",
                column: "RawDataFileId");

            migrationBuilder.CreateIndex(
                name: "IX_RawResult_AnalyteId_RawDataFileId",
                table: "RawResult",
                columns: new[] { "AnalyteId", "RawDataFileId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RawResult_InstrumentTypeId",
                table: "RawResult",
                column: "InstrumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RawResult_RawDataFileId",
                table: "RawResult",
                column: "RawDataFileId");

            migrationBuilder.CreateIndex(
                name: "IX_RawResult_SampleId",
                table: "RawResult",
                column: "SampleId");

            migrationBuilder.CreateIndex(
                name: "IX_RegressionSample_SampleId",
                schema: "test",
                table: "RegressionSample",
                column: "SampleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegressionSampleMetrcCsv_RegressionSampleId",
                schema: "test",
                table: "RegressionSampleMetrcCsv",
                column: "RegressionSampleId");

            migrationBuilder.CreateIndex(
                name: "IX_RegressionSampleMetrcCsvLineFailure_RegressionSampleMetrcCsvId",
                schema: "test",
                table: "RegressionSampleMetrcCsvLineFailure",
                column: "RegressionSampleMetrcCsvId");

            migrationBuilder.CreateIndex(
                name: "IX_RegressionSamplePanel_SamplePanelId",
                schema: "test",
                table: "RegressionSamplePanel",
                column: "SamplePanelId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegressionSamplePanelAnalyte_RegressionSamplePanelId",
                schema: "test",
                table: "RegressionSamplePanelAnalyte",
                column: "RegressionSamplePanelId");

            migrationBuilder.CreateIndex(
                name: "IX_RegressionSamplePanelAnalyte_SamplePanelAnalyteId_RegressionSamplePanelId",
                schema: "test",
                table: "RegressionSamplePanelAnalyte",
                columns: new[] { "SamplePanelAnalyteId", "RegressionSamplePanelId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegressionSamplePanelAnalytePropertyFailure_RegressionSamplePanelAnalyteId_PropertyName",
                schema: "test",
                table: "RegressionSamplePanelAnalytePropertyFailure",
                columns: new[] { "RegressionSamplePanelAnalyteId", "PropertyName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RegressionSamplePanelBlackWhiteList_SamplePanelId",
                schema: "test",
                table: "RegressionSamplePanelBlackWhiteList",
                column: "SamplePanelId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReplicateResult_AnalyteId",
                table: "ReplicateResult",
                column: "AnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_ReplicateResult_InstrumentTypeId",
                table: "ReplicateResult",
                column: "InstrumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReplicateResult_RawResultId",
                table: "ReplicateResult",
                column: "RawResultId");

            migrationBuilder.CreateIndex(
                name: "IX_ReplicateResult_SamplePanelAnalyteId_RawResultId",
                table: "ReplicateResult",
                columns: new[] { "SamplePanelAnalyteId", "RawResultId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SampleAnalyteAggregateResult_AnalyteId_SamplePanelId",
                table: "SampleAnalyteAggregateResult",
                columns: new[] { "AnalyteId", "SamplePanelId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SampleAnalyteAggregateResult_SamplePanelId",
                table: "SampleAnalyteAggregateResult",
                column: "SamplePanelId");

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanel_LabBatchId",
                table: "SamplePanel",
                column: "LabBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanel_PanelId",
                table: "SamplePanel",
                column: "PanelId")
                .Annotation("SqlServer:Include", new[] { "Active", "Deleted", "Rush", "SampleId" });

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanel_SampleId_Deleted",
                table: "SamplePanel",
                columns: new[] { "SampleId", "Deleted" })
                .Annotation("SqlServer:Include", new[] { "Active", "Exclude", "PanelId" });

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanel_SampleId_PanelId",
                table: "SamplePanel",
                columns: new[] { "SampleId", "PanelId" },
                unique: true,
                filter: "deleted = 0");

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanel_TestCategoryId",
                table: "SamplePanel",
                column: "TestCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanelAnalyte_AnalyteId",
                table: "SamplePanelAnalyte",
                column: "AnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanelAnalyte_InstrumentTypeId",
                table: "SamplePanelAnalyte",
                column: "InstrumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanelAnalyte_SamplePanelId_AnalyteId",
                table: "SamplePanelAnalyte",
                columns: new[] { "SamplePanelId", "AnalyteId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanelAnalyteConstituent_ComputedSamplePanelAnalyteId",
                table: "SamplePanelAnalyteConstituent",
                column: "ComputedSamplePanelAnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanelAnalyteConstituent_ConstituentSamplePanelAnalyteId",
                table: "SamplePanelAnalyteConstituent",
                column: "ConstituentSamplePanelAnalyteId");

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyticalBatchSampleAnalyteResult_SampleAnalyteAggregateResult_SampleAnalyteAggregateResultId",
                table: "AnalyticalBatchSampleAnalyteResult",
                column: "SampleAnalyteAggregateResultId",
                principalTable: "SampleAnalyteAggregateResult",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AssayRequest_SamplePanel_SamplePanelId",
                table: "AssayRequest",
                column: "SamplePanelId",
                principalTable: "SamplePanel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // NOTE: Removed AddForeignKey for FK_ClientPricing_Panel_PanelId
            // ClientPricing does not have PanelId column

            migrationBuilder.AddForeignKey(
                name: "FK_FileStorage_RawDataFile_RawDataFileId",
                table: "FileStorage",
                column: "RawDataFileId",
                principalTable: "RawDataFile",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LabBatchSamplePanel_SamplePanel_SamplePanelId",
                table: "LabBatchSamplePanel",
                column: "SamplePanelId",
                principalTable: "SamplePanel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ManifestSampleTypePrepBatchSop_PanelGroup_PanelGroupId",
                table: "ManifestSampleTypePrepBatchSop",
                column: "PanelGroupId",
                principalTable: "PanelGroup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ReplicateRequest_SamplePanel_SamplePanelId",
                table: "ReplicateRequest",
                column: "SamplePanelId",
                principalTable: "SamplePanel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ReportHistory_SamplePanel_SamplePanelId",
                table: "ReportHistory",
                column: "SamplePanelId",
                principalTable: "SamplePanel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
