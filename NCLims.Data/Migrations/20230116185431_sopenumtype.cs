using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class sopenumtype : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SopEnum");

            migrationBuilder.AddColumn<int>(
                name: "SopEnumTypeId",
                table: "SopField",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SopEnumItemId",
                table: "BatchObject",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SopEnumItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SopEnumItem", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SopEnumType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SopEnumType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SopEnumTypeSopEnumItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchSopId = table.Column<int>(type: "int", nullable: false),
                    SopEnumTypeId = table.Column<int>(type: "int", nullable: false),
                    SopEnumItemId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    EffectiveOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SopEnumTypeSopEnumItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SopEnumTypeSopEnumItem_BatchSop_BatchSopId",
                        column: x => x.BatchSopId,
                        principalTable: "BatchSop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SopEnumTypeSopEnumItem_SopEnumItem_SopEnumItemId",
                        column: x => x.SopEnumItemId,
                        principalTable: "SopEnumItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SopEnumTypeSopEnumItem_SopEnumType_SopEnumTypeId",
                        column: x => x.SopEnumTypeId,
                        principalTable: "SopEnumType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SopField_SopEnumTypeId",
                table: "SopField",
                column: "SopEnumTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchObject_SopEnumItemId",
                table: "BatchObject",
                column: "SopEnumItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SopEnumItem_Name",
                table: "SopEnumItem",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SopEnumType_Name",
                table: "SopEnumType",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SopEnumTypeSopEnumItem_BatchSopId_SopEnumTypeId_SopEnumItemId",
                table: "SopEnumTypeSopEnumItem",
                columns: new[] { "BatchSopId", "SopEnumTypeId", "SopEnumItemId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SopEnumTypeSopEnumItem_SopEnumItemId",
                table: "SopEnumTypeSopEnumItem",
                column: "SopEnumItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SopEnumTypeSopEnumItem_SopEnumTypeId",
                table: "SopEnumTypeSopEnumItem",
                column: "SopEnumTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_BatchObject_SopEnumItem_SopEnumItemId",
                table: "BatchObject",
                column: "SopEnumItemId",
                principalTable: "SopEnumItem",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SopField_SopEnumType_SopEnumTypeId",
                table: "SopField",
                column: "SopEnumTypeId",
                principalTable: "SopEnumType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BatchObject_SopEnumItem_SopEnumItemId",
                table: "BatchObject");

            migrationBuilder.DropForeignKey(
                name: "FK_SopField_SopEnumType_SopEnumTypeId",
                table: "SopField");

            migrationBuilder.DropTable(
                name: "SopEnumTypeSopEnumItem");

            migrationBuilder.DropTable(
                name: "SopEnumItem");

            migrationBuilder.DropTable(
                name: "SopEnumType");

            migrationBuilder.DropIndex(
                name: "IX_SopField_SopEnumTypeId",
                table: "SopField");

            migrationBuilder.DropIndex(
                name: "IX_BatchObject_SopEnumItemId",
                table: "BatchObject");

            migrationBuilder.DropColumn(
                name: "SopEnumTypeId",
                table: "SopField");

            migrationBuilder.DropColumn(
                name: "SopEnumItemId",
                table: "BatchObject");

            migrationBuilder.CreateTable(
                name: "SopEnum",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchSopId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Value = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SopEnum", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SopEnum_BatchSop_BatchSopId",
                        column: x => x.BatchSopId,
                        principalTable: "BatchSop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SopEnum_BatchSopId",
                table: "SopEnum",
                column: "BatchSopId");

            migrationBuilder.CreateIndex(
                name: "IX_SopEnum_Name_Value_BatchSopId",
                table: "SopEnum",
                columns: new[] { "Name", "Value", "BatchSopId" },
                unique: true);
        }
    }
}
