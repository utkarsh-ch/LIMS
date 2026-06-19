using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class QCValidationSchema4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QCPass",
                table: "AnalyticalBatchSample");

            migrationBuilder.AddColumn<string>(
                name: "QCStatus",
                table: "AnalyticalBatchSample",
                type: "nvarchar(50)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QCStatus",
                table: "AnalyticalBatchSample");

            migrationBuilder.AddColumn<bool>(
                name: "QCPass",
                table: "AnalyticalBatchSample",
                type: "bit",
                nullable: true);
        }
    }
}
