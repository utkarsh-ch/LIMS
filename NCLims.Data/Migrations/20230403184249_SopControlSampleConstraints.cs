using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class SopControlSampleConstraints : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PrepBatchSopControlSample_PrepBatchSopId_TypeName",
                table: "PrepBatchSopControlSample");

            migrationBuilder.AlterColumn<string>(
                name: "TypeName",
                table: "AnalyticalBatchSopControlSample",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PrepBatchSopControlSample_PrepBatchSopId_TypeName",
                table: "PrepBatchSopControlSample",
                columns: new[] { "PrepBatchSopId", "TypeName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticalBatchSopControlSample_TypeName_AnalyticalBatchSopId",
                table: "AnalyticalBatchSopControlSample",
                columns: new[] { "TypeName", "AnalyticalBatchSopId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PrepBatchSopControlSample_PrepBatchSopId_TypeName",
                table: "PrepBatchSopControlSample");

            migrationBuilder.DropIndex(
                name: "IX_AnalyticalBatchSopControlSample_TypeName_AnalyticalBatchSopId",
                table: "AnalyticalBatchSopControlSample");

            migrationBuilder.AlterColumn<string>(
                name: "TypeName",
                table: "AnalyticalBatchSopControlSample",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PrepBatchSopControlSample_PrepBatchSopId_TypeName",
                table: "PrepBatchSopControlSample",
                columns: new[] { "PrepBatchSopId", "TypeName" });
        }
    }
}
