using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class alter_PotencyCategory_Unique_Index : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PotencyCategory_Name_StateId",
                table: "PotencyCategory");

            migrationBuilder.CreateIndex(
                name: "IX_PotencyCategory_Name_StateId",
                table: "PotencyCategory",
                columns: new[] { "Name", "StateId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PotencyCategory_Name_StateId",
                table: "PotencyCategory");

            migrationBuilder.CreateIndex(
                name: "IX_PotencyCategory_Name_StateId",
                table: "PotencyCategory",
                columns: new[] { "Name", "StateId" });
        }
    }
}
