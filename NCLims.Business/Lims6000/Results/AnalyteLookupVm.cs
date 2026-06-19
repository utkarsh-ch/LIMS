using NCLims.Models.Enums;

namespace NCLims.Business.Lims6000.Results;

public class AnalyteLookupVm
{
    public int AnalyteId { get; set; }
    public double? InstrumentLLOQ { get; set; }
    public double? InstrumentULOQ { get; set; }

    #region Binding Properties
    public string AnalyteName { get; set; }
    public string? InstrumentLLOQFmt => InstrumentLLOQ.FormatDouble(2, DecimalFormatType.DigitsAfterTheDecimalPoint);
    public string? InstrumentULOQFmt => InstrumentULOQ.FormatDouble(0, DecimalFormatType.DigitsAfterTheDecimalPoint);
    public int Order { get; set; }
    public bool IsComputed { get; set; }


    #endregion
}