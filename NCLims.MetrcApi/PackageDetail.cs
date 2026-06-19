using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.MetrcApi
{
    public class PackageDetail
    {
        public int Id { get; set; }
        public string Label { get; set; }
        public string ExternalId { get; set; }
        public string PackageType { get; set; }
        public int SourceHarvestCount { get; set; }
        public int SourcePackageCount { get; set; }
        public int SourceProcessingJobCount { get; set; }
        public string SourceHarvestNames { get; set; }
        public string SourcePackageLabels { get; set; }
        public string LocationId { get; set; }
        public string LocationName { get; set; }
        public string LocationTypeName { get; set; }
        public double Quantity { get; set; }
        public double OriginalPackageQuantity { get; set; }
        public string UnitOfMeasureName { get; set; }
        public string UnitOfMeasureAbbreviation { get; set; }
        public string PatientLicenseNumber { get; set; }
        public string ItemFromFacilityLicenseNumber { get; set; }
        public string ItemFromFacilityName { get; set; }
        public string Note { get; set; }
        public string PackagedDate { get; set; }
        public string ExpirationDate { get; set; }
        public string SellByDate { get; set; }
        public string UseByDate { get; set; }
        public string InitialLabTestingState { get; set; }
        public string LabTestingState { get; set; }
        public string LabTestingStateDate { get; set; }
        public string LabTestingPerformedDate { get; set; }
        public string LabTestResultExpirationDateTime { get; set; }
        public string LabTestingRecordedDate { get; set; }
        public int? LabTestStageId { get; set; }
        public string LabTestStage { get; set; }
        public bool IsProductionBatch { get; set; }
        public string ProductionBatchNumber { get; set; }
        public string SourceProductionBatchNumbers { get; set; }
        public bool IsTradeSample { get; set; }
        public bool IsTradeSamplePersistent { get; set; }
        public bool SourcePackageIsTradeSample { get; set; }
        public bool IsDonation { get; set; }
        public bool IsDonationPersistent { get; set; }
        public bool SourcePackageIsDonation { get; set; }
        public bool IsTestingSample { get; set; }
        public bool IsProcessValidationTestingSample { get; set; }
        public bool ProductRequiresRemediation { get; set; }
        public bool ContainsRemediatedProduct { get; set; }
        public string RemediationDate { get; set; }
        public bool ProductRequiresDecontamination { get; set; }
        public bool ContainsDecontaminatedProduct { get; set; }
        public string DecontaminationDate { get; set; }
        public string ReceivedDateTime { get; set; }
        public string ReceivedFromManifestNumber { get; set; }
        public string ReceivedFromFacilityLicenseNumber { get; set; }
        public string ReceivedFromFacilityName { get; set; }
        public bool IsOnHold { get; set; }
        public bool? IsOnRecall { get; set; }
        public string ArchivedDate { get; set; }
        public bool IsFinished { get; set; }
        public string FinishedDate { get; set; }
        public bool IsOnTrip { get; set; }
        public bool IsOnRetailerDelivery { get; set; }
        public string PackageForProductDestruction { get; set; }
        public string LastModified { get; set; }
        public Item Item { get; set; }
        public ProductLabel ProductLabel { get; set; }
    }

    public class Item
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string GlobalProductName { get; set; }
        public string ProductCategoryName { get; set; }
        public string ProductCategoryType { get; set; }
        public bool IsExpirationDateRequired { get; set; }
        public bool HasExpirationDate { get; set; }
        public bool IsSellByDateRequired { get; set; }
        public bool HasSellByDate { get; set; }
        public bool IsUseByDateRequired { get; set; }
        public bool HasUseByDate { get; set; }
        public string QuantityType { get; set; }
        public string DefaultLabTestingState { get; set; }
        public string UnitOfMeasureName { get; set; }
        public string ApprovalStatus { get; set; }
        public string ApprovalStatusDateTime { get; set; }
        public string StrainId { get; set; }
        public string StrainName { get; set; }
        public string ItemBrandId { get; set; }
        public string ItemBrandName { get; set; }
        public string AdministrationMethod { get; set; }
        public double? UnitCbdPercent { get; set; }
        public double? UnitCbdContent { get; set; }
        public string UnitCbdContentUnitOfMeasureName { get; set; }
        public double? UnitCbdContentDose { get; set; }
        public string UnitCbdContentDoseUnitOfMeasureName { get; set; }
        public double? UnitThcPercent { get; set; }
        public double? UnitThcContent { get; set; }
        public string UnitThcContentUnitOfMeasureName { get; set; }
        public double? UnitThcContentDose { get; set; }
        public string UnitThcContentDoseUnitOfMeasureId { get; set; }
        public string UnitThcContentDoseUnitOfMeasureName { get; set; }
        public double? UnitVolume { get; set; }
        public string UnitVolumeUnitOfMeasureName { get; set; }
        public double? UnitWeight { get; set; }
        public string UnitWeightUnitOfMeasureName { get; set; }
        public string ServingSize { get; set; }
        public string NumberOfDoses { get; set; }
        public double? UnitQuantity { get; set; }
        public string UnitQuantityUnitOfMeasureName { get; set; }
        public string PublicIngredients { get; set; }
        public string Description { get; set; }
        public string Allergens { get; set; }
        public string ProductPhotoDescription { get; set; }
        public string LabelPhotoDescription { get; set; }
        public string PackagingPhotoDescription { get; set; }
        public bool IsUsed { get; set; }
        public List<string> LabTestBatchNames { get; set; } = new List<string>();
        public string ProcessingJobCategoryName { get; set; }
        public string ProcessingJobTypeName { get; set; }
        public string ProductBrandName { get; set; }
    }

    public class ProductLabel
    {
        public int PackageId { get; set; }
        public int QrCount { get; set; }
        public bool IsDiscontinued { get; set; }
        public bool IsChildFromParentWithLabel { get; set; }
    }
}
