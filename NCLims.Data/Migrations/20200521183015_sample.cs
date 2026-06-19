using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class sample : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Sample_MetrcBatchId",
                table: "Sample");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Sample_MetrcBatchId",
                table: "Sample",
                column: "MetrcBatchId",
                unique: true,
                filter: "[MetrcBatchId] IS NOT NULL");
        }
    }
}
