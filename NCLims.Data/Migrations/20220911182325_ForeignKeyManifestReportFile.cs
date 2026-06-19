using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class ForeignKeyManifestReportFile : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ReportFile_ManifestId",
                table: "ReportFile",
                column: "ManifestId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReportFile_Manifest_ManifestId",
                table: "ReportFile",
                column: "ManifestId",
                principalTable: "Manifest",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReportFile_Manifest_ManifestId",
                table: "ReportFile");

            migrationBuilder.DropIndex(
                name: "IX_ReportFile_ManifestId",
                table: "ReportFile");
        }
    }
}
