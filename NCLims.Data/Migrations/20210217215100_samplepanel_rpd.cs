using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class samplepanel_rpd : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdjustedInstrumentLoq",
                table: "ReplicateResult");

            migrationBuilder.DropColumn(
                name: "InstrumentLoqExtractionVolume",
                table: "ReplicateResult");

            migrationBuilder.AddColumn<double>(
                name: "Rpd",
                table: "SamplePanelAnalyte",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Rpd",
                table: "SamplePanelAnalyte");

            migrationBuilder.AddColumn<double>(
                name: "AdjustedInstrumentLoq",
                table: "ReplicateResult",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "InstrumentLoqExtractionVolume",
                table: "ReplicateResult",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
