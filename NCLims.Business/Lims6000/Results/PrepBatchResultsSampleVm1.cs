using System;
using System.Collections.Generic;
using NCLims.Data.Utilities;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Business.Lims6000.Results;

public abstract class PrepBatchResultsSampleVm
{
    public int PrepBatchSampleId { get; set; }
    public DateTime? AcquiredOn { get; set; }
    public double? SampleWeightG { get; set; }
    public double? VolumeMl { get; set; }
    public double? Dilution { get; set; }
    public double? MoisturePc { get; set; }
    public int Order { get; set; }
    public QCStatus? QCStatus { get; set; }
    public ControlSampleType ControlSampleType { get; set; }
    public SopBatchPositionType SopBatchPositionType { get; set; }


    #region Binding Properties
    public string LabSampleNr { get; set; }

    public string TypeName => ControlSampleType == ControlSampleType.None
        ? ControlSampleType.GetDescription()
        : ControlSampleType.ToString();
    public string ReportingDisposition { get; set; }

    public string SampleWeightGFmt => SampleWeightG.FormatDouble(4, DecimalFormatType.DigitsAfterTheDecimalPoint) ?? "-";
    public string VolumeMlFmt => VolumeMl.FormatDouble(4, DecimalFormatType.DigitsAfterTheDecimalPoint) ?? "-";
    public string DilutionFmt => Dilution.FormatDouble(4, DecimalFormatType.DigitsAfterTheDecimalPoint) ?? "-";
    public string? ItemCategory { get; set; }

    public string MoisturePcFmt => MoisturePc is null
        ? "-"
        : $"{MoisturePc.FormatDouble(4, DecimalFormatType.DigitsAfterTheDecimalPoint)}%";


    #endregion
}

public class PrepBatchResultsTestSampleVm1 : PrepBatchResultsSampleVm
{
    public List<PrepBatchTestSampleAnalyteResultsVm1> PrepBatchTestSampleAnalyteResultsVm1s { get; set; } = [];
}

public class PrepBatchResultsBlankSampleVm1 : PrepBatchResultsSampleVm
{
    public List<PrepBatchBlankResultsSampleAnalyteVm1> PrepBatchBlankResultsSampleAnalyteVm1s { get; set; } = [];
}

public class PrepBatchResultsDupSampleVm1 : PrepBatchResultsSampleVm
{
    public PrepBatchResultsTestSampleVm1? PrepBatchPartner { get; set; }

    public List<PrepBatchDupResultsSampleAnalyteVm1> PrepBatchDupResultsSampleAnalyteVm1s { get; set; } = [];


    #region Binding Properties

    public string? PartnerLabSampleNr => PrepBatchPartner?.LabSampleNr;

    public string? PartnerTypeName => PrepBatchPartner?.TypeName;


    public string? PartnerSampleWeightGFmt => PrepBatchPartner?.SampleWeightGFmt;
    public string? PartnerVolumeMlFmt => PrepBatchPartner?.VolumeMlFmt;
    public string? PartnerDilutionFmt => PrepBatchPartner?.DilutionFmt;
    public string? PartnerItemCategoryFmt => PrepBatchPartner?.ItemCategory;
    public string? PartnerMoisturePcFmt => PrepBatchPartner?.MoisturePcFmt;

    #endregion

}

