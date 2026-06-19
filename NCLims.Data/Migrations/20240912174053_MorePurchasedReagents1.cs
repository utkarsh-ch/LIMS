using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class MorePurchasedReagents1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LabAssetType_Name_LabId",
                table: "LabAssetType");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "LabAssetType");

            migrationBuilder.AlterColumn<string>(
                name: "Category",
                table: "LabAssetType",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabAssetType_Category_SubCategory_SubSubCategory_LabId",
                table: "LabAssetType",
                columns: new[] { "Category", "SubCategory", "SubSubCategory", "LabId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LabAssetType_Category_SubCategory_SubSubCategory_LabId",
                table: "LabAssetType");

            migrationBuilder.AlterColumn<string>(
                name: "Category",
                table: "LabAssetType",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "LabAssetType",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_LabAssetType_Name_LabId",
                table: "LabAssetType",
                columns: new[] { "Name", "LabId" },
                unique: true);
        }
    }
}
