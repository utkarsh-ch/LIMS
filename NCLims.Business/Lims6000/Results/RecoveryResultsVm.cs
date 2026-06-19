using System;
using System.Collections.Generic;
using System.Linq;
using NCLims.Models.Lims6000.Analytical;
using NCLims.Utilities.Constants;

namespace NCLims.Business.Lims6000.Results;

public class RecoveryResultsVm
{
    public int BatchId { get; set; }
    public DateTime ProcessedOn { get; set; }
    public string RecoveryTargetUnits { get; set; }

    public List<RecoveryAnalyteTargetVm> RecoveryAnalyteTargetVms = [];

    #region Binding Properties
    public ControlSampleType ControlSampleType { get; set; }

    public string LabBatchNr { get; set; }
    public string ProcessedBy { get; set; }
    public string ProcessedOnFmt => ProcessedOn.ToString(TimeFormats.QCShortDateTime);
    public int NrSamples => RecoverySampleVms.Count;
    public string QCMethod { get; set; }
    public bool NotFound { get; set; }
    public List<RecoverySampleVm> RecoverySampleVms { get; set; } = [];

    public List<RecoveryAnalyteTargetVm> RecoveryAnalyteTargetVmsFmt => 
        [.. RecoveryAnalyteTargetVms.OrderBy(rat => rat.AnalyteName)];

    #endregion


}