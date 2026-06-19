using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class clientLicenseType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClientLicenseType");

            migrationBuilder.DropIndex(
                name: "IX_ClientLicense_ClientId",
                table: "ClientLicense");

            migrationBuilder.DropIndex(
                name: "IX_ClientLicense_LicenseNumber_StateId",
                table: "ClientLicense");

            migrationBuilder.DropIndex(
                name: "IX_ClientLicense_Name_ClientId",
                table: "ClientLicense");

            migrationBuilder.DropColumn(
                name: "LicenseType",
                table: "ClientLicense");

            migrationBuilder.AddColumn<int>(
                name: "ClientLicenseType",
                table: "ClientLicense",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_ClientLicense_LicenseNumber",
                table: "ClientLicense",
                column: "LicenseNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClientLicense_ClientId_ClientLicenseType",
                table: "ClientLicense",
                columns: new[] { "ClientId", "ClientLicenseType" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ClientLicense_LicenseNumber",
                table: "ClientLicense");

            migrationBuilder.DropIndex(
                name: "IX_ClientLicense_ClientId_ClientLicenseType",
                table: "ClientLicense");

            migrationBuilder.DropColumn(
                name: "ClientLicenseType",
                table: "ClientLicense");

            migrationBuilder.AddColumn<string>(
                name: "LicenseType",
                table: "ClientLicense",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "ClientLicenseType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    StateId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientLicenseType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClientLicenseType_State_StateId",
                        column: x => x.StateId,
                        principalTable: "State",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClientLicense_ClientId",
                table: "ClientLicense",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientLicense_LicenseNumber_StateId",
                table: "ClientLicense",
                columns: new[] { "LicenseNumber", "StateId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClientLicense_Name_ClientId",
                table: "ClientLicense",
                columns: new[] { "Name", "ClientId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClientLicenseType_StateId",
                table: "ClientLicenseType",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientLicenseType_Name_StateId",
                table: "ClientLicenseType",
                columns: new[] { "Name", "StateId" },
                unique: true);
        }
    }
}
