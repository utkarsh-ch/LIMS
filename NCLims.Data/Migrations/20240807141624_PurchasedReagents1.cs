using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class PurchasedReagents1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DBEnum_disc_Name",
                table: "DBEnum");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "DBEnum",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LabId",
                table: "DBEnum",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_DBEnum_disc_Name_LabId",
                table: "DBEnum",
                columns: new[] { "disc", "Name", "LabId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DBEnum_LabId",
                table: "DBEnum",
                column: "LabId");

            migrationBuilder.AddForeignKey(
                name: "FK_DBEnum_Lab_LabId",
                table: "DBEnum",
                column: "LabId",
                principalTable: "Lab",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DBEnum_Lab_LabId",
                table: "DBEnum");

            migrationBuilder.DropIndex(
                name: "IX_DBEnum_disc_Name_LabId",
                table: "DBEnum");

            migrationBuilder.DropIndex(
                name: "IX_DBEnum_LabId",
                table: "DBEnum");

            migrationBuilder.DropColumn(
                name: "LabId",
                table: "DBEnum");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "DBEnum",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.CreateIndex(
                name: "IX_DBEnum_disc_Name",
                table: "DBEnum",
                columns: new[] { "disc", "Name" },
                unique: true);
        }
    }
}
