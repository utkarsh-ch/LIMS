using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using NCLims.Models.Lims6000.Analytical;
using NCLims.Models.Lims6000.LabAssets;

namespace NCLims.Models.Lims6000;

public abstract class Batch : BaseModel
{
    [StringLength(50)]
    public string LabBatchId { get; set; }
    public DateTime StartedOn { get; set; }
    public int ApplicationUserId { get; set; }
    public ApplicationUser StartedBy { get; set; }
    [StringLength(2048)]
    public string AnalystNotes { get; set; }
    public DateTime CreatedOn { get; set; }
    public int LabId { get; set; }
    public Lab Lab { get; set; }
    public Guid? TestTag { get; set; }
    public ICollection<BatchObject> BatchObjects { get; set; } = new List<BatchObject>();
}

public class PrepBatch : Batch
{
    public int PrepBatchSopId { get; set; }
    public PrepBatchSop PrepBatchSop { get; set; }
    public PrepBatchState? PrepBatchState { get; set; }
    public ICollection<AssayRequest> AssayRequests { get; set; } = new List<AssayRequest>();
    public ICollection<PrepBatchSample> PrepBatchSamples { get; set; } = new List<PrepBatchSample>();
    public int? AnalyticalBatchId { get; set; }
    public AnalyticalBatch AnalyticalBatch { get; set; }
    [NotMapped]
    public ImmutableList<PrepBatchManifestSample> PrepBatchManifestSamples =>
        PrepBatchSamples.OfType<PrepBatchManifestSample>().ToImmutableList();

    [NotMapped]
    public ImmutableList<PrepBatchControlSample> PrepBatchControlSamples =>
        PrepBatchSamples.OfType<PrepBatchControlSample>().ToImmutableList();
}

public class AnalyticalBatch : Batch
{
    public int AnalyticalBatchSopId { get; set; }
    public AnalyticalBatchSop AnalyticalBatchSop { get; set; }
    public AnalyticalBatchState? AnalyticalBatchState { get; set; }
    public DateTime AnalyzedOn { get; set; }
    public ICollection<PrepBatch> PrepBatches { get; set; } = new List<PrepBatch>();
    public ICollection<AnalyticalBatchSample> AnalyticalBatchSamples { get; set; } = new List<AnalyticalBatchSample>();

    //public ICollection<SampleAnalyteAggregateResult> SampleAnalyteAggregateResults { get; set; } =
    //    new List<SampleAnalyteAggregateResult>();

    public int EveryNSamplesNeeded(AnalyticalBatchSopControlSample sopControlSample)
    {
        if (sopControlSample.SopBatchPositionType != SopBatchPositionType.EveryNSamples)
            throw new InvalidOperationException(
                $"Control sample {sopControlSample.Id} is not an EveryNSample type.");

        var prepControlSampleCount = AnalyticalBatchSamples.OfType<AnalyticalBatchPrepControlSample>().Count();
        return prepControlSampleCount / sopControlSample.EveryNSamples + 1;
    }

    public void ValidateEveryNControlSampleCount()
    {
        var everyNControlSopSamples = AnalyticalBatchSamples.OfType<AnalyticalBatchControlSample>()
            .Where(cs => cs.AnalyticalBatchSopControlSample.SopBatchPositionType == SopBatchPositionType.EveryNSamples)
            .Select(cs => cs.AnalyticalBatchSopControlSample)
            .ToList();

        if (everyNControlSopSamples.Any(sample => sample.AnalyticalBatchControlSamples.Count != EveryNSamplesNeeded(sample)))
            throw new InvalidOperationException($"Wrong EveryNControlSample count.");
    }
}

public class ReagentPrepLogBatch : Batch
{
    public int ReagentPrepLogSopId { get; set; }
    public ReagentPrepLogBatchSop ReagentPrepLogBatchSop { get; set; }

    public int PreparedReagentLabAssetId { get; set; }
    public PreparedReagentLabAsset PreparedReagentLabAsset { get; set; }
    
    [NotMapped]
    public IEnumerable<LabAssetBatchObject.ReagentLabAssetBatchObject> ReagentLabAssetBatchObjects => 
        BatchObjects?.OfType<LabAssetBatchObject.ReagentLabAssetBatchObject>() ?? Enumerable.Empty<LabAssetBatchObject.ReagentLabAssetBatchObject>();
}
