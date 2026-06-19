using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class AddedCCSampleTypeAndCategoryTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CcSampleTypeId",
                table: "ItemCategory",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CcSampleCategory",
                columns: table => new
                {
                    CcId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DefaultCcSampleProductionMethodId = table.Column<int>(type: "int", maxLength: 150, nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CcSampleCategory", x => x.CcId);
                });

            migrationBuilder.CreateTable(
                name: "CCSampleType",
                columns: table => new
                {
                    CcId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CcSampleCategoryId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CCSampleType", x => x.CcId);
                    table.ForeignKey(
                        name: "FK_CCSampleType_CcSampleCategory_CcSampleCategoryId",
                        column: x => x.CcSampleCategoryId,
                        principalTable: "CcSampleCategory",
                        principalColumn: "CcId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItemCategory_CcSampleTypeId",
                table: "ItemCategory",
                column: "CcSampleTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_CcSampleCategory_Name",
                table: "CcSampleCategory",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CCSampleType_CcSampleCategoryId",
                table: "CCSampleType",
                column: "CcSampleCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_CCSampleType_Name_CcSampleCategoryId",
                table: "CCSampleType",
                columns: new[] { "Name", "CcSampleCategoryId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemCategory_CCSampleType_CcSampleTypeId",
                table: "ItemCategory",
                column: "CcSampleTypeId",
                principalTable: "CCSampleType",
                principalColumn: "CcId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemCategory_CCSampleType_CcSampleTypeId",
                table: "ItemCategory");

            migrationBuilder.DropTable(
                name: "CCSampleType");

            migrationBuilder.DropTable(
                name: "CcSampleCategory");

            migrationBuilder.DropIndex(
                name: "IX_ItemCategory_CcSampleTypeId",
                table: "ItemCategory");

            migrationBuilder.DropColumn(
                name: "CcSampleTypeId",
                table: "ItemCategory");
        }
    }
}
