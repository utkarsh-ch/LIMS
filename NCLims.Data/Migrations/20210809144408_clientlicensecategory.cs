using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class clientlicensecategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LoqExtractionVolume",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.AddColumn<int>(
                name: "ClientLicenseCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClientLicenseCategoryId",
                table: "ClientLicenseType",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClientLicenseCategoryId",
                table: "AnalyteStateFileFormat",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClientLicenseCategoryId",
                table: "AnalyteLimit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClientLicenseCategoryId",
                table: "AnalyteCoAFormat",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ClientLicenseCategory",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(maxLength: 150, nullable: false),
                    Description = table.Column<string>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientLicenseCategory", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_ClientLicenseCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                column: "ClientLicenseCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientLicenseType_ClientLicenseCategoryId",
                table: "ClientLicenseType",
                column: "ClientLicenseCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_ClientLicenseCategoryId",
                table: "AnalyteStateFileFormat",
                column: "ClientLicenseCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_ClientLicenseCategoryId",
                table: "AnalyteLimit",
                column: "ClientLicenseCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteCoAFormat_ClientLicenseCategoryId",
                table: "AnalyteCoAFormat",
                column: "ClientLicenseCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientLicenseCategory_Name",
                table: "ClientLicenseCategory",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyteCoAFormat_ClientLicenseCategory_ClientLicenseCategoryId",
                table: "AnalyteCoAFormat",
                column: "ClientLicenseCategoryId",
                principalTable: "ClientLicenseCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyteLimit_ClientLicenseCategory_ClientLicenseCategoryId",
                table: "AnalyteLimit",
                column: "ClientLicenseCategoryId",
                principalTable: "ClientLicenseCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyteStateFileFormat_ClientLicenseCategory_ClientLicenseCategoryId",
                table: "AnalyteStateFileFormat",
                column: "ClientLicenseCategoryId",
                principalTable: "ClientLicenseCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ClientLicenseType_ClientLicenseCategory_ClientLicenseCategoryId",
                table: "ClientLicenseType",
                column: "ClientLicenseCategoryId",
                principalTable: "ClientLicenseCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InstrumentTypeAnalyteLoq_ClientLicenseCategory_ClientLicenseCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                column: "ClientLicenseCategoryId",
                principalTable: "ClientLicenseCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnalyteCoAFormat_ClientLicenseCategory_ClientLicenseCategoryId",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropForeignKey(
                name: "FK_AnalyteLimit_ClientLicenseCategory_ClientLicenseCategoryId",
                table: "AnalyteLimit");

            migrationBuilder.DropForeignKey(
                name: "FK_AnalyteStateFileFormat_ClientLicenseCategory_ClientLicenseCategoryId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropForeignKey(
                name: "FK_ClientLicenseType_ClientLicenseCategory_ClientLicenseCategoryId",
                table: "ClientLicenseType");

            migrationBuilder.DropForeignKey(
                name: "FK_InstrumentTypeAnalyteLoq_ClientLicenseCategory_ClientLicenseCategoryId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropTable(
                name: "ClientLicenseCategory");

            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_ClientLicenseCategoryId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_ClientLicenseType_ClientLicenseCategoryId",
                table: "ClientLicenseType");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteStateFileFormat_ClientLicenseCategoryId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteLimit_ClientLicenseCategoryId",
                table: "AnalyteLimit");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteCoAFormat_ClientLicenseCategoryId",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropColumn(
                name: "ClientLicenseCategoryId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropColumn(
                name: "ClientLicenseCategoryId",
                table: "ClientLicenseType");

            migrationBuilder.DropColumn(
                name: "ClientLicenseCategoryId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropColumn(
                name: "ClientLicenseCategoryId",
                table: "AnalyteLimit");

            migrationBuilder.DropColumn(
                name: "ClientLicenseCategoryId",
                table: "AnalyteCoAFormat");

            migrationBuilder.AddColumn<double>(
                name: "LoqExtractionVolume",
                table: "InstrumentTypeAnalyteLoq",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
