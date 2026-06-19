using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class excludesandquantity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Manifest_MetrcManifestId",
                table: "Manifest");

            migrationBuilder.AddColumn<bool>(
                name: "Exclude",
                table: "SamplePanel",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "Sample",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Exclude",
                table: "RawDataFile",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "MetrcManifestId",
                table: "Manifest",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Manifest_MetrcManifestId",
                table: "Manifest",
                column: "MetrcManifestId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Manifest_MetrcManifestId",
                table: "Manifest");

            migrationBuilder.DropColumn(
                name: "Exclude",
                table: "SamplePanel");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Sample");

            migrationBuilder.DropColumn(
                name: "Exclude",
                table: "RawDataFile");

            migrationBuilder.AlterColumn<string>(
                name: "MetrcManifestId",
                table: "Manifest",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 50);

            migrationBuilder.CreateIndex(
                name: "IX_Manifest_MetrcManifestId",
                table: "Manifest",
                column: "MetrcManifestId",
                unique: true,
                filter: "[MetrcManifestId] IS NOT NULL");
        }
    }
}
