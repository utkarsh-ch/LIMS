using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class InstrumentFileChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InstrumentTypeId",
                table: "InstrumentFile",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_InstrumentFile_InstrumentTypeId",
                table: "InstrumentFile",
                column: "InstrumentTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_InstrumentFile_InstrumentType_InstrumentTypeId",
                table: "InstrumentFile",
                column: "InstrumentTypeId",
                principalTable: "InstrumentType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InstrumentFile_InstrumentType_InstrumentTypeId",
                table: "InstrumentFile");

            migrationBuilder.DropIndex(
                name: "IX_InstrumentFile_InstrumentTypeId",
                table: "InstrumentFile");

            migrationBuilder.DropColumn(
                name: "InstrumentTypeId",
                table: "InstrumentFile");
        }
    }
}
