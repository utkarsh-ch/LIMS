using NCLims.Data.Utilities;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Business.Lims6000.Results;

public class RecoverySampleAnalyteVm
{
    public int AnalyteId { get; set; }
    public double? Concentration { get; set; }
    public double? RecoveryPercent { get; set; }
    public QCStatus? QCStatus { get; set; }

    #region Binding Properties

    public string ConcentrationFmt => Concentration is null
        ? "No Data"
        : Concentration.FormatDouble(3, DecimalFormatType.DigitsAfterTheDecimalPoint);

    public string RecoveryPercentFmt => RecoveryPercent is null
        ? "No Data"
        : $"{(int)double.Round(RecoveryPercent!.Value, 0)}%";
    public string QCStatusFmt => (Concentration is null && QCStatus is null) || QCStatus is null
        ? "No Data"
        : QCStatus!.Value.GetDescription();
    #endregion
}