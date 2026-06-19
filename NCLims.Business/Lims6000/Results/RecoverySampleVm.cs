using System.Collections.Generic;
using System.Linq;
using Microsoft.IdentityModel.Tokens;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Business.Lims6000.Results;

public class RecoverySampleVm
{
    public double? RecoveryMean { get; set; }
    public double? RecoveryRsd { get; set; }
    public List<RecoverySampleAnalyteVm> RecoverySampleAnalyteVms { get; set; } = [];
    public RecoveryResultsVm RecoveryResultsVm { get; set; }

    #region Binding Properties
    public string FileName { get; set; }
    public string SampleName { get; set; }

    public string OverallStatusFmt => 
        RecoverySampleAnalyteVms.Any(rsa => rsa.Concentration is null) || RecoverySampleAnalyteVms.IsNullOrEmpty()
        ? "Missing Data"
        : RecoverySampleAnalyteVms.Any(rsa => rsa.QCStatus == QCStatus.Fail)
            ? "Fail"
            : "Pass";
    public string RecoveryMeanFmt => RecoveryMean is null
        ? "No Data"
        : $"{(int)double.Round(RecoveryMean.Value, 0)}%";

    public string RecoveryRsdFmt => RecoveryMean is null || RecoveryRsd is null
        ? "-"
        : $"{(int)double.Round(RecoveryRsd.Value, 0)}%";

    // RecoveryAnalyteTargetVmsFmt is ordered by analyte name,
    // so this ensures that the sample analyte results are also ordered the same way.
    public List<RecoverySampleAnalyteVm> RecoverySampleAnalyteVmsFmt
    {
        get
        {
            var joined =
                (from ant in RecoveryResultsVm.RecoveryAnalyteTargetVmsFmt
                join res in RecoverySampleAnalyteVms
                    on ant.AnalyteId equals res.AnalyteId
                select res).ToList();
            return joined;
        }
    } 
    #endregion

}