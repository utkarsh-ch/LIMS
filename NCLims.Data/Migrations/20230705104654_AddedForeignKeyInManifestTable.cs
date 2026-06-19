using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class AddedForeignKeyInManifestTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Manifest_MetrcManifestId",
                table: "Manifest");

            migrationBuilder.CreateIndex(
                name: "IX_Manifest_StateId_MetrcManifestId",
                table: "Manifest",
                columns: new[] { "StateId", "MetrcManifestId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Manifest_State_StateId",
                table: "Manifest",
                column: "StateId",
                principalTable: "State",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Manifest_State_StateId",
                table: "Manifest");

            migrationBuilder.DropIndex(
                name: "IX_Manifest_StateId_MetrcManifestId",
                table: "Manifest");

            migrationBuilder.CreateIndex(
                name: "IX_Manifest_MetrcManifestId",
                table: "Manifest",
                column: "MetrcManifestId",
                unique: true);
        }
    }
}
