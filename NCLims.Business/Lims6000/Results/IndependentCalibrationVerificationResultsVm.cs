using System;
using System.Collections.Generic;
using System.Linq;

namespace NCLims.Business.Lims6000.Results
{
    public class IndependentCalibrationVerificationResultVm
    {
        public bool NotFound { get; set; }
        public int AnalyticalBatchId { get; set; }
        public string LabBatchNr { get; set; }
        public string AnalyzedBy { get; set; } = "???";
        public string ResultUnits { get; set; }
        public DateTime AnalyzedOn { get; set; } = DateTime.MinValue;
        public int NumSamples => Samples.Count(s => !s.Removed);

        public List<IndependentCalibrationVerificationSampleVm> Samples { get; set; } = [];
        public List<IndependentCalibrationVerificationSampleVm> NonRemovedSamples => Samples
            .Where(s => !s.Removed)
            .ToList();

    }
}
