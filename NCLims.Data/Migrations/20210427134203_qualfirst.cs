using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class qualfirst : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InstrumentFileType",
                table: "ReplicateResult",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<string>(
                name: "SampleNameSuffix",
                table: "RawDataFile",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresMoistureContent",
                table: "Panel",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InstrumentFileType",
                table: "ReplicateResult");

            migrationBuilder.DropColumn(
                name: "SampleNameSuffix",
                table: "RawDataFile");

            migrationBuilder.DropColumn(
                name: "RequiresMoistureContent",
                table: "Panel");
        }
    }
}
