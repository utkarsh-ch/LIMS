using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class fileparsing : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AnalystInitials",
                table: "RawDataFile",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AnalyzedOn",
                table: "RawDataFile",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "ReplicateNumber",
                table: "RawDataFile",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AnalystInitials",
                table: "RawDataFile");

            migrationBuilder.DropColumn(
                name: "AnalyzedOn",
                table: "RawDataFile");

            migrationBuilder.DropColumn(
                name: "ReplicateNumber",
                table: "RawDataFile");
        }
    }
}
