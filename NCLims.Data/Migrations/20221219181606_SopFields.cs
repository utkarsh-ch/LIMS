using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class SopFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SopField",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Section = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Row = table.Column<int>(type: "int", nullable: false),
                    Column = table.Column<int>(type: "int", nullable: false),
                    BatchPropertyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Required = table.Column<bool>(type: "bit", nullable: false),
                    ReadOnly = table.Column<bool>(type: "bit", nullable: false),
                    BatchSopId = table.Column<int>(type: "int", nullable: false),
                    RequiredMessage = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    MinValueMessage = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    MaxValueMessage = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    RegexMessage = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    disc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DatePartOnly = table.Column<bool>(type: "bit", nullable: true),
                    LabAssetTypeId = table.Column<int>(type: "int", nullable: true),
                    MinDoubleValue = table.Column<double>(type: "float", nullable: true),
                    MaxDoubleValue = table.Column<double>(type: "float", nullable: true),
                    Precision = table.Column<int>(type: "int", nullable: true),
                    TableName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    VmPropertyName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    MinIntValue = table.Column<int>(type: "int", nullable: true),
                    MaxIntValue = table.Column<int>(type: "int", nullable: true),
                    ValidationRegex = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    MinLength = table.Column<int>(type: "int", nullable: true),
                    MaxLength = table.Column<int>(type: "int", nullable: true),
                    ApplicationRoleId = table.Column<int>(type: "int", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    EffectiveOn = table.Column<DateTime>(type: "datetime2", nullable: false)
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
                        name: "FK_SopField_BatchSop_BatchSopId",
                        column: x => x.BatchSopId,
                        principalTable: "BatchSop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SopField_LabAssetType_LabAssetTypeId",
                        column: x => x.LabAssetTypeId,
                        principalTable: "LabAssetType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SopField_ApplicationRoleId",
                table: "SopField",
                column: "ApplicationRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_SopField_BatchSopId_Row_Column_Section",
                table: "SopField",
                columns: new[] { "BatchSopId", "Row", "Column", "Section" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SopField_LabAssetTypeId",
                table: "SopField",
                column: "LabAssetTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SopField_Name_BatchSopId",
                table: "SopField",
                columns: new[] { "Name", "BatchSopId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SopField");
        }
    }
}
