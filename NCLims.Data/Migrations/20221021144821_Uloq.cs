using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class Uloq : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Loq",
                table: "InstrumentTypeAnalyteLoq",
                newName: "InstrumentLLoq");

            migrationBuilder.AlterColumn<double>(
                name: "InstrumentLLoq",
                table: "InstrumentTypeAnalyteLoq",
                type: "float",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveOn",
                table: "InstrumentTypeAnalyteLoq",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<double>(
                name: "InstrumentULoq",
                table: "InstrumentTypeAnalyteLoq",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Retest",
                table: "InstrumentTypeAnalyteLoq",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveOn",
                table: "AnalyteStateFileFormat",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveOn",
                table: "AnalyteLimit",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Retest",
                table: "AnalyteLimit",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveOn",
                table: "AnalyteCoAFormat",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Retest",
                table: "AnalyteCoAFormat",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EffectiveOn",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropColumn(
                name: "InstrumentULoq",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropColumn(
                name: "Retest",
                table: "InstrumentTypeAnalyteLoq");

            migrationBuilder.DropColumn(
                name: "EffectiveOn",
                table: "AnalyteStateFileFormat");

            migrationBuilder.DropColumn(
                name: "EffectiveOn",
                table: "AnalyteLimit");

            migrationBuilder.DropColumn(
                name: "Retest",
                table: "AnalyteLimit");

            migrationBuilder.DropColumn(
                name: "EffectiveOn",
                table: "AnalyteCoAFormat");

            migrationBuilder.DropColumn(
                name: "Retest",
                table: "AnalyteCoAFormat");

            migrationBuilder.RenameColumn(
                name: "InstrumentLLoq",
                table: "InstrumentTypeAnalyteLoq",
                newName: "Loq");

            migrationBuilder.AlterColumn<double>(
                name: "Loq",
                table: "InstrumentTypeAnalyteLoq",
                type: "float",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "float",
                oldNullable: true);
        }
    }
}
