using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class dbaName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DbaName",
                table: "Client",
                maxLength: 150,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ClientLicenseType",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    StateId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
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
                name: "IX_ClientLicense_LicenseNumber_StateId",
                table: "ClientLicense",
                columns: new[] { "LicenseNumber", "StateId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Client_DbaName_StateId",
                table: "Client",
                columns: new[] { "DbaName", "StateId" },
                unique: true,
                filter: "[DbaName] IS NOT NULL");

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClientLicenseType");

            migrationBuilder.DropIndex(
                name: "IX_ClientLicense_LicenseNumber_StateId",
                table: "ClientLicense");

            migrationBuilder.DropIndex(
                name: "IX_Client_DbaName_StateId",
                table: "Client");

            migrationBuilder.DropColumn(
                name: "DbaName",
                table: "Client");
        }
    }
}
