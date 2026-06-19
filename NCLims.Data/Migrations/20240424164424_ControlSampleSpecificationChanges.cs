using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class ControlSampleSpecificationChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PrepBatchSopControlSample_PrepBatchSopId_TypeName",
                table: "PrepBatchSopControlSample");

            migrationBuilder.DropIndex(
                name: "IX_AnalyticalBatchSopControlSample_TypeName_AnalyticalBatchSopId",
                table: "AnalyticalBatchSopControlSample");

            migrationBuilder.DropColumn(
                name: "AliquotInfoRequired",
                table: "PrepBatchSopControlSample");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "PrepBatchSopControlSample");

            migrationBuilder.DropColumn(
                name: "SampleWeightRequired",
                table: "PrepBatchSopControlSample");

            migrationBuilder.DropColumn(
                name: "TypeName",
                table: "PrepBatchSopControlSample");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "AnalyticalBatchSopControlSample");

            migrationBuilder.DropColumn(
                name: "TypeName",
                table: "AnalyticalBatchSopControlSample");

            migrationBuilder.AddColumn<int>(
                name: "ControlSampleSpecificationId",
                table: "PrepBatchSopControlSample",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ControlSampleSpecificationId",
                table: "AnalyticalBatchSopControlSample",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ControlSampleSpecification",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ControlSampleType = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Category = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    AnalysisType = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    QAProperty = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    PassCriteria = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ControlSampleSpecification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ControlSampleSpecification_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PrepBatchSopControlSample_ControlSampleSpecificationId",
                table: "PrepBatchSopControlSample",
                column: "ControlSampleSpecificationId");

            migrationBuilder.CreateIndex(
                name: "IX_PrepBatchSopControlSample_PrepBatchSopId_ControlSampleSpecificationId",
                table: "PrepBatchSopControlSample",
                columns: new[] { "PrepBatchSopId", "ControlSampleSpecificationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticalBatchSopControlSample_ControlSampleSpecificationId_AnalyticalBatchSopId",
                table: "AnalyticalBatchSopControlSample",
                columns: new[] { "ControlSampleSpecificationId", "AnalyticalBatchSopId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ControlSampleSpecification_ControlSampleType_LabId",
                table: "ControlSampleSpecification",
                columns: new[] { "ControlSampleType", "LabId" });

            migrationBuilder.CreateIndex(
                name: "IX_ControlSampleSpecification_LabId",
                table: "ControlSampleSpecification",
                column: "LabId");

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyticalBatchSopControlSample_ControlSampleSpecification_ControlSampleSpecificationId",
                table: "AnalyticalBatchSopControlSample",
                column: "ControlSampleSpecificationId",
                principalTable: "ControlSampleSpecification",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PrepBatchSopControlSample_ControlSampleSpecification_ControlSampleSpecificationId",
                table: "PrepBatchSopControlSample",
                column: "ControlSampleSpecificationId",
                principalTable: "ControlSampleSpecification",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnalyticalBatchSopControlSample_ControlSampleSpecification_ControlSampleSpecificationId",
                table: "AnalyticalBatchSopControlSample");

            migrationBuilder.DropForeignKey(
                name: "FK_PrepBatchSopControlSample_ControlSampleSpecification_ControlSampleSpecificationId",
                table: "PrepBatchSopControlSample");

            migrationBuilder.DropTable(
                name: "ControlSampleSpecification");

            migrationBuilder.DropIndex(
                name: "IX_PrepBatchSopControlSample_ControlSampleSpecificationId",
                table: "PrepBatchSopControlSample");

            migrationBuilder.DropIndex(
                name: "IX_PrepBatchSopControlSample_PrepBatchSopId_ControlSampleSpecificationId",
                table: "PrepBatchSopControlSample");

            migrationBuilder.DropIndex(
                name: "IX_AnalyticalBatchSopControlSample_ControlSampleSpecificationId_AnalyticalBatchSopId",
                table: "AnalyticalBatchSopControlSample");

            migrationBuilder.DropColumn(
                name: "ControlSampleSpecificationId",
                table: "PrepBatchSopControlSample");

            migrationBuilder.DropColumn(
                name: "ControlSampleSpecificationId",
                table: "AnalyticalBatchSopControlSample");

            migrationBuilder.AddColumn<bool>(
                name: "AliquotInfoRequired",
                table: "PrepBatchSopControlSample",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "PrepBatchSopControlSample",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SampleWeightRequired",
                table: "PrepBatchSopControlSample",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "TypeName",
                table: "PrepBatchSopControlSample",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "AnalyticalBatchSopControlSample",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TypeName",
                table: "AnalyticalBatchSopControlSample",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PrepBatchSopControlSample_PrepBatchSopId_TypeName",
                table: "PrepBatchSopControlSample",
                columns: new[] { "PrepBatchSopId", "TypeName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticalBatchSopControlSample_TypeName_AnalyticalBatchSopId",
                table: "AnalyticalBatchSopControlSample",
                columns: new[] { "TypeName", "AnalyticalBatchSopId" },
                unique: true);
        }
    }
}
