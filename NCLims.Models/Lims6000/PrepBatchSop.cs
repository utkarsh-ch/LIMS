using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace NCLims.Models.Lims6000;

public class PrepBatchSop : BatchSop
{
    public int? MaxSamplesPerBatch { get; set; }
    public double? DefaultDilution { get; set; }
    public double? DefaultExtractionVolumeMl { get; set; }
    public double? DefaultInjectionVolumeUl { get; set; }
    public double? MaxWeightG { get; set; }
    public double? MinWeightG { get; set; }

    [NotMapped]
    public double? NominalWeightG
    {
        get
        {
            if (MaxWeightG is null || MinWeightG is null) return null;
            return (MaxWeightG + MinWeightG) / 2;
        }
    }

    [NotMapped]
    public double? WeightToleranceG
    {
        get
        {
            if (MaxWeightG is null || MinWeightG is null) return null;
            return (MaxWeightG - MinWeightG) / 2;
        }
    }
    public ICollection<ManifestSampleTypePrepBatchSop> ManifestSampleTypePrepBatchSop { get; set; }

    public virtual ICollection<PrepBatchSopControlSample> PrepBatchSopControlSamples { get; set; }
    public ICollection<PrepBatch> PrepBatches { get; set; } = new List<PrepBatch>();
}