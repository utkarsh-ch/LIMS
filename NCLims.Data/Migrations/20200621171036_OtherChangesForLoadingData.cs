using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class OtherChangesForLoadingData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Analyte_Lab_LabId",
                table: "Analyte");

            migrationBuilder.DropForeignKey(
                name: "FK_Analyte_State_StateId",
                table: "Analyte");

            migrationBuilder.DropTable(
                name: "AnalyteSpec");

            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_AnalyteId_InstrumentTypeId_StateId_ItemCategoryId_ItemTypeId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_Analyte_LabId",
                table: "Analyte");

            migrationBuilder.DropIndex(
                name: "IX_Analyte_StateId",
                table: "Analyte");

            migrationBuilder.DropColumn(
                name: "Loa",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropColumn(
                name: "CoABoldStyle",
                table: "Analyte");

            migrationBuilder.DropColumn(
                name: "CoAName",
                table: "Analyte");

            migrationBuilder.DropColumn(
                name: "CoAOrder",
                table: "Analyte");

            migrationBuilder.DropColumn(
                name: "LabId",
                table: "Analyte");

            migrationBuilder.DropColumn(
                name: "StateId",
                table: "Analyte");

            migrationBuilder.AlterColumn<int>(
                name: "StateId",
                table: "InstrumentTypeAnalyteLoq",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Loq",
                table: "InstrumentTypeAnalyteLoq",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "StateId",
                table: "AnalyteStateFileFormat",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "AnalyteCoAFormat",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    AnalyteId = table.Column<int>(nullable: false),
                    CoaName = table.Column<string>(nullable: true),
                    CoaOrder = table.Column<string>(nullable: true),
                    BoldStyle = table.Column<bool>(nullable: false),
                    LabId = table.Column<int>(nullable: false),
                    Lab = table.Column<int>(nullable: false),
                    ItemCategoryId = table.Column<int>(nullable: true),
                    ItemTypeId = table.Column<int>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnalyteCoAFormat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnalyteCoAFormat_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyteCoAFormat_ItemCategory_ItemCategoryId",
                        column: x => x.ItemCategoryId,
                        principalTable: "ItemCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyteCoAFormat_ItemType_ItemTypeId",
                        column: x => x.ItemTypeId,
                        principalTable: "ItemType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AnalyteLimit",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    UpperLimit = table.Column<double>(nullable: true),
                    AnalyteId = table.Column<int>(nullable: false),
                    ItemCategoryId = table.Column<int>(nullable: true),
                    ItemTypeId = table.Column<int>(nullable: true),
                    StateId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnalyteLimit", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnalyteLimit_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyteLimit_ItemCategory_ItemCategoryId",
                        column: x => x.ItemCategoryId,
                        principalTable: "ItemCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyteLimit_ItemType_ItemTypeId",
                        column: x => x.ItemTypeId,
                        principalTable: "ItemType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyteLimit_State_StateId",
                        column: x => x.StateId,
                        principalTable: "State",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_AnalyteId_InstrumentTypeId_StateId_ItemCategoryId_ItemTypeId",
                table: "InstrumentTypeAnalyteLoq",
                columns: new[] { "AnalyteId", "InstrumentTypeId", "StateId", "ItemCategoryId", "ItemTypeId" },
                unique: true,
                filter: "[ItemCategoryId] IS NOT NULL AND [ItemTypeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_StateId",
                table: "AnalyteStateFileFormat",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteCoAFormat_AnalyteId",
                table: "AnalyteCoAFormat",
                column: "AnalyteId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteCoAFormat_ItemCategoryId",
                table: "AnalyteCoAFormat",
                column: "ItemCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteCoAFormat_ItemTypeId",
                table: "AnalyteCoAFormat",
                column: "ItemTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_ItemCategoryId",
                table: "AnalyteLimit",
                column: "ItemCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_ItemTypeId",
                table: "AnalyteLimit",
                column: "ItemTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_StateId",
                table: "AnalyteLimit",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_AnalyteId_ItemCategoryId_ItemTypeId",
                table: "AnalyteLimit",
                columns: new[] { "AnalyteId", "ItemCategoryId", "ItemTypeId" },
                unique: true,
                filter: "[ItemCategoryId] IS NOT NULL AND [ItemTypeId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyteStateFileFormat_State_StateId",
                table: "AnalyteStateFileFormat",
                column: "StateId",
                principalTable: "State",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnalyteStateFileFormat_State_StateId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropTable(
                name: "AnalyteCoAFormat");

            migrationBuilder.DropTable(
                name: "AnalyteLimit");

            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_AnalyteId_InstrumentTypeId_StateId_ItemCategoryId_ItemTypeId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteStateFileFormat_StateId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropColumn(
                name: "Loq",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropColumn(
                name: "StateId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.AlterColumn<int>(
                name: "StateId",
                table: "InstrumentTypeAnalyteLoq",
                type: "int",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddColumn<double>(
                name: "Loa",
                table: "InstrumentTypeAnalyteLoq",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<bool>(
                name: "CoABoldStyle",
                table: "Analyte",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "CoAName",
                table: "Analyte",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CoAOrder",
                table: "Analyte",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LabId",
                table: "Analyte",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StateId",
                table: "Analyte",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AnalyteSpec",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    AnalyteId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    ItemCategoryId = table.Column<int>(type: "int", nullable: true),
                    ItemTypeId = table.Column<int>(type: "int", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    UpperLimit = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnalyteSpec", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnalyteSpec_Analyte_AnalyteId",
                        column: x => x.AnalyteId,
                        principalTable: "Analyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyteSpec_ItemCategory_ItemCategoryId",
                        column: x => x.ItemCategoryId,
                        principalTable: "ItemCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AnalyteSpec_ItemType_ItemTypeId",
                        column: x => x.ItemTypeId,
                        principalTable: "ItemType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_AnalyteId_InstrumentTypeId_StateId_ItemCategoryId_ItemTypeId",
                table: "InstrumentTypeAnalyteLoq",
                columns: new[] { "AnalyteId", "InstrumentTypeId", "StateId", "ItemCategoryId", "ItemTypeId" },
                unique: true,
                filter: "[StateId] IS NOT NULL AND [ItemCategoryId] IS NOT NULL AND [ItemTypeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Analyte_LabId",
                table: "Analyte",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_Analyte_StateId",
                table: "Analyte",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteSpec_ItemCategoryId",
                table: "AnalyteSpec",
                column: "ItemCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteSpec_ItemTypeId",
                table: "AnalyteSpec",
                column: "ItemTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteSpec_AnalyteId_ItemCategoryId_ItemTypeId",
                table: "AnalyteSpec",
                columns: new[] { "AnalyteId", "ItemCategoryId", "ItemTypeId" },
                unique: true,
                filter: "[ItemCategoryId] IS NOT NULL AND [ItemTypeId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Analyte_Lab_LabId",
                table: "Analyte",
                column: "LabId",
                principalTable: "Lab",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Analyte_State_StateId",
                table: "Analyte",
                column: "StateId",
                principalTable: "State",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
