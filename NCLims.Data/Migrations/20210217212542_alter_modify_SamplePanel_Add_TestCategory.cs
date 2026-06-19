using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class alter_modify_SamplePanel_Add_TestCategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TestCategoryId",
                table: "SamplePanel",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanel_TestCategoryId",
                table: "SamplePanel",
                column: "TestCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_SamplePanel_TestCategory_TestCategoryId",
                table: "SamplePanel",
                column: "TestCategoryId",
                principalTable: "TestCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SamplePanel_TestCategory_TestCategoryId",
                table: "SamplePanel");

            migrationBuilder.DropIndex(
                name: "IX_SamplePanel_TestCategoryId",
                table: "SamplePanel");

            migrationBuilder.DropColumn(
                name: "TestCategoryId",
                table: "SamplePanel");
        }
    }
}
