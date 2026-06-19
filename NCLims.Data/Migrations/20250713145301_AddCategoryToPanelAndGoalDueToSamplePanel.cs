using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryToPanelAndGoalDueToSamplePanel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "GoalDue",
                table: "SamplePanel",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Category",
                table: "Panel",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GoalDue",
                table: "SamplePanel");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Panel");
        }
    }
}
