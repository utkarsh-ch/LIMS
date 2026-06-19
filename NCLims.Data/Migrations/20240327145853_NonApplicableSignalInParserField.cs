using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class NonApplicableSignalInParserField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Dilution",
                table: "InstrumentSample",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SampleWeightG",
                table: "InstrumentSample",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "VolumeL",
                table: "InstrumentSample",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NotApplicableSignal",
                table: "FileParserField",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Dilution",
                table: "InstrumentSample");

            migrationBuilder.DropColumn(
                name: "SampleWeightG",
                table: "InstrumentSample");

            migrationBuilder.DropColumn(
                name: "VolumeL",
                table: "InstrumentSample");

            migrationBuilder.DropColumn(
                name: "NotApplicableSignal",
                table: "FileParserField");
        }
    }
}
