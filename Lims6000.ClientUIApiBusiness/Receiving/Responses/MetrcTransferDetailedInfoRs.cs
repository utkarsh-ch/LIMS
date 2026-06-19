using System;
using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    public class MetrcTransferDetailedInfoRs
    {
        public int TransferId { get; set; }
        public string ManifestNumber { get; set; }
        public string ClientName { get; set; }
        public string ShipperFacilityLicenseNumber { get; set; }
        public string ConfidentCannabisOrderId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public List<MetrcTransferPackageRs> Packages { get; set; } = new List<MetrcTransferPackageRs>();
        public MetrcTransferPackageRs SelectedPackage { get; set; }
        public List<SampleTypeOption> SampleTypeOptions { get; set; } = new List<SampleTypeOption>();
        public List<ItemCategoryOption> ItemCategoryOptions { get; set; } = new List<ItemCategoryOption>();
        public List<PotencyCategoryOption> PotencyCategoryOptions { get; set; } = new List<PotencyCategoryOption>();
        public List<ServingUnitOption> ServingUnitOptions { get; set; } = new List<ServingUnitOption>();
        public List<string> PotencyTargetUnits { get; set; } = new List<string>();
        public bool IsOhio { get; set; }
    }

    public class MetrcTransferPackageRs
    {
        public int PackageId { get; set; }
        public int PackageNumber { get; set; }
        public string PackageLabel { get; set; }
        public string SourcePackageLabels { get; set; }
        public string SourceHarvestNames { get; set; }
        public string ProductName { get; set; }
        public string ProductCategoryName { get; set; }
        public string ItemStrainName { get; set; }
        public DateTime? NeededBy { get; set; }
        public string CCId { get; set; }
        public string Notes { get; set; }
        public string ValidationError { get; set; }
        
        // Processed Product Properties
        public bool Inhaled { get; set; }
        public bool Solvent { get; set; }
        public string PotencyCategory { get; set; }
        public decimal? ServingSize { get; set; }
        public string ServingUnit { get; set; }
        public int? ServingsPerContainer { get; set; }
        
        // Miscellaneous Properties
        public bool Retest { get; set; }
        public decimal? ShippedQuantity { get; set; }
        public decimal? OriginalPackageQuantity { get; set; }
        public decimal? GrossWeight { get; set; }
        public string PotencyTargetUnit { get; set; }
        public string PotencyTargetType { get; set; }
        
        // Test Configuration
        public List<TestCategoryOption> TestCategories { get; set; } = new List<TestCategoryOption>();
        public List<PanelOption> Tests { get; set; } = new List<PanelOption>();
        public List<PotencyTargetAnalyte> PotencyTargets { get; set; } = new List<PotencyTargetAnalyte>();
        
        // DPM Properties
        public bool IsDPM { get; set; }
    }

    public class TestCategoryOption
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public bool IsSelected { get; set; }
    }

    public class PanelOption
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public bool IsSelected { get; set; }
        public bool IsDisabled { get; set; }
        public bool IsRush { get; set; }
        public bool IsEarlyStart { get; set; }
    }

    public class PotencyTargetAnalyte
    {
        public string Name { get; set; }
        public decimal? Target { get; set; }
        public decimal? Low { get; set; }
        public decimal? High { get; set; }
        
        public bool IsTargetEnabled()
        {
            return !Low.HasValue && !High.HasValue;
        }
        
        public bool IsRangeEnabled()
        {
            return !Target.HasValue;
        }
    }

    public class SampleTypeOption
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class ItemCategoryOption
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class PotencyCategoryOption
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class ServingUnitOption
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}