using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class InstrumentLabAssets : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InstrumentTypeId",
                table: "SopField",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InstrumentId",
                table: "BatchObject",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SopField_InstrumentTypeId",
                table: "SopField",
                column: "InstrumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchObject_InstrumentId",
                table: "BatchObject",
                column: "InstrumentId");

            migrationBuilder.AddForeignKey(
                name: "FK_BatchObject_LabAsset_InstrumentId",
                table: "BatchObject",
                column: "InstrumentId",
                principalTable: "LabAsset",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SopField_InstrumentType_InstrumentTypeId",
                table: "SopField",
                column: "InstrumentTypeId",
                principalTable: "InstrumentType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BatchObject_LabAsset_InstrumentId",
                table: "BatchObject");

            migrationBuilder.DropForeignKey(
                name: "FK_SopField_InstrumentType_InstrumentTypeId",
                table: "SopField");

            migrationBuilder.DropIndex(
                name: "IX_SopField_InstrumentTypeId",
                table: "SopField");

            migrationBuilder.DropIndex(
                name: "IX_BatchObject_InstrumentId",
                table: "BatchObject");

            migrationBuilder.DropColumn(
                name: "InstrumentTypeId",
                table: "SopField");

            migrationBuilder.DropColumn(
                name: "InstrumentId",
                table: "BatchObject");
        }
    }
}
