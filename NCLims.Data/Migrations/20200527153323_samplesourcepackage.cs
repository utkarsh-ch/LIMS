using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class samplesourcepackage : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MetrcBatchId",
                table: "Sample");

            migrationBuilder.AddColumn<string>(
                name: "SourcePackageId",
                table: "Sample",
                maxLength: 50,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SourcePackageId",
                table: "Sample");

            migrationBuilder.AddColumn<string>(
                name: "MetrcBatchId",
                table: "Sample",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }
    }
}
