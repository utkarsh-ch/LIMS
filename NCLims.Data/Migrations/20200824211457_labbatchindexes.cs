using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class labbatchindexes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LabBatchSamplePanel_BatchType_SamplePanelId",
                table: "LabBatchSamplePanel");

            migrationBuilder.DropIndex(
                name: "IX_LabBatchSamplePanel_LabBatchId_SamplePanelId",
                table: "LabBatchSamplePanel");

            migrationBuilder.CreateIndex(
                name: "IX_LabBatchSamplePanel_BatchType_SamplePanelId",
                table: "LabBatchSamplePanel",
                columns: new[] { "BatchType", "SamplePanelId" },
                unique: true,
                filter: "Deleted = 0");

            migrationBuilder.CreateIndex(
                name: "IX_LabBatchSamplePanel_LabBatchId_SamplePanelId",
                table: "LabBatchSamplePanel",
                columns: new[] { "LabBatchId", "SamplePanelId" },
                unique: true,
                filter: "Deleted = 0");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LabBatchSamplePanel_BatchType_SamplePanelId",
                table: "LabBatchSamplePanel");

            migrationBuilder.DropIndex(
                name: "IX_LabBatchSamplePanel_LabBatchId_SamplePanelId",
                table: "LabBatchSamplePanel");

            migrationBuilder.CreateIndex(
                name: "IX_LabBatchSamplePanel_BatchType_SamplePanelId",
                table: "LabBatchSamplePanel",
                columns: new[] { "BatchType", "SamplePanelId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabBatchSamplePanel_LabBatchId_SamplePanelId",
                table: "LabBatchSamplePanel",
                columns: new[] { "LabBatchId", "SamplePanelId" },
                unique: true);
        }
    }
}
