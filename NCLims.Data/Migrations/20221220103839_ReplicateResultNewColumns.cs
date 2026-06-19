using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class ReplicateResultNewColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "DrySampleWeight",
                table: "ReplicateResult",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresMoistureContent",
                table: "ReplicateResult",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DrySampleWeight",
                table: "ReplicateResult");

            migrationBuilder.DropColumn(
                name: "RequiresMoistureContent",
                table: "ReplicateResult");
        }
    }
}
