using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class alter_Client_State_License_Unique_Filter_LicenseNumber : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ClientStateLicense_LicenseNumber",
                table: "ClientStateLicense");

            migrationBuilder.CreateIndex(
                name: "IX_ClientStateLicense_LicenseNumber",
                table: "ClientStateLicense",
                column: "LicenseNumber",
                unique: true,
                filter: "deleted = 0");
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
        }
    }
}
