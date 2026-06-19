using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class alter_Client_ClientTypeId_Nullable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Client_ClientType_ClientTypeId",
                table: "Client");

            migrationBuilder.DropIndex(
                name: "IX_ClientStateLicense_LicenseNumber",
                table: "ClientStateLicense");

            migrationBuilder.DropIndex(
                name: "IX_Client_ClientTypeId",
                table: "Client");

            migrationBuilder.CreateIndex(
                name: "IX_ClientStateLicense_LicenseNumber",
                table: "ClientStateLicense",
                column: "LicenseNumber",
                unique: true,
                filter: "Deleted = 0");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ClientStateLicense_LicenseNumber",
                table: "ClientStateLicense");

            migrationBuilder.CreateIndex(
                name: "IX_ClientStateLicense_LicenseNumber",
                table: "ClientStateLicense",
                column: "LicenseNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Client_ClientTypeId",
                table: "Client",
                column: "ClientTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Client_ClientType_ClientTypeId",
                table: "Client",
                column: "ClientTypeId",
                principalTable: "ClientType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
