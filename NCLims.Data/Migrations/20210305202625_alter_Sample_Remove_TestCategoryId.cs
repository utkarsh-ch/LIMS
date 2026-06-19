using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class alter_Sample_Remove_TestCategoryId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sample_TestCategory_TestCategoryId",
                table: "Sample");

            migrationBuilder.DropIndex(
                name: "IX_Sample_TestCategoryId",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "TestCategoryId",
                table: "Sample");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TestCategoryId",
                table: "Sample",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sample_TestCategoryId",
                table: "Sample",
                column: "TestCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Sample_TestCategory_TestCategoryId",
                table: "Sample",
                column: "TestCategoryId",
                principalTable: "TestCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
