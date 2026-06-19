using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class RemoveNewBatchStuff : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BatchObject",
                schema: "newbatch");

            migrationBuilder.DropTable(
                name: "Batch",
                schema: "newbatch");

            migrationBuilder.DropTable(
                name: "LabAsset",
                schema: "newbatch");

            migrationBuilder.DropTable(
                name: "SopField",
                schema: "newbatch");

            migrationBuilder.DropTable(
                name: "LabAssetType",
                schema: "newbatch");

            migrationBuilder.DropTable(
                name: "SopBatch",
                schema: "newbatch");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "newbatch");

            migrationBuilder.CreateTable(
                name: "LabAssetType",
                schema: "newbatch",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Consumable = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    EffectiveUntil = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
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
                name: "SopBatch",
                schema: "newbatch",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    EffectiveUntil = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Slug = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Version = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    disc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InstrumentTypeId = table.Column<int>(type: "int", nullable: true),
                    DefaultDilution = table.Column<double>(type: "float", nullable: true),
                    DefaultExtractionVolume = table.Column<double>(type: "float", nullable: true),
                    MaxSamplesPerBatch = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SopBatch", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SopBatch_InstrumentType_InstrumentTypeId",
                        column: x => x.InstrumentTypeId,
                        principalTable: "InstrumentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SopBatch_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LabAsset",
                schema: "newbatch",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LabAssetTypeId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    EffectiveUntil = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Expiration = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabAsset", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabAsset_LabAssetType_LabAssetTypeId",
                        column: x => x.LabAssetTypeId,
                        principalSchema: "newbatch",
                        principalTable: "LabAssetType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Batch",
                schema: "newbatch",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicationUserId = table.Column<int>(type: "int", nullable: false),
                    BatchSopId = table.Column<int>(type: "int", nullable: false),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    BatchState = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    EffectiveUntil = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LabBatchId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    StartedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    disc = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Batch", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Batch_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Batch_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Batch_SopBatch_BatchSopId",
                        column: x => x.BatchSopId,
                        principalSchema: "newbatch",
                        principalTable: "SopBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SopField",
                schema: "newbatch",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchSopId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    EffectiveUntil = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FieldConstraint = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    StandardFieldType = table.Column<int>(type: "int", nullable: false),
                    disc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LabAssetTypeId = table.Column<int>(type: "int", nullable: true),
                    ApplicationRoleId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SopField", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SopField_AspNetRoles_ApplicationRoleId",
                        column: x => x.ApplicationRoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SopField_LabAssetType_LabAssetTypeId",
                        column: x => x.LabAssetTypeId,
                        principalSchema: "newbatch",
                        principalTable: "LabAssetType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SopField_SopBatch_BatchSopId",
                        column: x => x.BatchSopId,
                        principalSchema: "newbatch",
                        principalTable: "SopBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BatchObject",
                schema: "newbatch",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchId = table.Column<int>(type: "int", nullable: false),
                    SopFieldId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CellContents = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    EffectiveUntil = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ListOrder = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    disc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateTimeValue = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LabAssetId = table.Column<int>(type: "int", nullable: true),
                    TextValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicationUser = table.Column<int>(type: "int", nullable: true),
                    ApplicationUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BatchObject", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BatchObject_Batch_BatchId",
                        column: x => x.BatchId,
                        principalSchema: "newbatch",
                        principalTable: "Batch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BatchObject_LabAsset_LabAssetId",
                        column: x => x.LabAssetId,
                        principalSchema: "newbatch",
                        principalTable: "LabAsset",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BatchObject_SopField_SopFieldId",
                        column: x => x.SopFieldId,
                        principalSchema: "newbatch",
                        principalTable: "SopField",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Batch_ApplicationUserId",
                schema: "newbatch",
                table: "Batch",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Batch_BatchSopId",
                schema: "newbatch",
                table: "Batch",
                column: "BatchSopId");

            migrationBuilder.CreateIndex(
                name: "IX_Batch_LabBatchId_LabId",
                schema: "newbatch",
                table: "Batch",
                columns: new[] { "LabBatchId", "LabId" },
                unique: true,
                filter: "[LabBatchId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Batch_LabId",
                schema: "newbatch",
                table: "Batch",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchObject_BatchId",
                schema: "newbatch",
                table: "BatchObject",
                column: "BatchId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchObject_LabAssetId",
                schema: "newbatch",
                table: "BatchObject",
                column: "LabAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchObject_SopFieldId_BatchId",
                schema: "newbatch",
                table: "BatchObject",
                columns: new[] { "SopFieldId", "BatchId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabAsset_LabAssetTypeId",
                schema: "newbatch",
                table: "LabAsset",
                column: "LabAssetTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_LabAsset_Name_Expiration",
                schema: "newbatch",
                table: "LabAsset",
                columns: new[] { "Name", "Expiration" },
                unique: true,
                filter: "[Expiration] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabAssetType_LabId",
                schema: "newbatch",
                table: "LabAssetType",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_LabAssetType_Name_LabId",
                schema: "newbatch",
                table: "LabAssetType",
                columns: new[] { "Name", "LabId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SopBatch_InstrumentTypeId",
                schema: "newbatch",
                table: "SopBatch",
                column: "InstrumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SopBatch_LabId_Slug_Version",
                schema: "newbatch",
                table: "SopBatch",
                columns: new[] { "LabId", "Slug", "Version" });

            migrationBuilder.CreateIndex(
                name: "IX_SopField_ApplicationRoleId",
                schema: "newbatch",
                table: "SopField",
                column: "ApplicationRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_SopField_BatchSopId",
                schema: "newbatch",
                table: "SopField",
                column: "BatchSopId");

            migrationBuilder.CreateIndex(
                name: "IX_SopField_LabAssetTypeId",
                schema: "newbatch",
                table: "SopField",
                column: "LabAssetTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SopField_Name_BatchSopId",
                schema: "newbatch",
                table: "SopField",
                columns: new[] { "Name", "BatchSopId" },
                unique: true);
        }
    }
}
