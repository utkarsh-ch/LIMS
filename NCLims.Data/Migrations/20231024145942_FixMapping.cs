using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class FixMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_ManifestSampleTypePrepBatchSop_BatchSop_AnalyticalBatchSopId",
            //    table: "ManifestSampleTypePrepBatchSop");

            //migrationBuilder.DropColumn(
            //    name: "AnalyticalBatchSopId",
            //    table: "ManifestSampleTypePrepBatchSop");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<int>(
            //    name: "AnalyticalBatchSopId",
            //    table: "ManifestSampleTypePrepBatchSop",
            //    type: "int",
            //    nullable: true);

            //migrationBuilder.AddForeignKey(
            //    name: "FK_ManifestSampleTypePrepBatchSop_BatchSop_AnalyticalBatchSopId",
            //    table: "ManifestSampleTypePrepBatchSop",
            //    column: "AnalyticalBatchSopId",
            //    principalTable: "BatchSop",
            //    principalColumn: "Id");
        }
    }
}
