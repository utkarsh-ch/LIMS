using System;
using System.Collections.Generic;
using System.Linq;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Business.Lims6000;

public class AnalyticalBatchVm
{
    public int? AnalyticalBatchId { get; set; }
    public bool HasPendingChanges { get; set; } 
    public string LabBatchNr { get; set; }
    public int AnalyticalBatchSopId { get; set; }
    public AnalyticalBatchState AnalyticalBatchState { get; set; }
    public bool ContainsRush { get; set; }
    public string DisplayName { get; set; }
    public DateTime MinimumNeededBy { get; set; }

    public IList<AnalyticalBatchPrepBatchVm> PrepBatches { get; set; } = new List<AnalyticalBatchPrepBatchVm>();
    public static IQueryable<AnalyticalBatchVm> GetAnalyticalBatchVmQueryable(
        IQueryable<AnalyticalBatch> anBatch, int anBatchSopId)
    {
        var ret = anBatch
            .Where(ab => ab.AnalyticalBatchSopId == anBatchSopId)
            .Select(ab => new AnalyticalBatchVm
            {
                AnalyticalBatchId = ab.Id,
                LabBatchNr = ab.LabBatchId,
                AnalyticalBatchSopId = ab.AnalyticalBatchSopId,
                AnalyticalBatchState = ab.AnalyticalBatchState.Value,
                DisplayName = $"{ab.LabBatchId}-{ab.AnalyticalBatchState.Value}",
                PrepBatches = ab.PrepBatches.Select(pb => new AnalyticalBatchPrepBatchVm
                {
                    AnalyticalBatchSopId = pb.AnalyticalBatch.AnalyticalBatchSopId,
                    AnalyticalBatchId = pb.AnalyticalBatchId,
                    LabBatchNr = pb.LabBatchId,
                    ContainsRush = pb.PrepBatchSamples
                        .OfType<PrepBatchManifestSample>()
                        .Any(pbs => pbs.AssayRequest.Rush),
                    ControlSampleCount = pb.PrepBatchControlSamples.Count,
                    ManifestSampleCount = pb.PrepBatchManifestSamples.Count,
                    MinimumNeededBy = pb.PrepBatchSamples
                        .OfType<PrepBatchManifestSample>()
                        .Min(pbs => pbs.AssayRequest.NeededBy),
                    PrepBatchId = pb.Id,
                    PrepBatchState = pb.PrepBatchState.Value,
                    //SampleTypes = pb.PrepBatchSamples.Any() 
                    //    ? pb.PrepBatchSamples.Select(ps => ps.AssayRequest.SamplePanel.Sample.ManifestSampleType.Name)
                    //    .Distinct()
                    //    .OrderBy(n => n)
                    //    .ToList() : new List<string>(),
                    PrepBatchSopId = pb.PrepBatchSopId,
                    PreparedBy = pb.StartedBy.FirstName + " " + pb.StartedBy.LastName,
                    PreparedOn = pb.StartedOn,
                    PrepBatchComments = pb.AnalystNotes
                }).ToList()
            });
        return ret;
    }

    public static AnalyticalBatchVm CreateInstance(
        string labBatchId,
        int analyticalBatchSopId,
        AnalyticalBatchState analyticalBatchState,
        IList<AnalyticalBatchPrepBatchVm> prepBatches
    )
    {
        var ret = new AnalyticalBatchVm
        {
            AnalyticalBatchSopId = analyticalBatchSopId,
            AnalyticalBatchState = analyticalBatchState,
            LabBatchNr = labBatchId,
            PrepBatches = prepBatches,
        };

        return ret;
    }
}
