using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class PotencyTargetGroupTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PotencyTargetGroup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemCategoryId = table.Column<int>(type: "int", maxLength: 200, nullable: false),
                    TargetGroup = table.Column<int>(type: "int", maxLength: 100, nullable: false),
                    PotencyRule = table.Column<int>(type: "int", nullable: false),
                    UnitsOfMeasure = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PotencyTargetGroup", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PotencyTargetGroup_ItemCategory_ItemCategoryId",
                        column: x => x.ItemCategoryId,
                        principalTable: "ItemCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PotencyTargetGroup_ItemCategoryId",
                table: "PotencyTargetGroup",
                column: "ItemCategoryId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PotencyTargetGroup_ItemCategoryId_TargetGroup_UnitsOfMeasure_PotencyRule",
                table: "PotencyTargetGroup",
                columns: new[] { "ItemCategoryId", "TargetGroup", "UnitsOfMeasure", "PotencyRule" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PotencyTargetGroup");
        }
    }
}
