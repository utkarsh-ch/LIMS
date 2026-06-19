using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class ReplicateWithServingAndContainerInfo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ContainerSize", 
                table: "Sample", 
                newName: "ServingsPerContainer"
            );

            migrationBuilder.AlterColumn<double?>(
                name: "ServingsPerContainer", 
                table: "Sample", 
                type: "int", 
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ServingsPerContainer",
                table: "Sample");

            migrationBuilder.AddColumn<double>(
                name: "ContainerSize",
                table: "Sample",
                type: "float",
                nullable: true);
        }
    }
}
