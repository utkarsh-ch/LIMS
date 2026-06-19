using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class Fix_UserLab_UserDoC : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserLab_AspNetUserId",
                table: "UserLab");

            migrationBuilder.DropIndex(
                name: "IX_UserDoC_UserId",
                table: "UserDoC");

            migrationBuilder.CreateIndex(
                name: "IX_UserLab_AspNetUserId_LabId",
                table: "UserLab",
                columns: new[] { "AspNetUserId", "LabId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserDoC_UserId_DoCTypeId_EffectiveDate",
                table: "UserDoC",
                columns: new[] { "UserId", "DoCTypeId", "EffectiveDate" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserLab_AspNetUserId_LabId",
                table: "UserLab");

            migrationBuilder.DropIndex(
                name: "IX_UserDoC_UserId_DoCTypeId_EffectiveDate",
                table: "UserDoC");

            migrationBuilder.CreateIndex(
                name: "IX_UserLab_AspNetUserId",
                table: "UserLab",
                column: "AspNetUserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserDoC_UserId",
                table: "UserDoC",
                column: "UserId");
        }
    }
}
