using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class empty : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Loq",
                table: "InstrumentTypeAnalyteLoq",
                newName: "LOQ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LOQ",
                table: "InstrumentTypeAnalyteLoq",
                newName: "Loq");
        }
    }
}
