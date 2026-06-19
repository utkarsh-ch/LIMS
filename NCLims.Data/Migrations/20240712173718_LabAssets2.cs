using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    /// <inheritdoc />
    public partial class LabAssets2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AssetOwnerId",
                table: "LabAsset",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CalibrationCoordinatorId",
                table: "LabAsset",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "FieldAsset",
                table: "LabAsset",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastCalibratedOn",
                table: "LabAsset",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "LabAsset",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Model",
                table: "LabAsset",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextCalibrationOn",
                table: "LabAsset",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PurchasedOn",
                table: "LabAsset",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RetireOn",
                table: "LabAsset",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SerialNr",
                table: "LabAsset",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vendor",
                table: "LabAsset",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LabAsset_AssetOwnerId",
                table: "LabAsset",
                column: "AssetOwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_LabAsset_CalibrationCoordinatorId",
                table: "LabAsset",
                column: "CalibrationCoordinatorId");

            migrationBuilder.AddForeignKey(
                name: "FK_LabAsset_AspNetUsers_AssetOwnerId",
                table: "LabAsset",
                column: "AssetOwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LabAsset_AspNetUsers_CalibrationCoordinatorId",
                table: "LabAsset",
                column: "CalibrationCoordinatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LabAsset_AspNetUsers_AssetOwnerId",
                table: "LabAsset");

            migrationBuilder.DropForeignKey(
                name: "FK_LabAsset_AspNetUsers_CalibrationCoordinatorId",
                table: "LabAsset");

            migrationBuilder.DropIndex(
                name: "IX_LabAsset_AssetOwnerId",
                table: "LabAsset");

            migrationBuilder.DropIndex(
                name: "IX_LabAsset_CalibrationCoordinatorId",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "AssetOwnerId",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "CalibrationCoordinatorId",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "FieldAsset",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "LastCalibratedOn",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "Model",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "NextCalibrationOn",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "PurchasedOn",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "RetireOn",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "SerialNr",
                table: "LabAsset");

            migrationBuilder.DropColumn(
                name: "Vendor",
                table: "LabAsset");
        }
    }
}
