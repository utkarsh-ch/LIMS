using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class ServingAndContainerResults : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "ContainerLimitMg",
                table: "SamplePanelAnalyte",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ContainerResult",
                table: "SamplePanelAnalyte",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ServingLimitMg",
                table: "SamplePanelAnalyte",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ServingResult",
                table: "SamplePanelAnalyte",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContainerLimitMg",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "ContainerResult",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "ServingLimitMg",
                table: "SamplePanelAnalyte");

            migrationBuilder.DropColumn(
                name: "ServingResult",
                table: "SamplePanelAnalyte");
        }
    }
}
