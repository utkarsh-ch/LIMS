using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class PrepBatchSopControlSample1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Discriminator",
                table: "PrepBatchSopControlSample",
                newName: "disc");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "disc",
                table: "PrepBatchSopControlSample",
                newName: "Discriminator");
        }
    }
}
