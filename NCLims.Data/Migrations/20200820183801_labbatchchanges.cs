using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class labbatchchanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LabBatch_InstrumentType_InstrumentTypeId",
                table: "LabBatch");

            migrationBuilder.DropIndex(
                name: "IX_LabBatch_InstrumentTypeId",
                table: "LabBatch");

            migrationBuilder.DropColumn(
                name: "BatchStatus",
                table: "LabBatch");

            migrationBuilder.DropColumn(
                name: "InstrumentTypeId",
                table: "LabBatch");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BatchStatus",
                table: "LabBatch",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InstrumentTypeId",
                table: "LabBatch",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_LabBatch_InstrumentTypeId",
                table: "LabBatch",
                column: "InstrumentTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_LabBatch_InstrumentType_InstrumentTypeId",
                table: "LabBatch",
                column: "InstrumentTypeId",
                principalTable: "InstrumentType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
