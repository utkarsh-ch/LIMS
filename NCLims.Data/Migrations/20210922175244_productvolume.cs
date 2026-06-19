using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class productvolume : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ClientLicenseType_StateId",
                table: "ClientLicenseType");

            migrationBuilder.AddColumn<double>(
                name: "ProductVolumeUl",
                table: "RawDataFile",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ClientLicenseType",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "ClientLicenseType",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "ClientLicenseType",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<byte[]>(
                name: "Rowversion",
                table: "ClientLicenseType",
                rowVersion: true,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClientLicenseType_StateId_Name",
                table: "ClientLicenseType",
                columns: new[] { "StateId", "Name" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ClientLicenseType_StateId_Name",
                table: "ClientLicenseType");

            migrationBuilder.DropColumn(
                name: "ProductVolumeUl",
                table: "RawDataFile");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ClientLicenseType");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "ClientLicenseType");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "ClientLicenseType");

            migrationBuilder.DropColumn(
                name: "Rowversion",
                table: "ClientLicenseType");

            migrationBuilder.CreateIndex(
                name: "IX_ClientLicenseType_StateId",
                table: "ClientLicenseType",
                column: "StateId");
        }
    }
}
