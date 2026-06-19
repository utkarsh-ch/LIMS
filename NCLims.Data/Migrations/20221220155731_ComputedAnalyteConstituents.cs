using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class ComputedAnalyteConstituents : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ComputedAnalyteConstituent",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cas = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Weight = table.Column<double>(type: "float", nullable: false),
                    AnalyticalBatchSopAnalyteId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComputedAnalyteConstituent", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ComputedAnalyteConstituent_AnalyticalBatchSopAnalyte_AnalyticalBatchSopAnalyteId",
                        column: x => x.AnalyticalBatchSopAnalyteId,
                        principalTable: "AnalyticalBatchSopAnalyte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ComputedAnalyteConstituent_AnalyticalBatchSopAnalyteId_Cas",
                table: "ComputedAnalyteConstituent",
                columns: new[] { "AnalyticalBatchSopAnalyteId", "Cas" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ComputedAnalyteConstituent");
        }
    }
}
