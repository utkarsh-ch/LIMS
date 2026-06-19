using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class ServingAndContainerLimits : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<double>(
                name: "Quantity",
                table: "Sample",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ContainerLimitMg",
                table: "AnalyteLimit",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ServingLimitMg",
                table: "AnalyteLimit",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContainerLimitMg",
                table: "AnalyteLimit");

            migrationBuilder.DropColumn(
                name: "ServingLimitMg",
                table: "AnalyteLimit");

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "Sample",
                type: "int",
                nullable: true,
                oldClrType: typeof(double),
                oldNullable: true);
        }
    }
}
