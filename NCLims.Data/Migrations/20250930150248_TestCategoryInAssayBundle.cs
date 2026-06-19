using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class TestCategoryInAssayBundle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SampleAssay_TestCategory_TestCategoryId",
                table: "SampleAssay");

            migrationBuilder.DropIndex(
                name: "IX_SampleAssay_TestCategoryId",
                table: "SampleAssay");

            migrationBuilder.DropColumn(
                name: "TestCategoryId",
                table: "SampleAssay");

            migrationBuilder.AddColumn<int>(
                name: "TestCategoryId",
                table: "AssayBundle",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AssayBundle_TestCategoryId",
                table: "AssayBundle",
                column: "TestCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssayBundle_TestCategory_TestCategoryId",
                table: "AssayBundle",
                column: "TestCategoryId",
                principalTable: "TestCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssayBundle_TestCategory_TestCategoryId",
                table: "AssayBundle");

            migrationBuilder.DropIndex(
                name: "IX_AssayBundle_TestCategoryId",
                table: "AssayBundle");

            migrationBuilder.DropColumn(
                name: "TestCategoryId",
                table: "AssayBundle");

            migrationBuilder.AddColumn<int>(
                name: "TestCategoryId",
                table: "SampleAssay",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SampleAssay_TestCategoryId",
                table: "SampleAssay",
                column: "TestCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_SampleAssay_TestCategory_TestCategoryId",
                table: "SampleAssay",
                column: "TestCategoryId",
                principalTable: "TestCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
