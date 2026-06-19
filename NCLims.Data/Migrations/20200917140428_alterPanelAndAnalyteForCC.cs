using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class alterPanelAndAnalyteForCC : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CcCategoryName",
                table: "Panel",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CcCompoundName",
                table: "Analyte",
                maxLength: 150,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CcCategoryName",
                table: "Panel");

            migrationBuilder.DropColumn(
                name: "CcCompoundName",
                table: "Analyte");
        }
    }
}
