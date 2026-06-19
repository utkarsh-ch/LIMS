using System;
using System.Collections.Generic;
using System.Linq;
using NCLims.Models.Enums;

namespace NCLims.Business.Lims6000.Results;

public class InternalStandardResultsVm
{
    public bool NoneFound { get; set; }
    public int AnalyticalBatchId { get; set; }
    public string LabBatchNr { get; set; }
    public DateTime ReviewDate { get; set; } = DateTime.Now;
    public string ReviewedBy { get; set; } = "Adam Scavone";
    public int AnalyteId { get; set; }
    public string? AnalyteName { get; set; }  
    public int WarningStdFactor { get; set; }
    public int ConfidenceStdFactor { get; set; }
    public int TestStdFactor { get; set; }

    public List<InternalStandardResultsSamplePeakAreaVm> Samples { get; set; } = [];
    public double? StdDev => IncludedPeakAreas.StdDev();
    public double? RsdPc => IncludedPeakAreas.Rsd(StdDev);


    public double? Mean => IncludedPeakAreas.Average();  // Mean
    public double? WarningStd => WarningStdFactor * StdDev; // UWL or WLs
    public double? ConfidenceStd => ConfidenceStdFactor * StdDev; // UCL or CLs
    public double? TestStd => TestStdFactor * StdDev; // URL or TLs


    public int? MeanFmt => (Int32?)Mean;

    public int NumOutsideTestStdFmt
    {
        get
        {
            ValidateSamples();
            return Samples.Count(s => 
                s.StdDeviationType == StdDeviationType.OutsideTestStd);
        }
    }

    public int NumOutsideConfidenceStdFmt
    {
        get
        {
            return NumOutsideTestStdFmt +
                   Samples.Count(s => 
                       s.StdDeviationType == StdDeviationType.OutsideConfidenceStd);
        }
    }

    public int NumOutsideWarningStdFmt
    {
        get
        {
            return NumOutsideTestStdFmt + NumOutsideConfidenceStdFmt +
                   Samples.Count(s => 
                       s.StdDeviationType == StdDeviationType.OutsideWarningStd);
        }
    }

  
    public int? StdDevFmt => (int?)StdDev;
    public string? RsdPcFmt => RsdPc.FormatDouble(2, DecimalFormatType.DigitsAfterTheDecimalPoint) + "%";


    private List<InternalStandardResultsSamplePeakAreaVm> IncludedNonNullSamples => Samples
        .Where(spa =>
            spa is { ExcludeFromStats: false, PeakArea: not null })
        .ToList();

    private List<double> IncludedPeakAreas => IncludedNonNullSamples
        .Select(s => s.PeakArea!.Value)
        .ToList();

    private void ValidateSamples()
    {
        var warningStd = WarningStd;
        var confidenceStd = ConfidenceStd;
        var testStd = TestStd;

        foreach (var sample in Samples)
        {
            sample.StdDeviationType = StdDeviationType.None;
            if (sample.PeakArea is null) sample.StdDeviationType = StdDeviationType.None;
            else if (sample.PeakArea > warningStd) sample.StdDeviationType = StdDeviationType.OutsideWarningStd;
            else if (sample.PeakArea > confidenceStd) sample.StdDeviationType = StdDeviationType.OutsideTestStd;
            else if (sample.PeakArea > testStd) sample.StdDeviationType = StdDeviationType.OutsideTestStd;
        }
    }

}