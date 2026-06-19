using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class alter_Sample_Servings : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "ContainerSize",
                table: "Sample",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ServingSize",
                table: "Sample",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ServingUnit",
                table: "Sample",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContainerSize",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "ServingSize",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "ServingUnit",
                table: "Sample");
        }
    }
}
