using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class alter_ReplicateResult_Servings : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "ContainerResult",
                table: "ReplicateResult",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ServingResult",
                table: "ReplicateResult",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContainerResult",
                table: "ReplicateResult");

            migrationBuilder.DropColumn(
                name: "ServingResult",
                table: "ReplicateResult");
        }
    }
}
