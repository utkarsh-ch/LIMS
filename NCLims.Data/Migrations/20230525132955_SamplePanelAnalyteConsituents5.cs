using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class SamplePanelAnalyteConsituents5 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveEndDate",
                table: "PanelAnalyteConstituent",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(9999, 12, 31, 23, 59, 59, 999, DateTimeKind.Unspecified).AddTicks(9999));

            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveStartDate",
                table: "PanelAnalyteConstituent",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EffectiveEndDate",
                table: "PanelAnalyteConstituent");

            migrationBuilder.DropColumn(
                name: "EffectiveStartDate",
                table: "PanelAnalyteConstituent");
        }
    }
}
