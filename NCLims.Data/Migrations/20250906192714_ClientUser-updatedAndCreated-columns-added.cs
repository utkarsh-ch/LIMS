using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class ClientUserupdatedAndCreatedcolumnsadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ClientUser",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "ClientUser",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ClientUser");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "ClientUser");
        }
    }
}
