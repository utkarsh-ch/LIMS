using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace NCLims.Models.Lims6000.Analytical;

public abstract class AnalyticalBatchSample : BaseModel
{ 
    public int SampleOrder { get; set; }
    public int RepNumber { get; set; }
    public int AnalyticalBatchId { get; set; }
    public AnalyticalBatch AnalyticalBatch { get; set; }
    public DateTime AnalyzedOn { get; set; }
    public bool Excluded { get; set; }

    public InstrumentSample InstrumentSample { get; set; }

    public string? QCMethod { get; set; }
    [Column(TypeName = "nvarchar(50)")]
    public QCStatus? QCStatus { get; set; }

    public ICollection<AnalyticalBatchSampleAnalyteResult> SampleAnalyteResults { get; set; } = [];

    [NotMapped] 
    public AnalyticalBatch NavToAnalyticalBatch => AnalyticalBatch;
    [NotMapped] 
    public AnalyticalBatchSop NavToAnalyticalBatchSop => NavToAnalyticalBatch.AnalyticalBatchSop;
    [NotMapped]
    public IEnumerable<AnalyticalBatchSampleAnalyteResult> ComputedSampleAnalyteResults =>
        SampleAnalyteResults.Where(sar => sar.AnalyticalBatchSopAnalyte.Computed);
    [NotMapped]
    public IEnumerable<AnalyticalBatchSampleAnalyteResult> NonComputedSampleAnalyteResults =>
        SampleAnalyteResults.Where(sar => !sar.AnalyticalBatchSopAnalyte.Computed);
}

public abstract class AnalyticalBatchPrepSample : AnalyticalBatchSample
{
    public int PrepBatchSampleId { get; set; }
    public PrepBatchSample PrepBatchSample { get; set; }
    public double? GrossDryWeightG { get; set; }
    public double? DryWeightG { get; set; }
    public double? PercentLossOnDrying { get; set; }

}

public class AnalyticalBatchPrepManifestSample : AnalyticalBatchPrepSample, IHasManifest
{

    [NotMapped]
    public PrepBatchManifestSample PrepBatchManifestSample => PrepBatchSample as PrepBatchManifestSample;
    [NotMapped] 
    public bool HasManifest => true;
    [NotMapped]
    public AssayRequest NavToAssayRequest => PrepBatchManifestSample.NavToAssayRequest;
    [NotMapped]
    public SampleAssay NavToSampleAssay => PrepBatchManifestSample.NavToSampleAssay;
    [NotMapped]
    public Sample NavToSample => PrepBatchManifestSample.NavToSample;
    [NotMapped]
    public Manifest NavToManifest => PrepBatchManifestSample.NavToManifest;
}

public class AnalyticalBatchPrepControlSample : AnalyticalBatchPrepSample
{
}

public class AnalyticalBatchPrepDupControlSample : AnalyticalBatchPrepControlSample, IHasManifest
{
    public double? Rpd { get; set; }

    [NotMapped]
    public PrepBatchDupControlSample PrepBatchDupControlSample => (PrepBatchSample as PrepBatchDupControlSample);

    [NotMapped] public PrepBatchSample PrepBatchDupPartnerSample => PrepBatchDupControlSample.PartnerSample;

    [NotMapped] public bool HasManifest => PrepBatchDupControlSample?.HasManifest ?? false;
    [NotMapped]
    public AssayRequest NavToAssayRequest => PrepBatchDupControlSample?.NavToAssayRequest;
    [NotMapped]
    public SampleAssay NavToSampleAssay => PrepBatchDupControlSample?.NavToSampleAssay;
    [NotMapped]
    public Sample NavToSample => PrepBatchDupControlSample?.NavToSample;
    [NotMapped]
    public Manifest NavToManifest => PrepBatchDupControlSample?.NavToManifest;

}

public class AnalyticalBatchControlSample : AnalyticalBatchSample
{
    [StringLength(250)]
    [Required]
    public string AnalyticalControlSampleName { get; set; }
    public int AnalyticalBatchSopControlSampleId { get; set; }
    public AnalyticalBatchSopControlSample AnalyticalBatchSopControlSample { get; set; }
}