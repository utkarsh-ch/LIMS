using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class AnBatchSopInstrumentTypeIdIsNullable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BatchSop_InstrumentType_InstrumentTypeId",
                table: "BatchSop");

            migrationBuilder.AddForeignKey(
                name: "FK_BatchSop_InstrumentType_InstrumentTypeId",
                table: "BatchSop",
                column: "InstrumentTypeId",
                principalTable: "InstrumentType",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BatchSop_InstrumentType_InstrumentTypeId",
                table: "BatchSop");

            migrationBuilder.AddForeignKey(
                name: "FK_BatchSop_InstrumentType_InstrumentTypeId",
                table: "BatchSop",
                column: "InstrumentTypeId",
                principalTable: "InstrumentType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
