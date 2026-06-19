using NCLims.Models;
using System;
using System.Collections.Generic;
using System.IO.Packaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.MetrcApi
{
    public class Transfer
    {
        public int Id { get; set; }
        public string ManifestNumber { get; set; }
        public string ShipmentLicenseType { get; set; }
        public string ShipperFacilityLicenseNumber { get; set; }
        public string ShipperFacilityName { get; set; }
        public string Name { get; set; }
        public string TransporterFacilityLicenseNumber { get; set; }
        public string TransporterFacilityName { get; set; }
        public string DriverName { get; set; }
        public string DriverOccupationalLicenseNumber { get; set; }
        public string DriverVehicleLicenseNumber { get; set; }
        public string VehicleMake { get; set; }
        public string VehicleModel { get; set; }
        public string VehicleLicensePlateNumber { get; set; }
        public int DeliveryCount { get; set; }
        public int ReceivedDeliveryCount { get; set; }
        public int PackageCount { get; set; }
        public int ReceivedPackageCount { get; set; }
        public bool ContainsPlantPackage { get; set; }
        public bool ContainsProductPackage { get; set; }
        public bool ContainsTradeSample { get; set; }
        public bool ContainsDonation { get; set; }
        public bool ContainsTestingSample { get; set; }
        public bool ContainsProductRequiresRemediation { get; set; }
        public bool ContainsRemediatedProductPackage { get; set; }
        public string CreatedDateTime { get; set; }
        public string CreatedByUserName { get; set; }
        public string LastModified { get; set; }
        public int DeliveryId { get; set; }
        public string RecipientFacilityLicenseNumber { get; set; }
        public string RecipientFacilityName { get; set; }
        public string ShipmentTypeName { get; set; }
        public string ShipmentTransactionType { get; set; }
        public string EstimatedDepartureDateTime { get; set; }
        public string ActualDepartureDateTime { get; set; }
        public string EstimatedArrivalDateTime { get; set; }
        public string ActualArrivalDateTime { get; set; }
        public int DeliveryPackageCount { get; set; }
        public int DeliveryReceivedPackageCount { get; set; }
        public string ReceivedDateTime { get; set; }
        public string EstimatedReturnDepartureDateTime { get; set; }
        public string ActualReturnDepartureDateTime { get; set; }
        public string EstimatedReturnArrivalDateTime { get; set; }
        public string ActualReturnArrivalDateTime { get; set; }
        public bool IsVoided { get; set; }

    }

    public static class TransferMetrcExtension
    {
        public static TransferMetrc Map(this TransferMetrc transferMetrc, Transfer transfer, List<Package> packages, List<RequiredLabTestBatch> labTestBatches, int labId, List<PackageDetail> packageDetails = null, List<TransporterDetail> delieveryDetails = null)
        {
            transferMetrc.LabId = labId;
            transferMetrc.TransferId = transfer.Id;
            transferMetrc.ManifestNumber = transfer.ManifestNumber;
            transferMetrc.ShipmentLicenseType = transfer.ShipmentLicenseType;
            transferMetrc.ShipperFacilityLicenseNumber = transfer.ShipperFacilityLicenseNumber;
            transferMetrc.ShipperFacilityName = transfer.ShipperFacilityName;
            transferMetrc.Name = transfer.Name;
            transferMetrc.TransporterFacilityLicenseNumber = transfer.TransporterFacilityLicenseNumber;
            transferMetrc.TransporterFacilityName = transfer.TransporterFacilityName;
            transferMetrc.DriverName = transfer.DriverName;
            transferMetrc.DriverOccupationalLicenseNumber = transfer.DriverOccupationalLicenseNumber;
            transferMetrc.DriverVehicleLicenseNumber = transfer.DriverVehicleLicenseNumber;
            transferMetrc.VehicleMake = transfer.VehicleMake;
            transferMetrc.VehicleModel = transfer.VehicleModel;
            transferMetrc.VehicleLicensePlateNumber = transfer.VehicleLicensePlateNumber;
            transferMetrc.DeliveryCount = transfer.DeliveryCount;
            transferMetrc.ReceivedDeliveryCount = transfer.ReceivedDeliveryCount;
            transferMetrc.PackageCount = transfer.PackageCount;
            transferMetrc.ReceivedPackageCount = transfer.ReceivedPackageCount;
            transferMetrc.ContainsPlantPackage = transfer.ContainsPlantPackage;
            transferMetrc.ContainsProductPackage = transfer.ContainsProductPackage;
            transferMetrc.ContainsTradeSample = transfer.ContainsTradeSample;
            transferMetrc.ContainsDonation = transfer.ContainsDonation;
            transferMetrc.ContainsTestingSample = transfer.ContainsTestingSample;
            transferMetrc.ContainsProductRequiresRemediation = transfer.ContainsProductRequiresRemediation;
            transferMetrc.ContainsRemediatedProductPackage = transfer.ContainsRemediatedProductPackage;
            transferMetrc.CreatedDateTime = transfer.CreatedDateTime;
            transferMetrc.CreatedByUserName = transfer.CreatedByUserName;
            transferMetrc.LastModified = transfer.LastModified;
            transferMetrc.DeliveryId = transfer.DeliveryId;
            transferMetrc.RecipientFacilityLicenseNumber = transfer.RecipientFacilityLicenseNumber;
            transferMetrc.RecipientFacilityName = transfer.RecipientFacilityName;
            transferMetrc.ShipmentTypeName = transfer.ShipmentTypeName;
            transferMetrc.ShipmentTransactionType = transfer.ShipmentTransactionType;
            transferMetrc.EstimatedDepartureDateTime = transfer.EstimatedDepartureDateTime;
            transferMetrc.ActualDepartureDateTime = transfer.ActualDepartureDateTime;
            transferMetrc.EstimatedArrivalDateTime = transfer.EstimatedArrivalDateTime;
            transferMetrc.ActualArrivalDateTime = transfer.ActualArrivalDateTime;
            transferMetrc.DeliveryPackageCount = transfer.DeliveryPackageCount;
            transferMetrc.DeliveryReceivedPackageCount = transfer.DeliveryReceivedPackageCount;
            transferMetrc.ReceivedDateTime = transfer.ReceivedDateTime;
            transferMetrc.EstimatedReturnDepartureDateTime = transfer.EstimatedReturnDepartureDateTime;
            transferMetrc.ActualReturnDepartureDateTime = transfer.ActualReturnDepartureDateTime;
            transferMetrc.EstimatedReturnArrivalDateTime = transfer.EstimatedReturnArrivalDateTime;
            transferMetrc.ActualReturnArrivalDateTime = transfer.ActualReturnArrivalDateTime;
            transferMetrc.Status = transferMetrc.Status != TransferMetrcStatusEnum.Received ? TransferMetrcStatusEnum.InTransit : transferMetrc.Status;
            transferMetrc.CreatedOn = DateTime.Now;

            int order = 0;
            foreach (var package in packages)
            {
                var transferPackageMetrc = transferMetrc.TransferPackages.SingleOrDefault(t => t.PackageId == package.PackageId);
                if (transferPackageMetrc == null)
                {
                    transferPackageMetrc = new TransferPackageMetrc();
                }

                transferPackageMetrc.SortOrder = order++;
                transferPackageMetrc.PackageId = package.PackageId;
                transferPackageMetrc.PackageLabel = package.PackageLabel;
                transferPackageMetrc.PackageType = package.PackageType;
                transferPackageMetrc.SourceHarvestNames = package.SourceHarvestNames;
                transferPackageMetrc.SourcePackageLabels = package.SourcePackageLabels;
                transferPackageMetrc.ProductName = package.ProductName;
                transferPackageMetrc.ProductCategoryName = package.ProductCategoryName;
                transferPackageMetrc.ItemStrainName = package.ItemStrainName;
                transferPackageMetrc.ItemUnitCbdPercent = package.ItemUnitCbdPercent;
                transferPackageMetrc.ItemUnitCbdContent = package.ItemUnitCbdContent;
                transferPackageMetrc.ItemUnitCbdContentUnitOfMeasureName = package.ItemUnitCbdContentUnitOfMeasureName;
                transferPackageMetrc.ItemUnitCbdContentDoseUnitOfMeasureName = package.ItemUnitCbdContentDoseUnitOfMeasureName;
                transferPackageMetrc.ItemUnitThcPercent = package.ItemUnitThcPercent;
                transferPackageMetrc.ItemUnitThcContent = package.ItemUnitThcContent;
                transferPackageMetrc.ItemUnitThcContentUnitOfMeasureName = package.ItemUnitThcContentUnitOfMeasureName;
                transferPackageMetrc.ItemUnitThcContentDose = package.ItemUnitThcContentDose;
                transferPackageMetrc.ItemUnitThcContentDoseUnitOfMeasureName = package.ItemUnitThcContentDoseUnitOfMeasureName;
                transferPackageMetrc.ItemUnitVolume = package.ItemUnitVolume;
                transferPackageMetrc.ItemUnitVolumeUnitOfMeasureName = package.ItemUnitVolumeUnitOfMeasureName;
                transferPackageMetrc.ItemUnitWeight = package.ItemUnitWeight;
                transferPackageMetrc.ItemUnitWeightUnitOfMeasureName = package.ItemUnitWeightUnitOfMeasureName;
                transferPackageMetrc.ItemServingSize = package.ItemServingSize;
                transferPackageMetrc.ItemSupplyDurationDays = package.ItemSupplyDurationDays;
                transferPackageMetrc.ItemUnitQuantity = package.ItemUnitQuantity;
                transferPackageMetrc.ItemUnitQuantityUnitOfMeasureName = package.ItemUnitQuantityUnitOfMeasureName;
                transferPackageMetrc.LabTestingState = package.LabTestingState;
                transferPackageMetrc.ProductionBatchNumber = package.ProductionBatchNumber;
                transferPackageMetrc.IsTradeSample = package.IsTradeSample;
                transferPackageMetrc.IsTradeSamplePersistent = package.IsTradeSamplePersistent;
                transferPackageMetrc.SourcePackageIsTradeSample = package.SourcePackageIsTradeSample;
                transferPackageMetrc.IsDonation = package.IsDonation;
                transferPackageMetrc.SourcePackageIsDonation = package.SourcePackageIsDonation;
                transferPackageMetrc.IsTestingSample = package.IsTestingSample;
                transferPackageMetrc.ProductRequiresRemediation = package.ProductRequiresRemediation;
                transferPackageMetrc.ContainsRemediatedProduct = package.ContainsRemediatedProduct;
                transferPackageMetrc.RemediationDate = package.RemediationDate;
                transferPackageMetrc.ShipmentPackageState = package.ShipmentPackageState;
                transferPackageMetrc.ShippedQuantity = package.ShippedQuantity;
                transferPackageMetrc.ShippedUnitOfMeasureName = package.ShippedUnitOfMeasureName;
                transferPackageMetrc.GrossUnitOfWeightName = package.GrossUnitOfWeightName;
                transferPackageMetrc.ReceivedQuantity = package.ReceivedQuantity;
                transferPackageMetrc.ReceivedUnitOfMeasureName = package.ReceivedUnitOfMeasureName;

                if (packageDetails != null)
                    transferPackageMetrc.OriginalPackageQuantity = packageDetails.SingleOrDefault(p => p.Id == package.PackageId)?.OriginalPackageQuantity;

                foreach (var test in labTestBatches.Where(p => p.PackageId == package.PackageId))
                {
                    var anyTestExists = transferPackageMetrc.RequiredLabTestBatches.SingleOrDefault(t => t.PackageId == test.PackageId && t.LabTestBatchId == test.LabTestBatchId);
                    if (anyTestExists == null)
                    {
                        var testBatch = new TransferPackageLabTestBatchMetrc();
                        testBatch.PackageId = test.PackageId;
                        testBatch.LabTestBatchId = test.LabTestBatchId;
                        testBatch.LabTestBatchName = test.LabTestBatchName;

                        transferPackageMetrc.RequiredLabTestBatches.Add(testBatch);
                    }
                }

                if (transferPackageMetrc.Id == 0)
                    transferMetrc.TransferPackages.Add(transferPackageMetrc);

            }

            foreach (var transporterDetail in delieveryDetails)
            {
                var transferMetrcTransporterDetails = transferMetrc.TransporterDetails.SingleOrDefault(t => t.TransferMetrcId == transferMetrc.Id && t.DriverVehicleLicenseNumber == transporterDetail.DriverVehicleLicenseNumber && t.VehicleLicensePlateNumber == transporterDetail.VehicleLicensePlateNumber);
                if (transferMetrcTransporterDetails == null)
                {
                    transferMetrcTransporterDetails = new TransferMetrcTransporterDetails();
                }

                transferMetrcTransporterDetails.TransferMetrcId = transferMetrc.Id;
                transferMetrcTransporterDetails.Active = true;
                transferMetrcTransporterDetails.Deleted = false;
                transferMetrcTransporterDetails.ActualDriverStartDateTime = transporterDetail.ActualDriverStartDateTime;
                transferMetrcTransporterDetails.DriverLayoverLeg = transporterDetail.DriverLayoverLeg;
                transferMetrcTransporterDetails.VehicleLicensePlateNumber = transporterDetail.VehicleLicensePlateNumber;
                transferMetrcTransporterDetails.DriverVehicleLicenseNumber = transporterDetail.DriverVehicleLicenseNumber;
                transferMetrcTransporterDetails.DriverName = transporterDetail.DriverName;
                transferMetrcTransporterDetails.DriverOccupationalLicenseNumber = transporterDetail.DriverOccupationalLicenseNumber;
                transferMetrcTransporterDetails.VehicleModel = transporterDetail.VehicleModel;
                transferMetrcTransporterDetails.VehicleMake = transporterDetail.VehicleMake;

                if (transferMetrcTransporterDetails.Id == 0)
                    transferMetrc.TransporterDetails.Add(transferMetrcTransporterDetails);
            }
            return transferMetrc;
        }
        public static TransferMetrc Map(this TransferMetrc transferMetrc, List<Package> packages, List<RequiredLabTestBatch> labTestBatches, int labId)
        {
            int order = 0;
            foreach (var package in packages)
            {
                var transferPackageMetrc = transferMetrc.TransferPackages.SingleOrDefault(t => t.PackageId == package.PackageId);
                if (transferPackageMetrc == null)
                {
                    transferPackageMetrc = new TransferPackageMetrc();
                }

                transferPackageMetrc.SortOrder = order++;
                transferPackageMetrc.PackageId = package.PackageId;
                transferPackageMetrc.PackageLabel = package.PackageLabel;
                transferPackageMetrc.PackageType = package.PackageType;
                transferPackageMetrc.SourceHarvestNames = package.SourceHarvestNames;
                transferPackageMetrc.SourcePackageLabels = package.SourcePackageLabels;
                transferPackageMetrc.ProductName = package.ProductName;
                transferPackageMetrc.ProductCategoryName = package.ProductCategoryName;
                transferPackageMetrc.ItemStrainName = package.ItemStrainName;
                transferPackageMetrc.ItemUnitCbdPercent = package.ItemUnitCbdPercent;
                transferPackageMetrc.ItemUnitCbdContent = package.ItemUnitCbdContent;
                transferPackageMetrc.ItemUnitCbdContentUnitOfMeasureName = package.ItemUnitCbdContentUnitOfMeasureName;
                transferPackageMetrc.ItemUnitCbdContentDoseUnitOfMeasureName = package.ItemUnitCbdContentDoseUnitOfMeasureName;
                transferPackageMetrc.ItemUnitThcPercent = package.ItemUnitThcPercent;
                transferPackageMetrc.ItemUnitThcContent = package.ItemUnitThcContent;
                transferPackageMetrc.ItemUnitThcContentUnitOfMeasureName = package.ItemUnitThcContentUnitOfMeasureName;
                transferPackageMetrc.ItemUnitThcContentDose = package.ItemUnitThcContentDose;
                transferPackageMetrc.ItemUnitThcContentDoseUnitOfMeasureName = package.ItemUnitThcContentDoseUnitOfMeasureName;
                transferPackageMetrc.ItemUnitVolume = package.ItemUnitVolume;
                transferPackageMetrc.ItemUnitVolumeUnitOfMeasureName = package.ItemUnitVolumeUnitOfMeasureName;
                transferPackageMetrc.ItemUnitWeight = package.ItemUnitWeight;
                transferPackageMetrc.ItemUnitWeightUnitOfMeasureName = package.ItemUnitWeightUnitOfMeasureName;
                transferPackageMetrc.ItemServingSize = package.ItemServingSize;
                transferPackageMetrc.ItemSupplyDurationDays = package.ItemSupplyDurationDays;
                transferPackageMetrc.ItemUnitQuantity = package.ItemUnitQuantity;
                transferPackageMetrc.ItemUnitQuantityUnitOfMeasureName = package.ItemUnitQuantityUnitOfMeasureName;
                transferPackageMetrc.LabTestingState = package.LabTestingState;
                transferPackageMetrc.ProductionBatchNumber = package.ProductionBatchNumber;
                transferPackageMetrc.IsTradeSample = package.IsTradeSample;
                transferPackageMetrc.IsTradeSamplePersistent = package.IsTradeSamplePersistent;
                transferPackageMetrc.SourcePackageIsTradeSample = package.SourcePackageIsTradeSample;
                transferPackageMetrc.IsDonation = package.IsDonation;
                transferPackageMetrc.SourcePackageIsDonation = package.SourcePackageIsDonation;
                transferPackageMetrc.IsTestingSample = package.IsTestingSample;
                transferPackageMetrc.ProductRequiresRemediation = package.ProductRequiresRemediation;
                transferPackageMetrc.ContainsRemediatedProduct = package.ContainsRemediatedProduct;
                transferPackageMetrc.RemediationDate = package.RemediationDate;
                transferPackageMetrc.ShipmentPackageState = package.ShipmentPackageState;
                transferPackageMetrc.ShippedQuantity = package.ShippedQuantity;
                transferPackageMetrc.ShippedUnitOfMeasureName = package.ShippedUnitOfMeasureName;
                transferPackageMetrc.GrossUnitOfWeightName = package.GrossUnitOfWeightName;
                transferPackageMetrc.ReceivedQuantity = package.ReceivedQuantity;
                transferPackageMetrc.ReceivedUnitOfMeasureName = package.ReceivedUnitOfMeasureName;

                foreach (var test in labTestBatches.Where(p => p.PackageId == package.PackageId))
                {
                    var anyTestExists = transferPackageMetrc.RequiredLabTestBatches.SingleOrDefault(t => t.PackageId == test.PackageId && t.LabTestBatchId == test.LabTestBatchId);
                    if (anyTestExists == null)
                    {
                        var testBatch = new TransferPackageLabTestBatchMetrc();
                        testBatch.PackageId = test.PackageId;
                        testBatch.LabTestBatchId = test.LabTestBatchId;
                        testBatch.LabTestBatchName = test.LabTestBatchName;

                        transferPackageMetrc.RequiredLabTestBatches.Add(testBatch);
                    }
                }

                if (transferPackageMetrc.Id == 0)
                    transferMetrc.TransferPackages.Add(transferPackageMetrc);

            }

            return transferMetrc;
        }
    }
}
