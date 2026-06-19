using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class InstrumentTypeAnalyteLoq : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InstrumentLoq",
                table: "InstrumentTypeAnalyte");

            migrationBuilder.CreateTable(
                name: "InstrumentTypeAnalyteLoq",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Loa = table.Column<double>(nullable: false),
                    AnalyteId = table.Column<int>(nullable: false),
                    InstrumentTypeId = table.Column<int>(nullable: false),
                    StateId = table.Column<int>(nullable: true),
                    ItemCategoryId = table.Column<int>(nullable: true),
                    ItemTypeId = table.Column<int>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstrumentTypeAnalyteLoq", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstrumentTypeAnalyteLoq_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstrumentTypeAnalyteLoq_InstrumentType_InstrumentTypeId",
                        column: x => x.InstrumentTypeId,
                        principalTable: "InstrumentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstrumentTypeAnalyteLoq_ItemCategory_ItemCategoryId",
                        column: x => x.ItemCategoryId,
                        principalTable: "ItemCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstrumentTypeAnalyteLoq_ItemType_ItemTypeId",
                        column: x => x.ItemTypeId,
                        principalTable: "ItemType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstrumentTypeAnalyteLoq_State_StateId",
                        column: x => x.StateId,
                        principalTable: "State",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_InstrumentTypeId",
                table: "InstrumentTypeAnalyteLoq",
                column: "InstrumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_ItemCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                column: "ItemCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_ItemTypeId",
                table: "InstrumentTypeAnalyteLoq",
                column: "ItemTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_StateId",
                table: "InstrumentTypeAnalyteLoq",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_AnalyteId_InstrumentTypeId_StateId_ItemCategoryId_ItemTypeId",
                table: "InstrumentTypeAnalyteLoq",
                columns: new[] { "AnalyteId", "InstrumentTypeId", "StateId", "ItemCategoryId", "ItemTypeId" },
                unique: true,
                filter: "[StateId] IS NOT NULL AND [ItemCategoryId] IS NOT NULL AND [ItemTypeId] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InstrumentTypeAnalyteLoq");

            migrationBuilder.AddColumn<double>(
                name: "InstrumentLoq",
                table: "InstrumentTypeAnalyte",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
