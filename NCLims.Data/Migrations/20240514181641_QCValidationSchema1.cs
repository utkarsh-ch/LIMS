using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class QCValidationSchema1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "QCFactor",
                table: "PrepBatchSopControlSample",
                newName: "QCFactor2");

            migrationBuilder.RenameColumn(
                name: "QAProperty",
                table: "ControlSampleSpecification",
                newName: "QCProperty");

            migrationBuilder.RenameColumn(
                name: "QCFactor",
                table: "AnalyticalBatchSopControlSample",
                newName: "QCFactor2");

            migrationBuilder.AddColumn<int>(
                name: "QCFactor1",
                table: "PrepBatchSopControlSample",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QCCondition",
                table: "ControlSampleSpecification",
                type: "nvarchar(50)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "QCFactor1",
                table: "AnalyticalBatchSopControlSample",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QCFactor1",
                table: "PrepBatchSopControlSample");

            migrationBuilder.DropColumn(
                name: "QCCondition",
                table: "ControlSampleSpecification");

            migrationBuilder.DropColumn(
                name: "QCFactor1",
                table: "AnalyticalBatchSopControlSample");

            migrationBuilder.RenameColumn(
                name: "QCFactor2",
                table: "PrepBatchSopControlSample",
                newName: "QCFactor");

            migrationBuilder.RenameColumn(
                name: "QCProperty",
                table: "ControlSampleSpecification",
                newName: "QAProperty");

            migrationBuilder.RenameColumn(
                name: "QCFactor2",
                table: "AnalyticalBatchSopControlSample",
                newName: "QCFactor");
        }
    }
}
