using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class ShippedQty : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Sample");

            migrationBuilder.AlterColumn<double>(
                name: "ShippedQty",
                table: "Sample",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ReceivedQty",
                table: "Sample",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReceivedQty",
                table: "Sample");

            migrationBuilder.AlterColumn<int>(
                name: "ShippedQty",
                table: "Sample",
                type: "int",
                nullable: true,
                oldClrType: typeof(double),
                oldNullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Quantity",
                table: "Sample",
                type: "float",
                nullable: true);
        }
    }
}
