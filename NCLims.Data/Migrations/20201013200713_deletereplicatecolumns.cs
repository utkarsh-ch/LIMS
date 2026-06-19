using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class deletereplicatecolumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DilutedResult",
                table: "ReplicateResult");

            migrationBuilder.DropColumn(
                name: "WeightedResult",
                table: "ReplicateResult");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "DilutedResult",
                table: "ReplicateResult",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "WeightedResult",
                table: "ReplicateResult",
                type: "float",
                nullable: true);
        }
    }
}
