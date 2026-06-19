using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class MorePurchasedReagents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LabAsset_LabAssetVendor_LabAssetVendorId",
                table: "LabAsset");

            migrationBuilder.DropIndex(
                name: "IX_DBEnum_disc_Name_LabId",
                table: "DBEnum");

            migrationBuilder.DropIndex(
                name: "IX_DBEnum_LabId",
                table: "DBEnum");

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
                name: "NumberOfCases",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "NumberOfItems",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "PartNumberNr",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "ReceivedOnTime",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "SDSLink",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "disc",
                table: "DBEnum");

            migrationBuilder.RenameColumn(
                name: "UnitOfMeasure",
                table: "LabAsset",
                newName: "StandardSolvent");

            migrationBuilder.RenameColumn(
                name: "TotalAmount",
                table: "LabAsset",
                newName: "PartNumber");

            migrationBuilder.AddColumn<string>(
                name: "SubCategory",
                table: "LabAssetType",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SubSubCategory",
                table: "LabAssetType",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "LabAsset",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConcUoM",
                table: "LabAsset",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Concentration",
                table: "LabAsset",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Quantity",
                table: "LabAsset",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QuantityUoM",
                table: "LabAsset",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "UnitSize",
                table: "LabAsset",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitSizeUoM",
                table: "LabAsset",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Enum",
                table: "DBEnum",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_DBEnum_LabId_Enum_Name",
                table: "DBEnum",
                columns: new[] { "LabId", "Enum", "Name" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_LabAsset_LabAssetVendor_LabAssetVendorId",
                table: "LabAsset",
                column: "LabAssetVendorId",
                principalTable: "LabAssetVendor",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LabAsset_LabAssetVendor_LabAssetVendorId",
                table: "LabAsset");

            migrationBuilder.DropIndex(
                name: "IX_DBEnum_LabId_Enum_Name",
                table: "DBEnum");

            migrationBuilder.DropColumn(
                name: "SubCategory",
                table: "LabAssetType");

            migrationBuilder.DropColumn(
                name: "SubSubCategory",
                table: "LabAssetType");

            migrationBuilder.DropColumn(
                name: "ConcUoM",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "Concentration",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "QuantityUoM",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "UnitSize",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "UnitSizeUoM",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "Enum",
                table: "DBEnum");

            migrationBuilder.RenameColumn(
                name: "StandardSolvent",
                table: "LabAsset",
                newName: "UnitOfMeasure");

            migrationBuilder.RenameColumn(
                name: "PartNumber",
                table: "LabAsset",
                newName: "TotalAmount");

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "LabAsset",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Amount",
                table: "LabAsset",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CoALink",
                table: "LabAsset",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemsPerCase",
                table: "LabAsset",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumberOfCases",
                table: "LabAsset",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumberOfItems",
                table: "LabAsset",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartNumberNr",
                table: "LabAsset",
                type: "nvarchar(250)",
                maxLength: 250,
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
                name: "disc",
                table: "DBEnum",
                type: "nvarchar(21)",
                maxLength: 21,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_DBEnum_disc_Name_LabId",
                table: "DBEnum",
                columns: new[] { "disc", "Name", "LabId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DBEnum_LabId",
                table: "DBEnum",
                column: "LabId");

            migrationBuilder.AddForeignKey(
                name: "FK_LabAsset_LabAssetVendor_LabAssetVendorId",
                table: "LabAsset",
                column: "LabAssetVendorId",
                principalTable: "LabAssetVendor",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
