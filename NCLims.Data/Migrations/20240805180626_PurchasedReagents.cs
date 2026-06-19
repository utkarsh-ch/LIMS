using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class PurchasedReagents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Consumed",
                table: "LabAsset");

            migrationBuilder.AddColumn<string>(
                name: "StorageConditions",
                table: "LabAssetType",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Amount",
                table: "LabAsset",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CoALink",
                table: "LabAsset",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ItemsPerCase",
                table: "LabAsset",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LabAssetVendorId",
                table: "LabAsset",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LotNumber",
                table: "LabAsset",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "LabAsset",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumberOfItems",
                table: "LabAsset",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartNumberNr",
                table: "LabAsset",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PurchaseOrder",
                table: "LabAsset",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReceivedById",
                table: "LabAsset",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReceivedOn",
                table: "LabAsset",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ReceivedOnTime",
                table: "LabAsset",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SDSLink",
                table: "LabAsset",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "LabAsset",
                type: "nvarchar(50)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TotalAmount",
                table: "LabAsset",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitOfMeasure",
                table: "LabAsset",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DBEnum",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    disc = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DBEnum", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LabAssetVendor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Address1 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Address2 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    City = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    State = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Fax = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ContactName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Website = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LabAssetVendor", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabAssetVendor_Lab_LabId",
                        column: x => x.LabId,
                        principalTable: "Lab",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LabAsset_LabAssetVendorId",
                table: "LabAsset",
                column: "LabAssetVendorId");

            migrationBuilder.CreateIndex(
                name: "IX_LabAsset_ReceivedById",
                table: "LabAsset",
                column: "ReceivedById");

            migrationBuilder.CreateIndex(
                name: "IX_DBEnum_disc_Name",
                table: "DBEnum",
                columns: new[] { "disc", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabAssetVendor_LabId",
                table: "LabAssetVendor",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_LabAssetVendor_Name_LabId",
                table: "LabAssetVendor",
                columns: new[] { "Name", "LabId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_LabAsset_AspNetUsers_ReceivedById",
                table: "LabAsset",
                column: "ReceivedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LabAsset_LabAssetVendor_LabAssetVendorId",
                table: "LabAsset",
                column: "LabAssetVendorId",
                principalTable: "LabAssetVendor",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LabAsset_AspNetUsers_ReceivedById",
                table: "LabAsset");

            migrationBuilder.DropForeignKey(
                name: "FK_LabAsset_LabAssetVendor_LabAssetVendorId",
                table: "LabAsset");

            migrationBuilder.DropTable(
                name: "DBEnum");

            migrationBuilder.DropTable(
                name: "LabAssetVendor");

            migrationBuilder.DropIndex(
                name: "IX_LabAsset_LabAssetVendorId",
                table: "LabAsset");

            migrationBuilder.DropIndex(
                name: "IX_LabAsset_ReceivedById",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "StorageConditions",
                table: "LabAssetType");

            migrationBuilder.DropColumn(
                name: "Amount",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "CoALink",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "ItemsPerCase",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "LabAssetVendorId",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "LotNumber",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "NumberOfItems",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "PartNumberNr",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "PurchaseOrder",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "ReceivedById",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "ReceivedOn",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "ReceivedOnTime",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "SDSLink",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "TotalAmount",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "UnitOfMeasure",
                table: "LabAsset");

            migrationBuilder.AddColumn<bool>(
                name: "Consumed",
                table: "LabAsset",
                type: "bit",
                maxLength: 150,
                nullable: true);
        }
    }
}
