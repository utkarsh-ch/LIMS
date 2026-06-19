using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class alter_Add_LoqExtractionVolume : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "AdjustedInstrumentLoq",
                table: "ReplicateResult",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "InstrumentLoqExtractionVolume",
                table: "ReplicateResult",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "LoqExtractionVolume",
                table: "InstrumentTypeAnalyteLoq",
                nullable: false,
                defaultValue: 0.0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdjustedInstrumentLoq",
                table: "ReplicateResult");

            migrationBuilder.DropColumn(
                name: "InstrumentLoqExtractionVolume",
                table: "ReplicateResult");

            migrationBuilder.DropColumn(
                name: "LoqExtractionVolume",
                table: "InstrumentTypeAnalyteLoq");
        }
    }
}
