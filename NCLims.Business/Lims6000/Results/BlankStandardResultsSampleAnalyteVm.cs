using System.Globalization;
using NCLims.Data.Utilities;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Business.Lims6000.Results;

public class BlankStandardResultSampleAnalyteVm
{
    public int AnalyteId { get; set; }
    public double? MeasuredResult { get; set; }
    public double? Illoq { get; set; }
    public int Order { get; set; }
    public QCStatus? QCStatus { get; set; }


    #region Binding Properties

    public string AnalyteName { get; set; }

    public string MeasuredResultFmt => MeasuredResult is null
        ? "No Data"
        : MeasuredResult.Value.ToString(CultureInfo.InvariantCulture);

    public string IlloqFmt => Illoq.FormatDouble(3, DecimalFormatType.SignificantDigits);
    public string PassFmt => QCStatus?.GetDescription() ?? "Missing Data";

    #endregion
}