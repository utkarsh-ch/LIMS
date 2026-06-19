using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class ManifestSampleTypeConfigg : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EffectiveOn",
                table: "ManifestSampleType");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ManifestSampleType",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<int>(
                name: "ModifiedBy",
                table: "ManifestSampleType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "ManifestSampleType",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "getutcdate()");

            migrationBuilder.AddColumn<byte[]>(
                name: "Rowversion",
                table: "ManifestSampleType",
                type: "rowversion",
                rowVersion: true,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ManifestSampleType");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "ManifestSampleType");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "ManifestSampleType");

            migrationBuilder.DropColumn(
                name: "Rowversion",
                table: "ManifestSampleType");

            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveOn",
                table: "ManifestSampleType",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
