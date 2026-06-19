using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Models.Lims6000;

public interface IHasManifest
{
    bool HasManifest { get; }
    AssayRequest NavToAssayRequest { get; }
    SampleAssay NavToSampleAssay { get; }
    Sample NavToSample { get; }
    Manifest NavToManifest { get; }
}


public abstract class PrepBatchSample : BaseModel
{
    [StringLength(250)] 
    public string BatchSampleNr { get; set; }
    public int RepNumber { get; set; }
    public string Description { get; set; }
    public string Comments { get; set; }
    public double? SampleWeightG { get; set; }
    public bool SampleWeightRequired { get; set; }
    public double? Dilution { get; set; }
    public double? ExtractionVolumeMl { get; set; }
    public double? InjectionVolumeUl { get; set; }
    public double? ProductVolumeUl { get; set; }
    public bool AliquotInfoRequired { get; set; }
    public int? Vessel { get; set; }
    public double? PanTareG { get; set; }
    public double? GrossWetWeightG { get; set; }
    public double? WaterActivityAw { get; set; }
    [StringLength(50)] public string PrepMethod { get; set; }
    [StringLength(50)] public string ExtractionSolution { get; set; }
    public int PrepBatchId { get; set; }
    public PrepBatch PrepBatch { get; set; }
    public int BatchPosition { get; set; }
    public AnalyticalBatchPrepSample AnalyticalBatchPrepSample { get; set; }
    [NotMapped] public virtual string SampleSlotType { get; set; }

    public abstract AnalyticalBatchPrepSample CreateAnalyticalBatchPrepSample(AnalyticalBatch anBatch, int repNumber);

    public void InitAnalyticalBatchSample(AnalyticalBatchPrepSample anBatchSample, AnalyticalBatch anBatch, int repNumber)
    {
        anBatchSample.AnalyticalBatch = anBatch;
        anBatchSample.RepNumber = repNumber;
        anBatchSample.PrepBatchSample = this;
    }

}


public class PrepBatchManifestSample : PrepBatchSample, IHasManifest
{ 
    public int AssayRequestId { get; set; }

    public AssayRequest AssayRequest { get; set; }

    public AnalyticalBatchPrepManifestSample AnalyticalBatchPrepManifestSample { get; set; }

    [NotMapped] public bool HasManifest => true;

    [NotMapped] public AssayRequest NavToAssayRequest => AssayRequest;

    [NotMapped]
    public SampleAssay NavToSampleAssay => NavToAssayRequest.SampleAssay;
    [NotMapped]
    public Sample NavToSample => NavToSampleAssay.Sample;
    [NotMapped]
    public Manifest NavToManifest => NavToSample.Manifest;

    public override AnalyticalBatchPrepSample CreateAnalyticalBatchPrepSample(AnalyticalBatch anBatch, int repNumber)
    {
        var anSample = new AnalyticalBatchPrepManifestSample();
        InitAnalyticalBatchSample(anSample, anBatch, repNumber);
        return anSample;
    }
}

public class PrepBatchControlSample : PrepBatchSample
{
    public int PrepBatchSopControlSampleId { get; set; }
    public PrepBatchSopControlSample PrepBatchSopControlSample { get; set; }
    [NotMapped] public override string SampleSlotType => "Control"; 
    public override AnalyticalBatchPrepSample CreateAnalyticalBatchPrepSample(AnalyticalBatch anBatch, int repNumber)
    {
        var anSample = new AnalyticalBatchPrepControlSample();
        InitAnalyticalBatchSample(anSample, anBatch, repNumber);
        
        return anSample;
    }
}

public class PrepBatchDupControlSample : PrepBatchControlSample, IHasManifest
{
    public int PartnerSampleId { get; set; }
    public PrepBatchSample PartnerSample { get; set; }

    public bool HasManifest => (PartnerSample is PrepBatchManifestSample);
    
    [NotMapped] public AssayRequest NavToAssayRequest => (PartnerSample as PrepBatchManifestSample)?.AssayRequest;

    [NotMapped]
    public SampleAssay NavToSampleAssay => NavToAssayRequest.SampleAssay;
    [NotMapped]
    public Sample NavToSample => NavToSampleAssay.Sample;
    [NotMapped]
    public Manifest NavToManifest => NavToSample.Manifest;

    public override AnalyticalBatchPrepSample CreateAnalyticalBatchPrepSample(AnalyticalBatch anBatch, int repNumber)
    {
        var anSample = new AnalyticalBatchPrepDupControlSample();
        InitAnalyticalBatchSample(anSample, anBatch, repNumber);
        return anSample;
    }

}

