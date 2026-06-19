using System;
using System.Collections.Generic;
using System.Linq;

namespace NCLims.Business.Lims6000.Results;

public class BlankStandardResultVm
{
    public bool NotFound { get; set; }
    public int AnalyticalBatchId { get; set; }
    public string LabBatchNr { get; set; }
    public string AnalyzedBy { get; set; } = "???";
    public string ResultUnits { get; set; }
    public DateTime AnalyzedOn { get; set; } = DateTime.MinValue;
    public int NumSamples => Samples.Count(s => !s.Removed);

    public List<BlankStandardResultSampleVm> Samples { get; set; } = [];
    public List<BlankStandardResultSampleVm> NonRemovedSamples => Samples
        .Where(s => !s.Removed)
        .ToList();

}