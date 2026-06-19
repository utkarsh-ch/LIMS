using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class AnSopControlSampleEnum : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AnalyticalBatchSampleId",
                table: "InstrumentSample",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "SopBatchPositionType",
                table: "AnalyticalBatchSopControlSample",
                type: "nvarchar(20)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentSample_AnalyticalBatchSampleId",
                table: "InstrumentSample",
                column: "AnalyticalBatchSampleId");

            migrationBuilder.AddForeignKey(
                name: "FK_InstrumentSample_AnalyticalBatchSample_AnalyticalBatchSampleId",
                table: "InstrumentSample",
                column: "AnalyticalBatchSampleId",
                principalTable: "AnalyticalBatchSample",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InstrumentSample_AnalyticalBatchSample_AnalyticalBatchSampleId",
                table: "InstrumentSample");

            migrationBuilder.DropIndex(
                name: "IX_InstrumentSample_AnalyticalBatchSampleId",
                table: "InstrumentSample");

            migrationBuilder.DropColumn(
                name: "AnalyticalBatchSampleId",
                table: "InstrumentSample");

            migrationBuilder.AlterColumn<int>(
                name: "SopBatchPositionType",
                table: "AnalyticalBatchSopControlSample",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)");
        }
    }
}
