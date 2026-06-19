using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class samplesourcepackage1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Sample_MetrcPackageId",
                table: "Sample");

            migrationBuilder.DropIndex(
                name: "IX_Sample_SampleId",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "MetrcPackageId",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "SampleId",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "SourcePackageId",
                table: "Sample");

            migrationBuilder.AddColumn<string>(
                name: "MetrcPackageNr",
                table: "Sample",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SampleNr",
                table: "Sample",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SourcePackageNr",
                table: "Sample",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sample_MetrcPackageNr",
                table: "Sample",
                column: "MetrcPackageNr",
                unique: true,
                filter: "[MetrcPackageNr] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Sample_SampleNr",
                table: "Sample",
                column: "SampleNr",
                unique: true,
                filter: "[SampleNr] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Sample_MetrcPackageNr",
                table: "Sample");

            migrationBuilder.DropIndex(
                name: "IX_Sample_SampleNr",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "MetrcPackageNr",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "SampleNr",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "SourcePackageNr",
                table: "Sample");

            migrationBuilder.AddColumn<string>(
                name: "MetrcPackageId",
                table: "Sample",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SampleId",
                table: "Sample",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SourcePackageId",
                table: "Sample",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sample_MetrcPackageId",
                table: "Sample",
                column: "MetrcPackageId",
                unique: true,
                filter: "[MetrcPackageId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Sample_SampleId",
                table: "Sample",
                column: "SampleId",
                unique: true,
                filter: "[SampleId] IS NOT NULL");
        }
    }
}
