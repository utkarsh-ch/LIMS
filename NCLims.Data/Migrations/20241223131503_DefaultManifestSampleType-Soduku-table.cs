using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class DefaultManifestSampleTypeSodukutable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DefaultManifestSampleType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ManifestSampleTypeId = table.Column<int>(type: "int", nullable: false),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    EffectiveOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AnalyteId = table.Column<int>(type: "int", nullable: false),
                    ItemCategoryId = table.Column<int>(type: "int", nullable: true),
                    ItemTypeId = table.Column<int>(type: "int", nullable: true),
                    ClientLicenseCategoryId = table.Column<int>(type: "int", nullable: true),
                    ClientLicenseTypeId = table.Column<int>(type: "int", nullable: true),
                    TestCategoryId = table.Column<int>(type: "int", nullable: true),
                    PotencyCategoryId = table.Column<int>(type: "int", nullable: true),
                    Inhaled = table.Column<bool>(type: "bit", nullable: true),
                    Solvent = table.Column<bool>(type: "bit", nullable: true),
                    Retest = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DefaultManifestSampleType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DefaultManifestSampleType_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DefaultManifestSampleType_ClientLicenseCategory_ClientLicenseCategoryId",
                        column: x => x.ClientLicenseCategoryId,
                        principalTable: "ClientLicenseCategory",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DefaultManifestSampleType_ClientLicenseType_ClientLicenseTypeId",
                        column: x => x.ClientLicenseTypeId,
                        principalTable: "ClientLicenseType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DefaultManifestSampleType_ItemCategory_ItemCategoryId",
                        column: x => x.ItemCategoryId,
                        principalTable: "ItemCategory",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DefaultManifestSampleType_ItemType_ItemTypeId",
                        column: x => x.ItemTypeId,
                        principalTable: "ItemType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DefaultManifestSampleType_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DefaultManifestSampleType_ManifestSampleType_ManifestSampleTypeId",
                        column: x => x.ManifestSampleTypeId,
                        principalTable: "ManifestSampleType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DefaultManifestSampleType_PotencyCategory_PotencyCategoryId",
                        column: x => x.PotencyCategoryId,
                        principalTable: "PotencyCategory",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DefaultManifestSampleType_TestCategory_TestCategoryId",
                        column: x => x.TestCategoryId,
                        principalTable: "TestCategory",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DefaultManifestSampleType_AnalyteId",
                table: "DefaultManifestSampleType",
                column: "AnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_DefaultManifestSampleType_ClientLicenseCategoryId",
                table: "DefaultManifestSampleType",
                column: "ClientLicenseCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_DefaultManifestSampleType_ClientLicenseTypeId",
                table: "DefaultManifestSampleType",
                column: "ClientLicenseTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DefaultManifestSampleType_ItemCategoryId",
                table: "DefaultManifestSampleType",
                column: "ItemCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_DefaultManifestSampleType_ItemTypeId",
                table: "DefaultManifestSampleType",
                column: "ItemTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DefaultManifestSampleType_LabId",
                table: "DefaultManifestSampleType",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_DefaultManifestSampleType_ManifestSampleTypeId",
                table: "DefaultManifestSampleType",
                column: "ManifestSampleTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DefaultManifestSampleType_PotencyCategoryId",
                table: "DefaultManifestSampleType",
                column: "PotencyCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_DefaultManifestSampleType_TestCategoryId",
                table: "DefaultManifestSampleType",
                column: "TestCategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DefaultManifestSampleType");
        }
    }
}
