using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class TestCategoryInAssayBundle1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assay_TestCategory_TestCategoryId",
                table: "Assay");

            migrationBuilder.DropIndex(
                name: "IX_Assay_TestCategoryId",
                table: "Assay");

            migrationBuilder.DropColumn(
                name: "TestCategoryId",
                table: "Assay");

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
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                table: "Assay",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Assay_TestCategoryId",
                table: "Assay",
                column: "TestCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Assay_TestCategory_TestCategoryId",
                table: "Assay",
                column: "TestCategoryId",
                principalTable: "TestCategory",
                principalColumn: "Id");
        }
    }
}
