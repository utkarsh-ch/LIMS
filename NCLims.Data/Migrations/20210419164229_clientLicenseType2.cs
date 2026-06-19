using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class clientLicenseType2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Client_DbaName_StateId",
                table: "Client");

            migrationBuilder.DropIndex(
                name: "IX_Client_Name_ClientTypeId",
                table: "Client");

            migrationBuilder.CreateIndex(
                name: "IX_Client_DbaName_ClientTypeId_LabId",
                table: "Client",
                columns: new[] { "DbaName", "ClientTypeId", "LabId" },
                unique: true,
                filter: "[DbaName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Client_Name_ClientTypeId_LabId",
                table: "Client",
                columns: new[] { "Name", "ClientTypeId", "LabId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Client_DbaName_ClientTypeId_LabId",
                table: "Client");

            migrationBuilder.DropIndex(
                name: "IX_Client_Name_ClientTypeId_LabId",
                table: "Client");

            migrationBuilder.CreateIndex(
                name: "IX_Client_DbaName_StateId",
                table: "Client",
                columns: new[] { "DbaName", "StateId" },
                unique: true,
                filter: "[DbaName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Client_Name_ClientTypeId",
                table: "Client",
                columns: new[] { "Name", "ClientTypeId" },
                unique: true);
        }
    }
}
