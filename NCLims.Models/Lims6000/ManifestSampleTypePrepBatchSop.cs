using System;

namespace NCLims.Models.Lims6000;


public class ManifestSampleTypePrepBatchSop : EffectiveDateBaseModel
{
    public int ManifestSampleTypeId { get; set; }
    public ManifestSampleType ManifestSampleType { get; set; }
    public int AssayId { get; set; }
    public Assay Assay { get; set; }
    public int PrepBatchSopId { get; set; }
    public PrepBatchSop PrepBatchSop { get; set; }

}
