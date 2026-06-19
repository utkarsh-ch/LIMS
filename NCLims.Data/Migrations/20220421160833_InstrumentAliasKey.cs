using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class InstrumentAliasKey : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_InstrumentTypeAnalyte",
                table: "InstrumentTypeAnalyte");

            migrationBuilder.AddPrimaryKey(
                name: "PK_InstrumentTypeAnalyte",
                table: "InstrumentTypeAnalyte",
                columns: new[] { "InstrumentTypeId", "AnalyteId", "AnalyteAlias" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_InstrumentTypeAnalyte",
                table: "InstrumentTypeAnalyte");

            migrationBuilder.AddPrimaryKey(
                name: "PK_InstrumentTypeAnalyte",
                table: "InstrumentTypeAnalyte",
                columns: new[] { "InstrumentTypeId", "AnalyteId" });
        }
    }
}
