using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class NewDynamicFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnalyteCoAFormat_OtherCategory_OtherCategoryId",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropForeignKey(
                name: "FK_AnalyteLimit_OtherCategory_OtherCategoryId",
                table: "AnalyteLimit");

            migrationBuilder.DropForeignKey(
                name: "FK_AnalyteStateFileFormat_OtherCategory_OtherCategoryId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropForeignKey(
                name: "FK_InstrumentTypeAnalyteLoq_OtherCategory_OtherCategoryId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropForeignKey(
                name: "FK_Sample_OtherCategory_OtherCategoryId",
                table: "Sample");

            migrationBuilder.DropTable(
                name: "OtherCategory");

            migrationBuilder.DropIndex(
                name: "IX_Sample_OtherCategoryId",
                table: "Sample");

            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_OtherCategoryId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_OtherCategoryId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteStateFileFormat_OtherCategoryId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteStateFileFormat_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_OtherCategoryId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteLimit_OtherCategoryId",
                table: "AnalyteLimit");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteLimit_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_OtherCategoryId",
                table: "AnalyteLimit");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteCoAFormat_OtherCategoryId",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteCoAFormat_LabId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_OtherCategoryId",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropColumn(
                name: "OtherCategoryId",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "OtherCategoryId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropColumn(
                name: "OtherCategoryId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropColumn(
                name: "OtherCategoryId",
                table: "AnalyteLimit");

            migrationBuilder.DropColumn(
                name: "OtherCategoryId",
                table: "AnalyteCoAFormat");

            migrationBuilder.AddColumn<bool>(
                name: "Inhaled",
                table: "Sample",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PotencyCategoryId",
                table: "Sample",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Solvent",
                table: "Sample",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Inhaled",
                table: "InstrumentTypeAnalyteLoq",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PotencyCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Solvent",
                table: "InstrumentTypeAnalyteLoq",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Inhaled",
                table: "AnalyteStateFileFormat",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PotencyCategoryId",
                table: "AnalyteStateFileFormat",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Solvent",
                table: "AnalyteStateFileFormat",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Inhaled",
                table: "AnalyteLimit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PotencyCategoryId",
                table: "AnalyteLimit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Solvent",
                table: "AnalyteLimit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Inhaled",
                table: "AnalyteCoAFormat",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PotencyCategoryId",
                table: "AnalyteCoAFormat",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Solvent",
                table: "AnalyteCoAFormat",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PotencyCategory",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(maxLength: 150, nullable: false),
                    Description = table.Column<string>(nullable: true),
                    StateId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PotencyCategory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PotencyCategory_State_StateId",
                        column: x => x.StateId,
                        principalTable: "State",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Sample_PotencyCategoryId",
                table: "Sample",
                column: "PotencyCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_PotencyCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                column: "PotencyCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_PotencyCategoryId_In~",
                table: "InstrumentTypeAnalyteLoq",
                columns: new[] { "StateId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "TestCategoryId", "PotencyCategoryId", "Inhaled", "Solvent" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_PotencyCategoryId",
                table: "AnalyteStateFileFormat",
                column: "PotencyCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_PotencyCategoryId_Inha~",
                table: "AnalyteStateFileFormat",
                columns: new[] { "StateId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "TestCategoryId", "PotencyCategoryId", "Inhaled", "Solvent" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_PotencyCategoryId",
                table: "AnalyteLimit",
                column: "PotencyCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_PotencyCategoryId_Inhaled_Solvent",
                table: "AnalyteLimit",
                columns: new[] { "StateId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "TestCategoryId", "PotencyCategoryId", "Inhaled", "Solvent" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteCoAFormat_PotencyCategoryId",
                table: "AnalyteCoAFormat",
                column: "PotencyCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteCoAFormat_LabId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_PotencyCategoryId_Inhaled_Solv~",
                table: "AnalyteCoAFormat",
                columns: new[] { "LabId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "TestCategoryId", "PotencyCategoryId", "Inhaled", "Solvent" });

            migrationBuilder.CreateIndex(
                name: "IX_PotencyCategory_StateId",
                table: "PotencyCategory",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_PotencyCategory_Name_StateId",
                table: "PotencyCategory",
                columns: new[] { "Name", "StateId" });

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyteCoAFormat_PotencyCategory_PotencyCategoryId",
                table: "AnalyteCoAFormat",
                column: "PotencyCategoryId",
                principalTable: "PotencyCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyteLimit_PotencyCategory_PotencyCategoryId",
                table: "AnalyteLimit",
                column: "PotencyCategoryId",
                principalTable: "PotencyCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyteStateFileFormat_PotencyCategory_PotencyCategoryId",
                table: "AnalyteStateFileFormat",
                column: "PotencyCategoryId",
                principalTable: "PotencyCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InstrumentTypeAnalyteLoq_PotencyCategory_PotencyCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                column: "PotencyCategoryId",
                principalTable: "PotencyCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Sample_PotencyCategory_PotencyCategoryId",
                table: "Sample",
                column: "PotencyCategoryId",
                principalTable: "PotencyCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnalyteCoAFormat_PotencyCategory_PotencyCategoryId",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropForeignKey(
                name: "FK_AnalyteLimit_PotencyCategory_PotencyCategoryId",
                table: "AnalyteLimit");

            migrationBuilder.DropForeignKey(
                name: "FK_AnalyteStateFileFormat_PotencyCategory_PotencyCategoryId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropForeignKey(
                name: "FK_InstrumentTypeAnalyteLoq_PotencyCategory_PotencyCategoryId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropForeignKey(
                name: "FK_Sample_PotencyCategory_PotencyCategoryId",
                table: "Sample");

            migrationBuilder.DropTable(
                name: "PotencyCategory");

            migrationBuilder.DropIndex(
                name: "IX_Sample_PotencyCategoryId",
                table: "Sample");

            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_PotencyCategoryId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_PotencyCategoryId_In~",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteStateFileFormat_PotencyCategoryId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteStateFileFormat_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_PotencyCategoryId_Inha~",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteLimit_PotencyCategoryId",
                table: "AnalyteLimit");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteLimit_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_PotencyCategoryId_Inhaled_Solvent",
                table: "AnalyteLimit");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteCoAFormat_PotencyCategoryId",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteCoAFormat_LabId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_PotencyCategoryId_Inhaled_Solv~",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropColumn(
                name: "Inhaled",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "PotencyCategoryId",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "Solvent",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "Inhaled",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropColumn(
                name: "PotencyCategoryId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropColumn(
                name: "Solvent",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropColumn(
                name: "Inhaled",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropColumn(
                name: "PotencyCategoryId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropColumn(
                name: "Solvent",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropColumn(
                name: "Inhaled",
                table: "AnalyteLimit");

            migrationBuilder.DropColumn(
                name: "PotencyCategoryId",
                table: "AnalyteLimit");

            migrationBuilder.DropColumn(
                name: "Solvent",
                table: "AnalyteLimit");

            migrationBuilder.DropColumn(
                name: "Inhaled",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropColumn(
                name: "PotencyCategoryId",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropColumn(
                name: "Solvent",
                table: "AnalyteCoAFormat");

            migrationBuilder.AddColumn<int>(
                name: "OtherCategoryId",
                table: "Sample",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OtherCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OtherCategoryId",
                table: "AnalyteStateFileFormat",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OtherCategoryId",
                table: "AnalyteLimit",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OtherCategoryId",
                table: "AnalyteCoAFormat",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "OtherCategory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    StateId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OtherCategory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OtherCategory_State_StateId",
                        column: x => x.StateId,
                        principalTable: "State",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Sample_OtherCategoryId",
                table: "Sample",
                column: "OtherCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_OtherCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                column: "OtherCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_OtherCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                columns: new[] { "StateId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "TestCategoryId", "OtherCategoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_OtherCategoryId",
                table: "AnalyteStateFileFormat",
                column: "OtherCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_OtherCategoryId",
                table: "AnalyteStateFileFormat",
                columns: new[] { "StateId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "TestCategoryId", "OtherCategoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_OtherCategoryId",
                table: "AnalyteLimit",
                column: "OtherCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_StateId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_OtherCategoryId",
                table: "AnalyteLimit",
                columns: new[] { "StateId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "TestCategoryId", "OtherCategoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteCoAFormat_OtherCategoryId",
                table: "AnalyteCoAFormat",
                column: "OtherCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteCoAFormat_LabId_AnalyteId_ItemTypeId_ItemCategoryId_ClientLicenseTypeId_TestCategoryId_OtherCategoryId",
                table: "AnalyteCoAFormat",
                columns: new[] { "LabId", "AnalyteId", "ItemTypeId", "ItemCategoryId", "ClientLicenseTypeId", "TestCategoryId", "OtherCategoryId" });

            migrationBuilder.CreateIndex(
                name: "IX_OtherCategory_StateId",
                table: "OtherCategory",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_OtherCategory_Name_StateId",
                table: "OtherCategory",
                columns: new[] { "Name", "StateId" });

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyteCoAFormat_OtherCategory_OtherCategoryId",
                table: "AnalyteCoAFormat",
                column: "OtherCategoryId",
                principalTable: "OtherCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyteLimit_OtherCategory_OtherCategoryId",
                table: "AnalyteLimit",
                column: "OtherCategoryId",
                principalTable: "OtherCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyteStateFileFormat_OtherCategory_OtherCategoryId",
                table: "AnalyteStateFileFormat",
                column: "OtherCategoryId",
                principalTable: "OtherCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InstrumentTypeAnalyteLoq_OtherCategory_OtherCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                column: "OtherCategoryId",
                principalTable: "OtherCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Sample_OtherCategory_OtherCategoryId",
                table: "Sample",
                column: "OtherCategoryId",
                principalTable: "OtherCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
