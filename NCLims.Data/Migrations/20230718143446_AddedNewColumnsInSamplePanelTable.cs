using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class AddedNewColumnsInSamplePanelTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAnalysisBatchSampleStatusCompleted",
                table: "SamplePanel",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ReportableToMetrc",
                table: "SamplePanel",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ReportedToMetrc",
                table: "SamplePanel",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAnalysisBatchSampleStatusCompleted",
                table: "SamplePanel");

            migrationBuilder.DropColumn(
                name: "ReportableToMetrc",
                table: "SamplePanel");

            migrationBuilder.DropColumn(
                name: "ReportedToMetrc",
                table: "SamplePanel");
        }
    }
}
