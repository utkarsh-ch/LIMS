using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class PanelGroupBaseFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "PanelGroup",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "PanelGroup",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "PanelGroup",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<byte[]>(
                name: "Rowversion",
                table: "PanelGroup",
                type: "rowversion",
                rowVersion: true,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "PanelGroup");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "PanelGroup");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "PanelGroup");

            migrationBuilder.DropColumn(
                name: "Rowversion",
                table: "PanelGroup");
        }
    }
}
