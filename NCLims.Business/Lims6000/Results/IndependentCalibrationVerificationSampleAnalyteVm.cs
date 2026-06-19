using System.Globalization;

namespace NCLims.Business.Lims6000.Results
{
    public class IndependentCalibrationVerificationSampleAnalyteVm
    {
        public int AnalyteId { get; set; }
        public string AnalyteName { get; set; }
        public double? Illoq { get; set; }
        public double? MeasuredResult { get; set; }

        public string MeasuredResultFmt => MeasuredResult is null
            ? "No Data"
            : MeasuredResult.Value.ToString(CultureInfo.InvariantCulture);

        public bool? Pass => Illoq is null || MeasuredResult is null
            ? null
            : MeasuredResult < Illoq;

        public string PassFmt => Pass is null
                ? "-"
                : Pass.Value
                    ? "Pass"
                    : "Fail";

        public string Status => Pass is null ? "No Data" : Pass.Value ? "Pass" : "Fail";
    }
}
