using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class LabDocumentSchemas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LabDocumentVersionId",
                table: "FileStorage",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LabDocument",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Folder = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    DocFormatType = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    disc = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    InstrumentId = table.Column<int>(type: "int", nullable: true),
                    LabAssetId = table.Column<int>(type: "int", nullable: true),
                    LabAssetTypeId = table.Column<int>(type: "int", nullable: true),
                    BatchSopId = table.Column<int>(type: "int", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabDocument", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabDocument_BatchSop_BatchSopId",
                        column: x => x.BatchSopId,
                        principalTable: "BatchSop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabDocument_Instrument_InstrumentId",
                        column: x => x.InstrumentId,
                        principalTable: "Instrument",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabDocument_LabAssetType_LabAssetTypeId",
                        column: x => x.LabAssetTypeId,
                        principalTable: "LabAssetType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabDocument_LabAsset_LabAssetId",
                        column: x => x.LabAssetId,
                        principalTable: "LabAsset",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabDocument_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LabDocumentVersion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Version = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    LabDocumentId = table.Column<int>(type: "int", nullable: false),
                    EffectiveOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabDocumentVersion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabDocumentVersion_LabDocument_LabDocumentId",
                        column: x => x.LabDocumentId,
                        principalTable: "LabDocument",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FileStorage_LabDocumentVersionId",
                table: "FileStorage",
                column: "LabDocumentVersionId",
                unique: true,
                filter: "[LabDocumentVersionId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabDocument_BatchSopId",
                table: "LabDocument",
                column: "BatchSopId");

            migrationBuilder.CreateIndex(
                name: "IX_LabDocument_InstrumentId",
                table: "LabDocument",
                column: "InstrumentId");

            migrationBuilder.CreateIndex(
                name: "IX_LabDocument_LabAssetId",
                table: "LabDocument",
                column: "LabAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_LabDocument_LabAssetTypeId",
                table: "LabDocument",
                column: "LabAssetTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_LabDocument_LabId",
                table: "LabDocument",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_LabDocumentVersion_LabDocumentId",
                table: "LabDocumentVersion",
                column: "LabDocumentId");

            migrationBuilder.AddForeignKey(
                name: "FK_FileStorage_LabDocumentVersion_LabDocumentVersionId",
                table: "FileStorage",
                column: "LabDocumentVersionId",
                principalTable: "LabDocumentVersion",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileStorage_LabDocumentVersion_LabDocumentVersionId",
                table: "FileStorage");

            migrationBuilder.DropTable(
                name: "LabDocumentVersion");

            migrationBuilder.DropTable(
                name: "LabDocument");

            migrationBuilder.DropIndex(
                name: "IX_FileStorage_LabDocumentVersionId",
                table: "FileStorage");

            migrationBuilder.DropColumn(
                name: "LabDocumentVersionId",
                table: "FileStorage");
        }
    }
}
