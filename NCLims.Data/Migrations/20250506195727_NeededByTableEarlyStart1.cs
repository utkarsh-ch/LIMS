using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class NeededByTableEarlyStart1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NeededBy_LabId_TestCategoryId_MicroSelected_ReceivedDow",
                table: "NeededBy");

            migrationBuilder.CreateIndex(
                name: "IX_NeededBy_LabId_TestCategoryId_MicroSelected_ReceivedDow_IsEarlyStart",
                table: "NeededBy",
                columns: new[] { "LabId", "TestCategoryId", "MicroSelected", "ReceivedDow", "IsEarlyStart" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NeededBy_LabId_TestCategoryId_MicroSelected_ReceivedDow_IsEarlyStart",
                table: "NeededBy");

            migrationBuilder.CreateIndex(
                name: "IX_NeededBy_LabId_TestCategoryId_MicroSelected_ReceivedDow",
                table: "NeededBy",
                columns: new[] { "LabId", "TestCategoryId", "MicroSelected", "ReceivedDow" },
                unique: true);
        }
    }
}
