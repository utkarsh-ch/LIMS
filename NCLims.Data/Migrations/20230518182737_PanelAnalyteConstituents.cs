using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class PanelAnalyteConstituents : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_PanelAnalyte",
                table: "PanelAnalyte");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "PanelAnalyte",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<bool>(
                name: "Active",
                table: "PanelAnalyte",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Deleted",
                table: "PanelAnalyte",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_PanelAnalyte",
                table: "PanelAnalyte",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "PanelAnalyteConstituent",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PanelAnalyteId = table.Column<int>(type: "int", nullable: false),
                    Weighting = table.Column<double>(type: "float", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PanelAnalyteConstituent", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PanelAnalyteConstituent_PanelAnalyte_PanelAnalyteId",
                        column: x => x.PanelAnalyteId,
                        principalTable: "PanelAnalyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PanelAnalyte_PanelId_AnalyteId",
                table: "PanelAnalyte",
                columns: new[] { "PanelId", "AnalyteId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PanelAnalyteConstituent_PanelAnalyteId",
                table: "PanelAnalyteConstituent",
                column: "PanelAnalyteId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PanelAnalyteConstituent");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PanelAnalyte",
                table: "PanelAnalyte");

            migrationBuilder.DropIndex(
                name: "IX_PanelAnalyte_PanelId_AnalyteId",
                table: "PanelAnalyte");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "PanelAnalyte");

            migrationBuilder.DropColumn(
                name: "Active",
                table: "PanelAnalyte");

            migrationBuilder.DropColumn(
                name: "Deleted",
                table: "PanelAnalyte");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PanelAnalyte",
                table: "PanelAnalyte",
                columns: new[] { "PanelId", "AnalyteId" });
        }
    }
}
