using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class RsaNominalFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "RsaNominalExtractionVolumeL",
                table: "BatchSop",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "RsaNominalSampleWeightG",
                table: "BatchSop",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RsaUseNominalValues",
                table: "BatchSop",
                type: "bit",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RsaNominalExtractionVolumeL",
                table: "BatchSop");

            migrationBuilder.DropColumn(
                name: "RsaNominalSampleWeightG",
                table: "BatchSop");

            migrationBuilder.DropColumn(
                name: "RsaUseNominalValues",
                table: "BatchSop");
        }
    }
}
