using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class LabBatchSampleView22 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_LabBatchSamplePanel_StatusModifiedBy",
                table: "LabBatchSamplePanel",
                column: "StatusModifiedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_LabBatchSamplePanel_AspNetUsers_StatusModifiedBy",
                table: "LabBatchSamplePanel",
                column: "StatusModifiedBy",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LabBatchSamplePanel_AspNetUsers_StatusModifiedBy",
                table: "LabBatchSamplePanel");

            migrationBuilder.DropIndex(
                name: "IX_LabBatchSamplePanel_StatusModifiedBy",
                table: "LabBatchSamplePanel");
        }
    }
}
