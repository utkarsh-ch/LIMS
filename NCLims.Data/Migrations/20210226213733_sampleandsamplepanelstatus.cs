using Microsoft.EntityFrameworkCore.Migrations;
using NCLims.Models.Enums;

namespace NCLims.Data.Migrations
{
    public partial class sampleandsamplepanelstatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PanelPassFail",
                table: "SamplePanel",
                nullable: false,
                defaultValue: (int)PassFailComplete.NoResult);

            migrationBuilder.AddColumn<int>(
                name: "SamplePassFail",
                table: "Sample",
                nullable: false,
                defaultValue: (int)PassFailComplete.NoResult);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PanelPassFail",
                table: "SamplePanel");

            migrationBuilder.DropColumn(
                name: "SamplePassFail",
                table: "Sample");
        }
    }
}
