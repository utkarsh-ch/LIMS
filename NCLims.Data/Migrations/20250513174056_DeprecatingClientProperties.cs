using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class DeprecatingClientProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Client_State_StateId",
                table: "Client");

            migrationBuilder.DropIndex(
                name: "IX_Client_StateId",
                table: "Client");

            migrationBuilder.DropColumn(
                name: "ClientTypeId",
                table: "Client");

            migrationBuilder.DropColumn(
                name: "Level",
                table: "Client");

            migrationBuilder.DropColumn(
                name: "License",
                table: "Client");

            migrationBuilder.DropColumn(
                name: "StateId",
                table: "Client");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "ClientLicenseCategory",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "ClientLicenseCategory",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClientTypeId",
                table: "Client",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Level",
                table: "Client",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "License",
                table: "Client",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StateId",
                table: "Client",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Client_StateId",
                table: "Client",
                column: "StateId");

            migrationBuilder.AddForeignKey(
                name: "FK_Client_State_StateId",
                table: "Client",
                column: "StateId",
                principalTable: "State",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
