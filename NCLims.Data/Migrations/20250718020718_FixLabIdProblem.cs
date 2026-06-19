using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixLabIdProblem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Keep this commented out but don't comment out the Down section.  This eliminates the phantom LabId problem.

            //migrationBuilder.DropForeignKey(
            //    name: "FK_AspNetUsers_Lab_LabId",
            //    table: "AspNetUsers");

            //migrationBuilder.DropIndex(
            //    name: "IX_AspNetUsers_LabId",
            //    table: "AspNetUsers");

            //migrationBuilder.DropColumn(
            //    name: "LabId",
            //    table: "AspNetUsers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LabId",
                table: "AspNetUsers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_LabId",
                table: "AspNetUsers",
                column: "LabId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Lab_LabId",
                table: "AspNetUsers",
                column: "LabId",
                principalTable: "Lab",
                principalColumn: "Id");
        }
    }
}
