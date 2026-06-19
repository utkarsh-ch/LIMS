using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class WaterActivityAwField : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GetSetAssayRequestId",
                table: "PrepBatchSample");

            migrationBuilder.AddColumn<double>(
                name: "WaterActivityAw",
                table: "PrepBatchSample",
                type: "float",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WaterActivityAw",
                table: "PrepBatchSample");

            migrationBuilder.AddColumn<int>(
                name: "GetSetAssayRequestId",
                table: "PrepBatchSample",
                type: "int",
                nullable: true);
        }
    }
}
