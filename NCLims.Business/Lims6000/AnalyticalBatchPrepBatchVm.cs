using System;
using System.Collections.Generic;
using System.Linq;
using NCLims.Models.Lims6000;

namespace NCLims.Business.Lims6000;

public class AnalyticalBatchPrepBatchVm
{
    public int? AnalyticalBatchId { get; set; }
    public int? AnalyticalBatchSopId { get; set; }
    public int BatchPosition { get; set; }
    public bool ContainsRush { get; set; }
    public string LabBatchNr { get; set; }
    public DateTime MinimumNeededBy { get; set; }
    public int PrepBatchId { get; set; }
    public int PrepBatchSopId { get; set; }
    public PrepBatchState PrepBatchState { get; set; }
    public List<string> SampleTypes { get; set; } = new();
    public string SampleType { get; set; }
    public int ManifestSampleCount { get; set; }
    public int TotalSampleCount => ControlSampleCount + ManifestSampleCount;
    public int ControlSampleCount { get; set; }
    public string PreparedBy { get; set; }
    public DateTime PreparedOn { get; set; }
    public string PrepBatchComments { get; set; }

    public static AnalyticalBatchPrepBatchVm CreateInstance(AnalyticalBatchPrepBatchVm inVm)
    {
        var ret = new AnalyticalBatchPrepBatchVm
        {
            AnalyticalBatchId = inVm.AnalyticalBatchId,
            AnalyticalBatchSopId = inVm.AnalyticalBatchSopId,
            ContainsRush = inVm.ContainsRush,
            ControlSampleCount = inVm.ControlSampleCount,
            LabBatchNr = inVm.LabBatchNr,
            MinimumNeededBy = inVm.MinimumNeededBy,
            PrepBatchId = inVm.PrepBatchId,
            PrepBatchSopId = inVm.PrepBatchSopId,
            PrepBatchState = inVm.PrepBatchState,
            SampleTypes = inVm.SampleTypes,
            SampleType = inVm.SampleTypes.FirstOrDefault() ?? string.Empty,
            ManifestSampleCount = inVm.ManifestSampleCount,
            PreparedBy = inVm.PreparedBy,
            PreparedOn = inVm.PreparedOn,
            PrepBatchComments = inVm.PrepBatchComments,
        };
        return ret;
    }
}