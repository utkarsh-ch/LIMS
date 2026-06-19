using NCLims.Models.Enums;

namespace NCLims.Business.Lims6000.Results;

public class RawResultsAnalytesVm
{
    #region Binding Properties  ---------------------

    public string AnalyteName { get; set; }

    public string MeasuredResultFmt => MeasuredResult is null
        ? "No data"
        : MeasuredResult.FormatDouble(5, DecimalFormatType.DigitsAfterTheDecimalPoint);

    public string ConcentrationFmt => MeasuredResult is null
        ? "No Data"
        : Concentration is null
            ? "-"
            : Concentration.FormatDouble(4, DecimalFormatType.DigitsAfterTheDecimalPoint);

    #endregion ---------------------------------------

    public double? MeasuredResult { get; set; }
    public double? Concentration { get; set; }
}

