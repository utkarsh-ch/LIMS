using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddGoalDueToAssayRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "GoalDue",
                table: "AssayRequest",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GoalDue",
                table: "AssayRequest");
        }
    }
}
