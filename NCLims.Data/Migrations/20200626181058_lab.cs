using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class lab : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UnitType",
                table: "InstrumentType");

            migrationBuilder.DropColumn(
                name: "Lab",
                table: "AnalyteCoAFormat");

            migrationBuilder.AlterColumn<string>(
                name: "Sop",
                table: "Panel",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PanelType",
                table: "Panel",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Units",
                table: "Panel",
                maxLength: 150,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyteCoAFormat_LabId",
                table: "AnalyteCoAFormat",
                column: "LabId");

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyteCoAFormat_Lab_LabId",
                table: "AnalyteCoAFormat",
                column: "LabId",
                principalTable: "Lab",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnalyteCoAFormat_Lab_LabId",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropIndex(
                name: "IX_AnalyteCoAFormat_LabId",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropColumn(
                name: "Units",
                table: "Panel");

            migrationBuilder.AlterColumn<string>(
                name: "Sop",
                table: "Panel",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PanelType",
                table: "Panel",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UnitType",
                table: "InstrumentType",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Lab",
                table: "AnalyteCoAFormat",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
