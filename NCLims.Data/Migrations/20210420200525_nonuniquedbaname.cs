using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class nonuniquedbaname : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Client_DbaName_ClientTypeId_LabId",
                table: "Client");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Client_DbaName_ClientTypeId_LabId",
                table: "Client",
                columns: new[] { "DbaName", "ClientTypeId", "LabId" },
                unique: true,
                filter: "[DbaName] IS NOT NULL");
        }
    }
}
