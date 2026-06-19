using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class QCValidationSchema3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QCPass",
                table: "AnalyticalBatchSampleAnalyteResult");

            migrationBuilder.AddColumn<string>(
                name: "QCStatus",
                table: "AnalyticalBatchSampleAnalyteResult",
                type: "nvarchar(50)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QCStatus",
                table: "AnalyticalBatchSampleAnalyteResult");

            migrationBuilder.AddColumn<bool>(
                name: "QCPass",
                table: "AnalyticalBatchSampleAnalyteResult",
                type: "bit",
                nullable: true);
        }
    }
}
