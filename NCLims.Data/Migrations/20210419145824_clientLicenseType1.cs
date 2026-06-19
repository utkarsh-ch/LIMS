using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class clientLicenseType1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ClientLicense_ClientId_ClientLicenseType",
                table: "ClientLicense");

            migrationBuilder.CreateIndex(
                name: "IX_ClientLicense_ClientId",
                table: "ClientLicense",
                column: "ClientId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ClientLicense_ClientId",
                table: "ClientLicense");

            migrationBuilder.CreateIndex(
                name: "IX_ClientLicense_ClientId_ClientLicenseType",
                table: "ClientLicense",
                columns: new[] { "ClientId", "ClientLicenseType" },
                unique: true);
        }
    }
}
