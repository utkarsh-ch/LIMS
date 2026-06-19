using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class uniqueinstrumentalias : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_InstrumentTypeAnalyte_AnalyteAlias_InstrumentTypeId",
                table: "InstrumentTypeAnalyte",
                columns: new[] { "AnalyteAlias", "InstrumentTypeId" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InstrumentTypeAnalyte_AnalyteAlias_InstrumentTypeId",
                table: "InstrumentTypeAnalyte");
        }
    }
}
