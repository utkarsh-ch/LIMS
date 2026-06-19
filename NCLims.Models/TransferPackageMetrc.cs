using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.Models 
{
    public class TransferPackageMetrc 
    {
        public TransferPackageMetrc()
        {
            this.RequiredLabTestBatches = new List<TransferPackageLabTestBatchMetrc>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int PackageId { get; set; }
        public int TransferMetrcId { get; set; }
        public string PackageLabel { get; set; }
        public string PackageType { get; set; }
        public string SourceHarvestNames { get; set; }
        public string SourcePackageLabels { get; set; }
        public string ProductName { get; set; }
        public string ProductCategoryName { get; set; }
        public string ItemStrainName { get; set; }
        public string ItemUnitCbdPercent { get; set; }
        public string ItemUnitCbdContent { get; set; }
        public string ItemUnitCbdContentUnitOfMeasureName { get; set; }
        public string ItemUnitCbdContentDose { get; set; }
        public string ItemUnitCbdContentDoseUnitOfMeasureName { get; set; }
        public string ItemUnitThcPercent { get; set; }
        public string ItemUnitThcContent { get; set; }
        public string ItemUnitThcContentUnitOfMeasureName { get; set; }
        public string ItemUnitThcContentDose { get; set; }
        public string ItemUnitThcContentDoseUnitOfMeasureName { get; set; }
        public string ItemUnitVolume { get; set; }
        public string ItemUnitVolumeUnitOfMeasureName { get; set; }
        public string ItemUnitWeight { get; set; }
        public string ItemUnitWeightUnitOfMeasureName { get; set; }
        public string ItemServingSize { get; set; }
        public string ItemSupplyDurationDays { get; set; }
        public string ItemUnitQuantity { get; set; }
        public string ItemUnitQuantityUnitOfMeasureName { get; set; }
        public string LabTestingState { get; set; }
        public string ProductionBatchNumber { get; set; }
        public bool IsTradeSample { get; set; }
        public bool IsTradeSamplePersistent { get; set; }
        public bool SourcePackageIsTradeSample { get; set; }
        public bool IsDonation { get; set; }
        public bool SourcePackageIsDonation { get; set; }
        public bool IsTestingSample { get; set; }
        public bool ProductRequiresRemediation { get; set; }
        public bool ContainsRemediatedProduct { get; set; }
        public string RemediationDate { get; set; }
        public string ShipmentPackageState { get; set; }
        public string ShippedQuantity { get; set; }
        public string ShippedUnitOfMeasureName { get; set; }
        public string GrossUnitOfWeightName { get; set; }
        public string ReceivedQuantity { get; set; }
        public double? OriginalPackageQuantity { get; set; }
        public string ReceivedUnitOfMeasureName { get; set; }
        public int SortOrder { get; set; }
        public virtual TransferMetrc Transfer { get; set; }
        public virtual ICollection<TransferPackageLabTestBatchMetrc> RequiredLabTestBatches { get; set; }
    }
}
