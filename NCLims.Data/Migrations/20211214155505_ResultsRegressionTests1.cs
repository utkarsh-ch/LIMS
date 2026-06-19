using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class ResultsRegressionTests1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ReCompare",
                schema: "test",
                table: "RegressionSamplePanel",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReCompare",
                schema: "test",
                table: "RegressionSamplePanel");
        }
    }
}
