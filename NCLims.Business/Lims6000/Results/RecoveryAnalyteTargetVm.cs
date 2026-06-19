using NCLims.Models.Enums;

namespace NCLims.Business.Lims6000.Results;

public class RecoveryAnalyteTargetVm
{
    public int AnalyteId { get; set; }
    public double? RecoveryTarget { get; set; }
    public int? RecoveryRangeLow { get; set; }
    public int? RecoveryRangeHigh { get; set; }
    public int Order { get; set; }

    #region Binding Properties    
    public string AnalyteName { get; set; }

    public string RecoveryTargetFmt => RecoveryTarget is null
        ? "Missing Data"
        : $"{RecoveryTarget.FormatDouble(4, DecimalFormatType.SignificantDigits)}";

    public string RecoveryTargetLowFmt => RecoveryRangeLow is null
        ? "Missing Data"
        : $"{(int)RecoveryRangeLow.Value}%";

    public string RecoveryTargetHighFmt => RecoveryRangeHigh is null
        ? "Missing Data"
        : $"{(int)RecoveryRangeHigh.Value}%";

    #endregion
}