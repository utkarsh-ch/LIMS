using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class AddedCcColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CCLabLicenseId",
                table: "LabLicense",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CCLicenseId",
                table: "ClientStateLicense",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CcPrimaryAddressId",
                table: "Client",
                type: "int",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CCLabLicenseId",
                table: "LabLicense");

            migrationBuilder.DropColumn(
                name: "CCLicenseId",
                table: "ClientStateLicense");

            migrationBuilder.DropColumn(
                name: "CcPrimaryAddressId",
                table: "Client");
        }
    }
}
