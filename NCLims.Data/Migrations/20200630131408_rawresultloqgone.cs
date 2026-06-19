using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class rawresultloqgone : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InstrumentLoq",
                table: "RawResult");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "InstrumentLoq",
                table: "RawResult",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
