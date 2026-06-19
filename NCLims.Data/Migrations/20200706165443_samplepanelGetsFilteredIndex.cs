using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class samplepanelGetsFilteredIndex : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SamplePanel_SampleId_PanelId",
                table: "SamplePanel");

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanel_SampleId_PanelId",
                table: "SamplePanel",
                columns: new[] { "SampleId", "PanelId" },
                unique: true,
                filter: "deleted = 0");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SamplePanel_SampleId_PanelId",
                table: "SamplePanel");

            migrationBuilder.CreateIndex(
                name: "IX_SamplePanel_SampleId_PanelId",
                table: "SamplePanel",
                columns: new[] { "SampleId", "PanelId" },
                unique: true);
        }
    }
}
