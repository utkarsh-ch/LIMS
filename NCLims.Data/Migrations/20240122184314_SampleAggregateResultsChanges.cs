using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class SampleAggregateResultsChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ServiceResult",
                table: "SampleAnalyteAggregateResult",
                newName: "ServingResult");

            migrationBuilder.AddColumn<bool>(
                name: "CompleteResultSet",
                table: "SampleAnalyteAggregateResult",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompleteResultSet",
                table: "SampleAnalyteAggregateResult");

            migrationBuilder.RenameColumn(
                name: "ServingResult",
                table: "SampleAnalyteAggregateResult",
                newName: "ServiceResult");
        }
    }
}
