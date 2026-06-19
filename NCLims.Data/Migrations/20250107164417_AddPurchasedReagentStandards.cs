using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPurchasedReagentStandards : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ConcentrationUoM",
                table: "LabAssetType",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ReferenceStandard",
                table: "LabAssetType",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "ReferenceStandardCompound",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LabAssetTypeId = table.Column<int>(type: "int", nullable: false),
                    AnalyteId = table.Column<int>(type: "int", nullable: false),
                    NominalConcentration = table.Column<double>(type: "float", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferenceStandardCompound", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReferenceStandardCompound_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReferenceStandardCompound_LabAssetType_LabAssetTypeId",
                        column: x => x.LabAssetTypeId,
                        principalTable: "LabAssetType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReferenceStandardConcentration",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PurchasedReagentLabAssetId = table.Column<int>(type: "int", nullable: false),
                    AnalyteId = table.Column<int>(type: "int", nullable: false),
                    ChromatographicPurity = table.Column<double>(type: "float", nullable: false),
                    MeasuredConcentration = table.Column<double>(type: "float", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ReferenceStandardCompoundId = table.Column<int>(type: "int", nullable: true),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferenceStandardConcentration", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReferenceStandardConcentration_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReferenceStandardConcentration_LabAsset_PurchasedReagentLabAssetId",
                        column: x => x.PurchasedReagentLabAssetId,
                        principalTable: "LabAsset",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReferenceStandardConcentration_ReferenceStandardCompound_ReferenceStandardCompoundId",
                        column: x => x.ReferenceStandardCompoundId,
                        principalTable: "ReferenceStandardCompound",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReferenceStandardCompound_AnalyteId",
                table: "ReferenceStandardCompound",
                column: "AnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_ReferenceStandardCompound_LabAssetTypeId_AnalyteId",
                table: "ReferenceStandardCompound",
                columns: new[] { "LabAssetTypeId", "AnalyteId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReferenceStandardConcentration_AnalyteId",
                table: "ReferenceStandardConcentration",
                column: "AnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_ReferenceStandardConcentration_PurchasedReagentLabAssetId_AnalyteId",
                table: "ReferenceStandardConcentration",
                columns: new[] { "PurchasedReagentLabAssetId", "AnalyteId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReferenceStandardConcentration_ReferenceStandardCompoundId",
                table: "ReferenceStandardConcentration",
                column: "ReferenceStandardCompoundId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReferenceStandardConcentration");

            migrationBuilder.DropTable(
                name: "ReferenceStandardCompound");

            migrationBuilder.DropColumn(
                name: "ConcentrationUoM",
                table: "LabAssetType");

            migrationBuilder.DropColumn(
                name: "ReferenceStandard",
                table: "LabAssetType");
        }
    }
}
