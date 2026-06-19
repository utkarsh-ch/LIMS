using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class LabAssets : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LabAssetType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Specification = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    AssetType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    EffectiveOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabAssetType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabAssetType_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LabAsset",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NCTLId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LabAssetTypeId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    disc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OutOfService = table.Column<bool>(type: "bit", nullable: true),
                    Consumed = table.Column<bool>(type: "bit", maxLength: 150, nullable: true),
                    ExpiresOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    EffectiveOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabAsset", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabAsset_LabAssetType_LabAssetTypeId",
                        column: x => x.LabAssetTypeId,
                        principalTable: "LabAssetType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LabAsset_LabAssetTypeId",
                table: "LabAsset",
                column: "LabAssetTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_LabAsset_NCTLId_LabAssetTypeId",
                table: "LabAsset",
                columns: new[] { "NCTLId", "LabAssetTypeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabAssetType_LabId",
                table: "LabAssetType",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_LabAssetType_Name_LabId",
                table: "LabAssetType",
                columns: new[] { "Name", "LabId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LabAsset");

            migrationBuilder.DropTable(
                name: "LabAssetType");
        }
    }
}
