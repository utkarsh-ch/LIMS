using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddedDocumentTypeAndIndexesInLabDocumentTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LabDocumentVersion_LabDocumentId",
                table: "LabDocumentVersion");

            migrationBuilder.DropIndex(
                name: "IX_LabDocument_BatchSopId",
                table: "LabDocument");

            migrationBuilder.DropIndex(
                name: "IX_LabDocument_InstrumentId",
                table: "LabDocument");

            migrationBuilder.DropIndex(
                name: "IX_LabDocument_InstrumentTypeId",
                table: "LabDocument");

            migrationBuilder.DropIndex(
                name: "IX_LabDocument_LabAssetId",
                table: "LabDocument");

            migrationBuilder.DropIndex(
                name: "IX_LabDocument_LabAssetTypeId",
                table: "LabDocument");

            migrationBuilder.AddColumn<string>(
                name: "DocumentType",
                table: "LabDocument",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabDocumentVersion_EffectiveOn",
                table: "LabDocumentVersion",
                columns: new[] { "LabDocumentId", "EffectiveOn" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabDocument_BatchSopId_DocumentType_disc",
                table: "LabDocument",
                columns: new[] { "BatchSopId", "DocumentType", "disc" },
                unique: true,
                filter: "[BatchSopId] IS NOT NULL AND [DocumentType] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabDocument_InstrumentId_DocumentType_disc",
                table: "LabDocument",
                columns: new[] { "InstrumentId", "DocumentType", "disc" },
                unique: true,
                filter: "[InstrumentId] IS NOT NULL AND [DocumentType] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabDocument_InstrumentTypeId_DocumentType_disc",
                table: "LabDocument",
                columns: new[] { "InstrumentTypeId", "DocumentType", "disc" },
                unique: true,
                filter: "[InstrumentTypeId] IS NOT NULL AND [DocumentType] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabDocument_LabAssetId_DocumentType_disc",
                table: "LabDocument",
                columns: new[] { "LabAssetId", "DocumentType", "disc" },
                unique: true,
                filter: "[LabAssetId] IS NOT NULL AND [DocumentType] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabDocument_LabAssetTypeId_DocumentType_disc",
                table: "LabDocument",
                columns: new[] { "LabAssetTypeId", "DocumentType", "disc" },
                unique: true,
                filter: "[LabAssetTypeId] IS NOT NULL AND [DocumentType] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LabDocumentVersion_EffectiveOn",
                table: "LabDocumentVersion");

            migrationBuilder.DropIndex(
                name: "IX_LabDocument_BatchSopId_DocumentType_disc",
                table: "LabDocument");

            migrationBuilder.DropIndex(
                name: "IX_LabDocument_InstrumentId_DocumentType_disc",
                table: "LabDocument");

            migrationBuilder.DropIndex(
                name: "IX_LabDocument_InstrumentTypeId_DocumentType_disc",
                table: "LabDocument");

            migrationBuilder.DropIndex(
                name: "IX_LabDocument_LabAssetId_DocumentType_disc",
                table: "LabDocument");

            migrationBuilder.DropIndex(
                name: "IX_LabDocument_LabAssetTypeId_DocumentType_disc",
                table: "LabDocument");

            migrationBuilder.DropColumn(
                name: "DocumentType",
                table: "LabDocument");

            migrationBuilder.CreateIndex(
                name: "IX_LabDocumentVersion_LabDocumentId",
                table: "LabDocumentVersion",
                column: "LabDocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_LabDocument_BatchSopId",
                table: "LabDocument",
                column: "BatchSopId");

            migrationBuilder.CreateIndex(
                name: "IX_LabDocument_InstrumentId",
                table: "LabDocument",
                column: "InstrumentId");

            migrationBuilder.CreateIndex(
                name: "IX_LabDocument_InstrumentTypeId",
                table: "LabDocument",
                column: "InstrumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_LabDocument_LabAssetId",
                table: "LabDocument",
                column: "LabAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_LabDocument_LabAssetTypeId",
                table: "LabDocument",
                column: "LabAssetTypeId");
        }
    }
}
