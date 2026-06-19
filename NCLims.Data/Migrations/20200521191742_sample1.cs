using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class sample1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Sample_ManifestId_SampleNumber",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "SampleNumber",
                table: "Sample");

            migrationBuilder.AddColumn<string>(
                name: "SampleId",
                table: "Sample",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sample_ManifestId",
                table: "Sample",
                column: "ManifestId");

            migrationBuilder.CreateIndex(
                name: "IX_Sample_SampleId",
                table: "Sample",
                column: "SampleId",
                unique: true,
                filter: "[SampleId] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Sample_ManifestId",
                table: "Sample");

            migrationBuilder.DropIndex(
                name: "IX_Sample_SampleId",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "SampleId",
                table: "Sample");

            migrationBuilder.AddColumn<int>(
                name: "SampleNumber",
                table: "Sample",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Sample_ManifestId_SampleNumber",
                table: "Sample",
                columns: new[] { "ManifestId", "SampleNumber" },
                unique: true);
        }
    }
}
