using System.Collections.Generic;
using System.Linq;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Business.Lims6000.Results
{
    public class IndependentCalibrationVerificationSampleVm
    {
        public ControlSampleType ControlSampleType { get; set; }
        public string FileName { get; set; }
        public string LabSampleNr { get; set; }
        public bool Removed { get; set; }

        public bool? Pass => Analytes.Any(a => a.Pass is null)
            ? null
            : Analytes.All(a => a.Pass.Value);

        public string PassFmt => Pass is null
            ? "Missing Data"
            : Pass.Value
                ? "Pass"
                : "Fail";

        public List<IndependentCalibrationVerificationSampleAnalyteVm> Analytes { get; set; } = [];
    }
}
