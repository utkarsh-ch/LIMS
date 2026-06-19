using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class serilogfixes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Manifest_MetrcManifestId_ClientId",
                table: "Manifest");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "SystemLog",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_Manifest_MetrcManifestId",
                table: "Manifest",
                column: "MetrcManifestId",
                unique: true,
                filter: "[MetrcManifestId] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Manifest_MetrcManifestId",
                table: "Manifest");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "SystemLog",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Manifest_MetrcManifestId_ClientId",
                table: "Manifest",
                columns: new[] { "MetrcManifestId", "ClientId" },
                unique: true,
                filter: "[MetrcManifestId] IS NOT NULL");
        }
    }
}
