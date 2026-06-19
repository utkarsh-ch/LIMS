using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class LabAssets1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "LabAssetType",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PreparedReagentLabAssetPurchasedReagentLabAsset",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PreparedReagentLabAssetId = table.Column<int>(type: "int", nullable: false),
                    PurchasedReagentLabAssetId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreparedReagentLabAssetPurchasedReagentLabAsset", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PreparedReagentLabAssetPurchasedReagentLabAsset_LabAsset_PreparedReagentLabAssetId",
                        column: x => x.PreparedReagentLabAssetId,
                        principalTable: "LabAsset",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PreparedReagentLabAssetPurchasedReagentLabAsset_LabAsset_PurchasedReagentLabAssetId",
                        column: x => x.PurchasedReagentLabAssetId,
                        principalTable: "LabAsset",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PreparedReagentLabAssetPurchasedReagentLabAsset_PreparedReagentLabAssetId",
                table: "PreparedReagentLabAssetPurchasedReagentLabAsset",
                column: "PreparedReagentLabAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_PreparedReagentLabAssetPurchasedReagentLabAsset_PurchasedReagentLabAssetId_PreparedReagentLabAssetId",
                table: "PreparedReagentLabAssetPurchasedReagentLabAsset",
                columns: new[] { "PurchasedReagentLabAssetId", "PreparedReagentLabAssetId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PreparedReagentLabAssetPurchasedReagentLabAsset");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "LabAssetType");
        }
    }
}
