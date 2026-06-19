using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000;

namespace NCLims.Models;

public class Sample : BaseModel
{
    public int LabSampleNr { get; set; }
    [StringLength(50)]
    public string MetrcPackageNr { get; set; }
    [StringLength(50)]
    public string SourcePackageNr { get; set; }
    [StringLength(50)]
    public string ConfidentCannabisId { get; set; }
    public bool ResultsSentToConfidentCannabis { get; set; }
    public double? PercentMoisture { get; set; }
    public virtual ICollection<Image> Images { get; set; } = new List<Image>();
    [StringLength(150)]
    public string ImageFilename { get; set; } = string.Empty;
    [StringLength(150)]
    public string Strain { get; set; }
    [StringLength(150)]
    public string ItemBrand { get; set; }
    public int ItemCategoryId { get; set; }
    public ItemCategory ItemCategory { get; set; }
    public int? PotencyCategoryId { get; set; }
    public PotencyCategory PotencyCategory { get; set; }
    public bool Inhaled { get; set; }
    public bool Solvent { get; set; }
    public double? ServingSize { get; set; }
    public SampleServingUnit ServingUnit { get; set; }
    public int? ServingsPerContainer { get; set; }
    public int ManifestId { get; set; }
    public Manifest Manifest { get; set; }
    public bool Retest { get; set; }
    public bool EarlyStartDeferred { get; set; }
    public SampleLocation Location { get; set; }
    public DateTime? ReceivedOn { get; set; }
    [Obsolete("No longer used.", false)]
    public DateTime NeededBy { get; set; }
    public double? ShippedQty { get; set; }
    public double? OriginalPackageQuantity { get; set; }
    public double? ReceivedQty { get; set; }
    [Obsolete("No longer used.", true)]
    public double? ShippedWeightG { get; set; }
    [Obsolete("Not used at this time")]
    public double? ReceivedWeightG { get; set; }
    public double? GrossWeightG { get; set; }
    public string SourceHarvestInfo { get; set; }
    public string Notes { get; set; }
    public int LabId { get; set; }
    public PotencyTargetUnitEnum? PotencyTargetUnit { get; set; }
    [Column(TypeName="nvarchar(50)")]
    public PotencyTargetType? PotencyTargetType { get; set; }
    [Obsolete("Value now in SamplePanelAnalyte", false)]
    public float? ThcPotencyTargetLow { get; set; }
    [Obsolete("Value now in SamplePanelAnalyte", false)]
    public float? ThcPotencyTargetHigh { get; set; }
    [Obsolete("Value now in SamplePanelAnalyte", false)]
    public float? CbdPotencyTargetLow { get; set; }
    [Obsolete("Value now in SamplePanelAnalyte", false)]
    public float? CbdPotencyTargetHigh { get; set; }
    public Lab Lab { get; set; }
    public PassFailComplete SamplePassFail { get; set; }
    [StringLength(50)]
    public string BundledSlug { get; set; }
    [StringLength(2048)]
    public string BundledPanelSlugs { get; set; }
    public int? ManifestSampleTypeId { get; set; }
    public ManifestSampleType ManifestSampleType { get; set; }
    public SampleWeightUnit? ShippedUnit { get; set; }
    public SampleWeightUnit? SourcePackageUnit { get; set; }
    public SampleWeightUnit? GrossWeightUnit { get; set; }
    public bool? LimitedAnalytes { get; set; }
    public virtual FileStorage FileStorage { get; set; }
    public virtual ICollection<SampleAssay> SampleAssays { get; set; } = [];
    public ICollection<PrepBatchManifestSample> PrepBatchManifestSamples { get; set; } = new List<PrepBatchManifestSample>();

    [NotMapped]
    public static string QaFileSignature => "rep";

    [NotMapped]
    public bool TraceOn { get; set; } = false;
    [NotMapped]
    public int TraceLabSampleNr { get; set; } = 0;
    [NotMapped]
    public string TraceAnalyteName { get; set; } = null;
    public bool DoTrace(string analyteName = null)
    {
        if (!TraceOn) return false;

        var analyteNames = TraceAnalyteName?.Split(",");
        var analyteMatch = analyteNames != null && analyteNames.Any(n => n.Trim().Equals(analyteName, StringComparison.InvariantCultureIgnoreCase));
        return (TraceLabSampleNr == 0 || LabSampleNr == TraceLabSampleNr)
            && (analyteMatch);
    }
}

public enum SampleLocation
{
    [Description("Received")]
    Received = 0,
    [Description("Inventory")]
    Inventory = 1,
    [Description("Lab")]
    Lab = 2,
    [Description("Disposed")]
    Disposed = 3
}

public enum SampleServingUnit
{
    [Description("")]
    None = 0,
    [Description("each")]
    Each = 1,
    [Description("oz")]
    Oz = 2,
    [Description("fluid oz")]
    FlOz = 3,
    [Description("mg")]
    Mg = 4,
    [Description("grams")]
    Grams = 5,
    [Description("liters")]
    Liters = 6,
    [Description("ml")]
    Milliliters = 7
}