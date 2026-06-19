using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class ReportFileTableChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReportFile_Sample_SampleId",
                table: "ReportFile");

            migrationBuilder.AlterColumn<int>(
                name: "SampleId",
                table: "ReportFile",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "ManifestId",
                table: "ReportFile",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManifestReportFolder",
                table: "Lab",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ReportFile_Sample_SampleId",
                table: "ReportFile",
                column: "SampleId",
                principalTable: "Sample",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReportFile_Sample_SampleId",
                table: "ReportFile");

            migrationBuilder.DropColumn(
                name: "ManifestId",
                table: "ReportFile");

            migrationBuilder.DropColumn(
                name: "ManifestReportFolder",
                table: "Lab");

            migrationBuilder.AlterColumn<int>(
                name: "SampleId",
                table: "ReportFile",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ReportFile_Sample_SampleId",
                table: "ReportFile",
                column: "SampleId",
                principalTable: "Sample",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
