using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class manualresults1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ManualCount",
                table: "ReplicateResult");

            migrationBuilder.DropColumn(
                name: "ManualPresence",
                table: "ReplicateResult");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ManualCount",
                table: "ReplicateResult",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ManualPresence",
                table: "ReplicateResult",
                type: "bit",
                nullable: true);
        }
    }
}
