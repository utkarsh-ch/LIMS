using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class LabLicenseSandboxColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ClientLicenseCategoryId",
                table: "LabLicense",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "SandBoxLicense",
                table: "LabLicense",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabLicense_ClientLicenseCategoryId",
                table: "LabLicense",
                column: "ClientLicenseCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_LabLicense_ClientLicenseCategory_ClientLicenseCategoryId",
                table: "LabLicense",
                column: "ClientLicenseCategoryId",
                principalTable: "ClientLicenseCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LabLicense_ClientLicenseCategory_ClientLicenseCategoryId",
                table: "LabLicense");

            migrationBuilder.DropIndex(
                name: "IX_LabLicense_ClientLicenseCategoryId",
                table: "LabLicense");

            migrationBuilder.DropColumn(
                name: "ClientLicenseCategoryId",
                table: "LabLicense");

            migrationBuilder.DropColumn(
                name: "SandBoxLicense",
                table: "LabLicense");
        }
    }
}
