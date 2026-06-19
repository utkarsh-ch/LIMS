using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class analytelimitconstraints : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AnalyteLimit_AnalyteId_ItemCategoryId_ItemTypeId_StateId_TestCategoryId",
                table: "AnalyteLimit");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_AnalyteId_ItemCategoryId_ItemTypeId_StateId_TestCategoryId_ClientLicenseTypeId_OtherCategoryId",
                table: "AnalyteLimit",
                columns: new[] { "AnalyteId", "ItemCategoryId", "ItemTypeId", "StateId", "TestCategoryId", "ClientLicenseTypeId", "OtherCategoryId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AnalyteLimit_AnalyteId_ItemCategoryId_ItemTypeId_StateId_TestCategoryId_ClientLicenseTypeId_OtherCategoryId",
                table: "AnalyteLimit");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteLimit_AnalyteId_ItemCategoryId_ItemTypeId_StateId_TestCategoryId",
                table: "AnalyteLimit",
                columns: new[] { "AnalyteId", "ItemCategoryId", "ItemTypeId", "StateId", "TestCategoryId" },
                unique: true);
        }
    }
}
