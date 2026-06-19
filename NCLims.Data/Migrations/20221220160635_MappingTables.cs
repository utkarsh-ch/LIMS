using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class MappingTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PanelGroupId",
                table: "Panel",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PanelGroup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PanelGroup", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PrepBatchSopAnalyticalBatchSop",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PrepBatchSopId = table.Column<int>(type: "int", nullable: false),
                    AnalyticalBatchSopId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    EffectiveOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValue: new DateTime(2020, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrepBatchSopAnalyticalBatchSop", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrepBatchSopAnalyticalBatchSop_BatchSop_AnalyticalBatchSopId",
                        column: x => x.AnalyticalBatchSopId,
                        principalTable: "BatchSop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrepBatchSopAnalyticalBatchSop_BatchSop_PrepBatchSopId",
                        column: x => x.PrepBatchSopId,
                        principalTable: "BatchSop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ManifestSampleTypePrepBatchSop",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ManifestSampleTypeId = table.Column<int>(type: "int", nullable: false),
                    PanelGroupId = table.Column<int>(type: "int", nullable: false),
                    PrepBatchSopId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    EffectiveOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValue: new DateTime(2020, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified))
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManifestSampleTypePrepBatchSop", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ManifestSampleTypePrepBatchSop_BatchSop_PrepBatchSopId",
                        column: x => x.PrepBatchSopId,
                        principalTable: "BatchSop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ManifestSampleTypePrepBatchSop_ManifestSampleType_ManifestSampleTypeId",
                        column: x => x.ManifestSampleTypeId,
                        principalTable: "ManifestSampleType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ManifestSampleTypePrepBatchSop_PanelGroup_PanelGroupId",
                        column: x => x.PanelGroupId,
                        principalTable: "PanelGroup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Panel_PanelGroupId",
                table: "Panel",
                column: "PanelGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ManifestSampleTypePrepBatchSop_ManifestSampleTypeId_PanelGroupId_PrepBatchSopId_EffectiveOn",
                table: "ManifestSampleTypePrepBatchSop",
                columns: new[] { "ManifestSampleTypeId", "PanelGroupId", "PrepBatchSopId", "EffectiveOn" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ManifestSampleTypePrepBatchSop_PanelGroupId",
                table: "ManifestSampleTypePrepBatchSop",
                column: "PanelGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ManifestSampleTypePrepBatchSop_PrepBatchSopId",
                table: "ManifestSampleTypePrepBatchSop",
                column: "PrepBatchSopId");

            migrationBuilder.CreateIndex(
                name: "IX_PrepBatchSopAnalyticalBatchSop_AnalyticalBatchSopId",
                table: "PrepBatchSopAnalyticalBatchSop",
                column: "AnalyticalBatchSopId");

            migrationBuilder.CreateIndex(
                name: "IX_PrepBatchSopAnalyticalBatchSop_PrepBatchSopId_AnalyticalBatchSopId_EffectiveOn",
                table: "PrepBatchSopAnalyticalBatchSop",
                columns: new[] { "PrepBatchSopId", "AnalyticalBatchSopId", "EffectiveOn" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Panel_PanelGroup_PanelGroupId",
                table: "Panel",
                column: "PanelGroupId",
                principalTable: "PanelGroup",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Panel_PanelGroup_PanelGroupId",
                table: "Panel");

            migrationBuilder.DropTable(
                name: "ManifestSampleTypePrepBatchSop");

            migrationBuilder.DropTable(
                name: "PrepBatchSopAnalyticalBatchSop");

            migrationBuilder.DropTable(
                name: "PanelGroup");

            migrationBuilder.DropIndex(
                name: "IX_Panel_PanelGroupId",
                table: "Panel");

            migrationBuilder.DropColumn(
                name: "PanelGroupId",
                table: "Panel");
        }
    }
}
