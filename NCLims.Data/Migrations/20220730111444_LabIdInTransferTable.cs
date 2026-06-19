using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class LabIdInTransferTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LabId",
                table: "TransferMetrc",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TransferMetrc_LabId",
                table: "TransferMetrc",
                column: "LabId");

            migrationBuilder.AddForeignKey(
                name: "FK_TransferMetrc_Lab_LabId",
                table: "TransferMetrc",
                column: "LabId",
                principalTable: "Lab",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TransferMetrc_Lab_LabId",
                table: "TransferMetrc");

            migrationBuilder.DropIndex(
                name: "IX_TransferMetrc_LabId",
                table: "TransferMetrc");

            migrationBuilder.DropColumn(
                name: "LabId",
                table: "TransferMetrc");
        }
    }
}
