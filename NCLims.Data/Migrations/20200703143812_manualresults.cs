using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class manualresults : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ManualCount",
                table: "ReplicateResult",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ManualPresence",
                table: "ReplicateResult",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ManualResult",
                table: "ReplicateResult",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ManualCount",
                table: "ReplicateResult");

            migrationBuilder.DropColumn(
                name: "ManualPresence",
                table: "ReplicateResult");

            migrationBuilder.DropColumn(
                name: "ManualResult",
                table: "ReplicateResult");
        }
    }
}
