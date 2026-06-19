using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddedInstrumentTypeLabDocument : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InstrumentTypeId",
                table: "LabDocument",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabDocument_InstrumentTypeId",
                table: "LabDocument",
                column: "InstrumentTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_LabDocument_InstrumentType_InstrumentTypeId",
                table: "LabDocument",
                column: "InstrumentTypeId",
                principalTable: "InstrumentType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LabDocument_InstrumentType_InstrumentTypeId",
                table: "LabDocument");

            migrationBuilder.DropIndex(
                name: "IX_LabDocument_InstrumentTypeId",
                table: "LabDocument");

            migrationBuilder.DropColumn(
                name: "InstrumentTypeId",
                table: "LabDocument");
        }
    }
}
