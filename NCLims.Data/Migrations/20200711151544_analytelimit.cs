using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class analytelimit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AnalyteLimit_AnalyteId_ItemCategoryId_ItemTypeId",
                table: "AnalyteLimit");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_AnalyteId_ItemCategoryId_ItemTypeId_StateId",
                table: "AnalyteLimit",
                columns: new[] { "AnalyteId", "ItemCategoryId", "ItemTypeId", "StateId" },
                unique: true,
                filter: "[ItemCategoryId] IS NOT NULL AND [ItemTypeId] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AnalyteLimit_AnalyteId_ItemCategoryId_ItemTypeId_StateId",
                table: "AnalyteLimit");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_AnalyteId_ItemCategoryId_ItemTypeId",
                table: "AnalyteLimit",
                columns: new[] { "AnalyteId", "ItemCategoryId", "ItemTypeId" },
                unique: true,
                filter: "[ItemCategoryId] IS NOT NULL AND [ItemTypeId] IS NOT NULL");
        }
    }
}
