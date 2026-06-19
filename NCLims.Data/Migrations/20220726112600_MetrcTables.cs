using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCLims.Data.Migrations
{
    public partial class MetrcTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("delete from __EFMigrationsHistory where MigrationId='20220720174034_MetrcTables'");
            migrationBuilder.Sql("Drop table TransferPackageMetrc");
            migrationBuilder.Sql("Drop table TransferMetrc");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastFetchDateMetrc",
                table: "LabLicense",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TransferMetrc",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransferId = table.Column<int>(type: "int", nullable: false),
                    ManifestId = table.Column<int>(type: "int", nullable: true),
                    ManifestNumber = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ShipmentLicenseType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShipperFacilityLicenseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShipperFacilityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransporterFacilityLicenseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransporterFacilityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DriverName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DriverOccupationalLicenseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DriverVehicleLicenseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleMake = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleModel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleLicensePlateNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeliveryCount = table.Column<int>(type: "int", nullable: false),
                    ReceivedDeliveryCount = table.Column<int>(type: "int", nullable: false),
                    PackageCount = table.Column<int>(type: "int", nullable: false),
                    ReceivedPackageCount = table.Column<int>(type: "int", nullable: false),
                    ContainsPlantPackage = table.Column<bool>(type: "bit", nullable: false),
                    ContainsProductPackage = table.Column<bool>(type: "bit", nullable: false),
                    ContainsTradeSample = table.Column<bool>(type: "bit", nullable: false),
                    ContainsDonation = table.Column<bool>(type: "bit", nullable: false),
                    ContainsTestingSample = table.Column<bool>(type: "bit", nullable: false),
                    ContainsProductRequiresRemediation = table.Column<bool>(type: "bit", nullable: false),
                    ContainsRemediatedProductPackage = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDateTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedByUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModified = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeliveryId = table.Column<int>(type: "int", nullable: false),
                    RecipientFacilityLicenseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecipientFacilityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShipmentTypeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShipmentTransactionType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstimatedDepartureDateTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualDepartureDateTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstimatedArrivalDateTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualArrivalDateTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeliveryPackageCount = table.Column<int>(type: "int", nullable: false),
                    DeliveryReceivedPackageCount = table.Column<int>(type: "int", nullable: false),
                    ReceivedDateTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstimatedReturnDepartureDateTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualReturnDepartureDateTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstimatedReturnArrivalDateTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualReturnArrivalDateTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransferMetrc", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransferMetrc_Manifest_ManifestId",
                        column: x => x.ManifestId,
                        principalTable: "Manifest",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TransferPackageMetrc",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PackageId = table.Column<int>(type: "int", nullable: false),
                    TransferMetrcId = table.Column<int>(type: "int", nullable: false),
                    PackageLabel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PackageType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SourceHarvestNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SourcePackageLabels = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductCategoryName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemStrainName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemUnitCbdPercent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemUnitCbdContent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemUnitCbdContentUnitOfMeasureName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemUnitCbdContentDose = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemUnitCbdContentDoseUnitOfMeasureName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemUnitThcPercent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemUnitThcContent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemUnitThcContentUnitOfMeasureName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemUnitThcContentDose = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemUnitThcContentDoseUnitOfMeasureName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemUnitVolume = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemUnitVolumeUnitOfMeasureName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemUnitWeight = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemUnitWeightUnitOfMeasureName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemServingSize = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemSupplyDurationDays = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemUnitQuantity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemUnitQuantityUnitOfMeasureName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LabTestingState = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductionBatchNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsTradeSample = table.Column<bool>(type: "bit", nullable: false),
                    IsTradeSamplePersistent = table.Column<bool>(type: "bit", nullable: false),
                    SourcePackageIsTradeSample = table.Column<bool>(type: "bit", nullable: false),
                    IsDonation = table.Column<bool>(type: "bit", nullable: false),
                    SourcePackageIsDonation = table.Column<bool>(type: "bit", nullable: false),
                    IsTestingSample = table.Column<bool>(type: "bit", nullable: false),
                    ProductRequiresRemediation = table.Column<bool>(type: "bit", nullable: false),
                    ContainsRemediatedProduct = table.Column<bool>(type: "bit", nullable: false),
                    RemediationDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShipmentPackageState = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShippedQuantity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShippedUnitOfMeasureName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GrossUnitOfWeightName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReceivedQuantity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReceivedUnitOfMeasureName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    ModifiedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    Rowversion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransferPackageMetrc", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransferPackageMetrc_TransferMetrc_TransferMetrcId",
                        column: x => x.TransferMetrcId,
                        principalTable: "TransferMetrc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TransferMetrc_ManifestId",
                table: "TransferMetrc",
                column: "ManifestId",
                unique: true,
                filter: "[ManifestId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_TransferMetrc_ManifestNumber",
                table: "TransferMetrc",
                column: "ManifestNumber",
                unique: true,
                filter: "[ManifestNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_TransferPackageMetrc_TransferMetrcId",
                table: "TransferPackageMetrc",
                column: "TransferMetrcId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TransferPackageMetrc");

            migrationBuilder.DropTable(
                name: "TransferMetrc");

            migrationBuilder.DropColumn(
                name: "LastFetchDateMetrc",
                table: "LabLicense");
        }
    }
}
