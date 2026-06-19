using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class AddedApiKeyColumnsInClientTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LimsClientApiID",
                table: "Client",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LimsClientApiKey",
                table: "Client",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Client_LimsClientApiID",
                table: "Client",
                column: "LimsClientApiID",
                unique: true,
                filter: "[LimsClientApiID] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Client_LimsClientApiKey",
                table: "Client",
                column: "LimsClientApiKey",
                unique: true,
                filter: "[LimsClientApiKey] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Client_LimsClientApiID",
                table: "Client");

            migrationBuilder.DropIndex(
                name: "IX_Client_LimsClientApiKey",
                table: "Client");

            migrationBuilder.DropColumn(
                name: "LimsClientApiID",
                table: "Client");

            migrationBuilder.DropColumn(
                name: "LimsClientApiKey",
                table: "Client");
        }
    }
}
