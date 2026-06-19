using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class NewSopFieldTypes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "DoubleValue",
                table: "BatchObject",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AnalyzedOn",
                table: "Batch",
                type: "datetime2",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DoubleValue",
                table: "BatchObject");

            migrationBuilder.DropColumn(
                name: "AnalyzedOn",
                table: "Batch");
        }
    }
}
