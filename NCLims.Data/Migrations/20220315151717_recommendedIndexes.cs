using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class recommendedIndexes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SamplePanel_PanelId",
                table: "SamplePanel");

            migrationBuilder.DropIndex(
                name: "IX_Sample_LabId",
                table: "Sample");

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanel_PanelId",
                table: "SamplePanel",
                column: "PanelId")
                .Annotation("SqlServer:Include", new[] { "Active", "Deleted", "Rush", "SampleId" });

            migrationBuilder.CreateIndex(
                name: "IX_Sample_LabId",
                table: "Sample",
                column: "LabId")
                .Annotation("SqlServer:Include", new[] { "ItemCategoryId", "LabSampleNr", "ManifestId" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SamplePanel_PanelId",
                table: "SamplePanel");

            migrationBuilder.DropIndex(
                name: "IX_Sample_LabId",
                table: "Sample");

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanel_PanelId",
                table: "SamplePanel",
                column: "PanelId");

            migrationBuilder.CreateIndex(
                name: "IX_Sample_LabId",
                table: "Sample",
                column: "LabId");
        }
    }
}
