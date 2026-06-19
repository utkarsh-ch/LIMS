using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace NCLims.Data.Migrations
{
    public partial class newbatch : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "newbatch");

            migrationBuilder.CreateTable(
                name: "LabAssetType",
                schema: "newbatch",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    EffectiveUntil = table.Column<DateTime>(nullable: false),
                    Name = table.Column<string>(maxLength: 150, nullable: false),
                    Consumable = table.Column<bool>(nullable: false),
                    LabId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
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
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    EffectiveUntil = table.Column<DateTime>(nullable: false),
                    Name = table.Column<string>(nullable: false),
                    Slug = table.Column<string>(nullable: false),
                    Version = table.Column<string>(nullable: false),
                    LabId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true),
                    disc = table.Column<string>(nullable: false),
                    InstrumentTypeId = table.Column<int>(nullable: true),
                    MaxSamplesPerBatch = table.Column<int>(nullable: true),
                    DefaultDilution = table.Column<double>(nullable: true),
                    DefaultExtractionVolume = table.Column<double>(nullable: true)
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
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    EffectiveUntil = table.Column<DateTime>(nullable: false),
                    Name = table.Column<string>(nullable: false),
                    Expiration = table.Column<DateTime>(nullable: true),
                    LabAssetTypeId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true)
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
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    EffectiveUntil = table.Column<DateTime>(nullable: false),
                    LabBatchId = table.Column<string>(nullable: true),
                    BatchState = table.Column<int>(nullable: false),
                    StartedOn = table.Column<DateTime>(nullable: false),
                    ApplicationUserId = table.Column<int>(nullable: false),
                    LabId = table.Column<int>(nullable: false),
                    BatchSopId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true),
                    disc = table.Column<string>(nullable: false)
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
                        name: "FK_Batch_SopBatch_BatchSopId",
                        column: x => x.BatchSopId,
                        principalSchema: "newbatch",
                        principalTable: "SopBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Batch_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SopField",
                schema: "newbatch",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    EffectiveUntil = table.Column<DateTime>(nullable: false),
                    Name = table.Column<string>(maxLength: 150, nullable: false),
                    Required = table.Column<bool>(nullable: false),
                    SheetLocation = table.Column<string>(nullable: true),
                    BatchSopId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true),
                    disc = table.Column<string>(nullable: false),
                    LabAssetTypeId = table.Column<int>(nullable: true),
                    ApplicationUserRoleId = table.Column<int>(nullable: true),
                    ApplicationUserRoleUserId = table.Column<int>(nullable: true),
                    ApplicationUserRoleRoleId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SopField", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SopField_LabAssetType_LabAssetTypeId",
                        column: x => x.LabAssetTypeId,
                        principalSchema: "newbatch",
                        principalTable: "LabAssetType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SopField_AspNetUserRoles_ApplicationUserRoleUserId_ApplicationUserRoleRoleId",
                        columns: x => new { x.ApplicationUserRoleUserId, x.ApplicationUserRoleRoleId },
                        principalTable: "AspNetUserRoles",
                        principalColumns: new[] { "UserId", "RoleId" },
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
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Active = table.Column<bool>(nullable: false),
                    Deleted = table.Column<bool>(nullable: false),
                    EffectiveUntil = table.Column<DateTime>(nullable: false),
                    CellContents = table.Column<string>(nullable: true),
                    SopFieldId = table.Column<int>(nullable: false),
                    ListOrder = table.Column<int>(nullable: false),
                    BatchId = table.Column<int>(nullable: false),
                    CreatedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(rowVersion: true, nullable: true),
                    disc = table.Column<string>(nullable: false),
                    DateTimeValue = table.Column<DateTime>(nullable: true),
                    LabAssetId = table.Column<int>(nullable: true),
                    TextValue = table.Column<string>(nullable: true),
                    ApplicationUserId = table.Column<int>(nullable: true),
                    ApplicationUser = table.Column<int>(nullable: true)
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
                name: "IX_Batch_LabId",
                schema: "newbatch",
                table: "Batch",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_Batch_LabBatchId_LabId",
                schema: "newbatch",
                table: "Batch",
                columns: new[] { "LabBatchId", "LabId" },
                unique: true,
                filter: "[LabBatchId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BatchObject_BatchId",
                schema: "newbatch",
                table: "BatchObject",
                column: "BatchId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchObject_SopFieldId_BatchId",
                schema: "newbatch",
                table: "BatchObject",
                columns: new[] { "SopFieldId", "BatchId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BatchObject_LabAssetId",
                schema: "newbatch",
                table: "BatchObject",
                column: "LabAssetId");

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
                name: "IX_SopField_LabAssetTypeId",
                schema: "newbatch",
                table: "SopField",
                column: "LabAssetTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SopField_ApplicationUserRoleUserId_ApplicationUserRoleRoleId",
                schema: "newbatch",
                table: "SopField",
                columns: new[] { "ApplicationUserRoleUserId", "ApplicationUserRoleRoleId" });

            migrationBuilder.CreateIndex(
                name: "IX_SopField_BatchSopId",
                schema: "newbatch",
                table: "SopField",
                column: "BatchSopId");

            migrationBuilder.CreateIndex(
                name: "IX_SopField_Name_BatchSopId",
                schema: "newbatch",
                table: "SopField",
                columns: new[] { "Name", "BatchSopId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BatchObject",
                schema: "newbatch");

            migrationBuilder.DropTable(
                name: "SopField",
                schema: "newbatch");

            migrationBuilder.DropTable(
                name: "Batch",
                schema: "newbatch");

            migrationBuilder.DropTable(
                name: "LabAsset",
                schema: "newbatch");

            migrationBuilder.DropTable(
                name: "SopBatch",
                schema: "newbatch");

            migrationBuilder.DropTable(
                name: "LabAssetType",
                schema: "newbatch");
        }
    }
}
