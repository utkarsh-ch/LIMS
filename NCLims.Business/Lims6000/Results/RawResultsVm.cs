using System;
using System.Collections.Generic;
using NCLims.Models.Enums;
using NCLims.Utilities.Constants;

namespace NCLims.Business.Lims6000.Results;

public class RawSampleResultsVm
{
 
    #region Binding Properties
    public int SampleOrder { get; set; }
    public string AnalyticaBatchNr { get; set; }
    public string SampleName { get; set; }
    public string LimsStatus { get; set; }
    public string DataFileName { get; set; }
    public int? Vial { get; set; }
    public string Type { get; set; }

    public string SampleWeightGFmt => SampleWeightG is null
        ? "-"
        : SampleWeightG.FormatDouble(3, DecimalFormatType.DigitsAfterTheDecimalPoint);

    public string DilutionFmt => Dilution is null
        ? "-"
        : ((int)Dilution).ToString();

    public string VolumeLFmt => VolumeL is null
        ? "-"
        : VolumeL.FormatDouble(3, DecimalFormatType.DigitsAfterTheDecimalPoint);

    public bool Excluded { get; set; }
    public string RawReadingUnits { get; set; }
    public string ConcentrationUnits { get; set; }

    public string AnalysisDateFmt => AnalysisDate.ToString(TimeFormats.QCShortDateTime);
    public List<RawResultsAnalytesVm> RawResultsAnalytes { get; set; }
    public List<RawResultsAnalytesVm> InternalStandardAreas { get; set; }

    #endregion

    #region Support Properties

    public double? SampleWeightG { get; set; }
    public double? VolumeL { get; set; }
    public double? Dilution { get; set; }
    public int AnalyticalBatchSampleId { get; set; }


    public DateTime AnalysisDate { get; set; }
    public int Precision { get; set; }
    public DecimalFormatType DecimalFormatType { get; set; }
    #endregion


}