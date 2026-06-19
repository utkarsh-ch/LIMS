using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class LabAssets3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FieldAsset",
                table: "LabAsset");

            migrationBuilder.RenameColumn(
                name: "Vendor",
                table: "LabAsset",
                newName: "Manufacturer");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Manufacturer",
                table: "LabAsset",
                newName: "Vendor");

            migrationBuilder.AddColumn<bool>(
                name: "FieldAsset",
                table: "LabAsset",
                type: "bit",
                nullable: true);
        }
    }
}
