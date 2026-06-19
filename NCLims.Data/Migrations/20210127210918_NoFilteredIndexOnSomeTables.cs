using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class NoFilteredIndexOnSomeTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_AnalyteId_InstrumentTypeId_StateId_ItemCategoryId_ItemTypeId_TestCategoryId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteStateFileFormat_AnalyteId_ItemCategoryId_ItemTypeId_StateId_TestCategoryId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteLimit_AnalyteId_ItemCategoryId_ItemTypeId_StateId_TestCategoryId",
                table: "AnalyteLimit");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_AnalyteId_InstrumentTypeId_StateId_ItemCategoryId_ItemTypeId_TestCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                columns: new[] { "AnalyteId", "InstrumentTypeId", "StateId", "ItemCategoryId", "ItemTypeId", "TestCategoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_AnalyteId_ItemCategoryId_ItemTypeId_StateId_TestCategoryId",
                table: "AnalyteStateFileFormat",
                columns: new[] { "AnalyteId", "ItemCategoryId", "ItemTypeId", "StateId", "TestCategoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_AnalyteId_ItemCategoryId_ItemTypeId_StateId_TestCategoryId",
                table: "AnalyteLimit",
                columns: new[] { "AnalyteId", "ItemCategoryId", "ItemTypeId", "StateId", "TestCategoryId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyteLoq_AnalyteId_InstrumentTypeId_StateId_ItemCategoryId_ItemTypeId_TestCategoryId",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteStateFileFormat_AnalyteId_ItemCategoryId_ItemTypeId_StateId_TestCategoryId",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteLimit_AnalyteId_ItemCategoryId_ItemTypeId_StateId_TestCategoryId",
                table: "AnalyteLimit");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyteLoq_AnalyteId_InstrumentTypeId_StateId_ItemCategoryId_ItemTypeId_TestCategoryId",
                table: "InstrumentTypeAnalyteLoq",
                columns: new[] { "AnalyteId", "InstrumentTypeId", "StateId", "ItemCategoryId", "ItemTypeId", "TestCategoryId" },
                unique: true,
                filter: "[ItemCategoryId] IS NOT NULL AND [ItemTypeId] IS NOT NULL AND [TestCategoryId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteStateFileFormat_AnalyteId_ItemCategoryId_ItemTypeId_StateId_TestCategoryId",
                table: "AnalyteStateFileFormat",
                columns: new[] { "AnalyteId", "ItemCategoryId", "ItemTypeId", "StateId", "TestCategoryId" },
                unique: true,
                filter: "[ItemCategoryId] IS NOT NULL AND [ItemTypeId] IS NOT NULL AND [TestCategoryId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_AnalyteId_ItemCategoryId_ItemTypeId_StateId_TestCategoryId",
                table: "AnalyteLimit",
                columns: new[] { "AnalyteId", "ItemCategoryId", "ItemTypeId", "StateId", "TestCategoryId" },
                unique: true,
                filter: "[ItemCategoryId] IS NOT NULL AND [ItemTypeId] IS NOT NULL AND [TestCategoryId] IS NOT NULL");
        }
    }
}
