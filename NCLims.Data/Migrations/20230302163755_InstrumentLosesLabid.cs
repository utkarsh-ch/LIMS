using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class InstrumentLosesLabid : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Instrument_Lab_LabId",
                table: "Instrument");

            migrationBuilder.DropIndex(
                name: "IX_Instrument_LabId",
                table: "Instrument");

            migrationBuilder.DropColumn(
                name: "LabId",
                table: "Instrument");

            migrationBuilder.AlterColumn<bool>(
                name: "Deleted",
                table: "PotencyTargetGroup",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "Active",
                table: "PotencyTargetGroup",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "Deleted",
                table: "PotencyTargetGroup",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "Active",
                table: "PotencyTargetGroup",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "LabId",
                table: "Instrument",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Instrument_LabId",
                table: "Instrument",
                column: "LabId");

            migrationBuilder.AddForeignKey(
                name: "FK_Instrument_Lab_LabId",
                table: "Instrument",
                column: "LabId",
                principalTable: "Lab",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
