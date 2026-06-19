using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class alterLabAndSampleForCC : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ResultsSentToConfidentCannabis",
                table: "Sample",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "CcApiKey",
                table: "Lab",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CcSecretKey",
                table: "Lab",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResultsSentToConfidentCannabis",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "CcApiKey",
                table: "Lab");

            migrationBuilder.DropColumn(
                name: "CcSecretKey",
                table: "Lab");
        }
    }
}
