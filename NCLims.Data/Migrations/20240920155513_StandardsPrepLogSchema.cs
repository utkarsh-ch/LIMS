using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class StandardsPrepLogSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PreparedReagentLabAssetPurchasedReagentLabAsset");

            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveOn",
                table: "BatchSop",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LabAssetTypeId",
                table: "BatchSop",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "disc",
                table: "Batch",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5);

            migrationBuilder.AddColumn<int>(
                name: "PreparedReagentLabAssetId",
                table: "Batch",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StandardsPrepLogBatchSopId",
                table: "Batch",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StandardsPrepLogSopId",
                table: "Batch",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BatchSop_LabAssetTypeId_EffectiveOn",
                table: "BatchSop",
                columns: new[] { "LabAssetTypeId", "EffectiveOn" },
                unique: true,
                filter: "[LabAssetTypeId] IS NOT NULL AND [EffectiveOn] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Batch_PreparedReagentLabAssetId",
                table: "Batch",
                column: "PreparedReagentLabAssetId",
                unique: true,
                filter: "[PreparedReagentLabAssetId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Batch_StandardsPrepLogBatchSopId",
                table: "Batch",
                column: "StandardsPrepLogBatchSopId");

            migrationBuilder.AddForeignKey(
                name: "FK_Batch_BatchSop_StandardsPrepLogBatchSopId",
                table: "Batch",
                column: "StandardsPrepLogBatchSopId",
                principalTable: "BatchSop",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Batch_LabAsset_PreparedReagentLabAssetId",
                table: "Batch",
                column: "PreparedReagentLabAssetId",
                principalTable: "LabAsset",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BatchSop_LabAssetType_LabAssetTypeId",
                table: "BatchSop",
                column: "LabAssetTypeId",
                principalTable: "LabAssetType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Batch_BatchSop_StandardsPrepLogBatchSopId",
                table: "Batch");

            migrationBuilder.DropForeignKey(
                name: "FK_Batch_LabAsset_PreparedReagentLabAssetId",
                table: "Batch");

            migrationBuilder.DropForeignKey(
                name: "FK_BatchSop_LabAssetType_LabAssetTypeId",
                table: "BatchSop");

            migrationBuilder.DropIndex(
                name: "IX_BatchSop_LabAssetTypeId_EffectiveOn",
                table: "BatchSop");

            migrationBuilder.DropIndex(
                name: "IX_Batch_PreparedReagentLabAssetId",
                table: "Batch");

            migrationBuilder.DropIndex(
                name: "IX_Batch_StandardsPrepLogBatchSopId",
                table: "Batch");

            migrationBuilder.DropColumn(
                name: "EffectiveOn",
                table: "BatchSop");

            migrationBuilder.DropColumn(
                name: "LabAssetTypeId",
                table: "BatchSop");

            migrationBuilder.DropColumn(
                name: "PreparedReagentLabAssetId",
                table: "Batch");

            migrationBuilder.DropColumn(
                name: "StandardsPrepLogBatchSopId",
                table: "Batch");

            migrationBuilder.DropColumn(
                name: "StandardsPrepLogSopId",
                table: "Batch");

            migrationBuilder.AlterColumn<string>(
                name: "disc",
                table: "Batch",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(8)",
                oldMaxLength: 8);

            migrationBuilder.CreateTable(
                name: "PreparedReagentLabAssetPurchasedReagentLabAsset",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PreparedReagentLabAssetId = table.Column<int>(type: "int", nullable: false),
                    PurchasedReagentLabAssetId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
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
    }
}
