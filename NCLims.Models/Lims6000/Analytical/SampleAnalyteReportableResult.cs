using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace NCLims.Models.Lims6000.Analytical;

public class SampleAnalyteReportableResult : BaseModel
{
    public double? AverageResult { get; set; }
    [NotMapped]
    public double? ReportingResult => ReportPercent ? AverageResult / PercentScaling : AverageResult;
    public double? ContainerResult { get; set; }
    public double? ServingResult { get; set; }
    public double? LLoq { get; set; }
    [NotMapped]
    public double? ReportingLLoq => ReportPercent ? LLoq / PercentScaling : LLoq;
    public double? ULoq { get; set; }
    [NotMapped]
    public double? ReportingULoq => ReportPercent ? ULoq / PercentScaling : ULoq;
    public double? PercentScaling { get; set; }
    public bool ReportPercent { get; set; }
    public double? StdDev { get; set; }
    public double? Rsd { get; set; }
    public double? Rpd { get; set; }
    public double? ActionLimit { get; set; }
    public double? ServingLimitMg { get; set; }
    public double? ContainerLimitMg { get; set; }
    public bool? BelowLLoq { get; set; }
    public bool? ExceedsULoq { get; set; }
    public bool CompleteResultSet { get; set; }

    public bool? Failed { get; set; }

    public bool? PotencyOffTarget { get; set; }

    public double? PotencyTargetDifference { get; set; }

    public float? PotencyTargetLow { get; set; }
    public float? PotencyTargetHigh { get; set; }

    public int? DisplayOrder { get; set; }

    public int AnalyteId { get; set; }
    public Analyte Analyte { get; set; }

    public int SampleAssayId { get; set; }
    public SampleAssay SampleAssay { get; set; }

    public ICollection<AnalyticalBatchSampleAnalyteResult> AnalyticalBatchSampleAnalyteResults { get; set; } =
        new List<AnalyticalBatchSampleAnalyteResult>();

    #region Graph Navigation
    [NotMapped] public bool HasAnySampleResults => AnalyticalBatchSampleAnalyteResults?.Any() ?? false;

    [NotMapped]
    public IEnumerable<AnalyticalBatchSampleAnalyteResult> SampleResultsWithConcentration
        => AnalyticalBatchSampleAnalyteResults.Where(r => r.HasConcentration);

    [NotMapped]
    public IEnumerable<AnalyticalBatchSampleAnalyteResult> ExcludedSampleResults
        => AnalyticalBatchSampleAnalyteResults.Where(r => r.IsExcluded);

    [NotMapped]
    public IEnumerable<AnalyticalBatchSampleAnalyteResult> UnDetectableSampleResults
        => AnalyticalBatchSampleAnalyteResults.Where(r => !r.IsDetectable);

    [NotMapped]
    public IEnumerable<AnalyticalBatchSampleAnalyteResult> OutOfRangeSampleResults
        => AnalyticalBatchSampleAnalyteResults.Where(r => r.IsOutOfRange);

    [NotMapped]
    public IEnumerable<AnalyticalBatchSampleAnalyteResult> NonExcludedDetectableSampleResultsWithConcentration
        => SampleResultsWithConcentration
            .Except(ExcludedSampleResults)
            .Except(UnDetectableSampleResults);

    [NotMapped] public bool IsSampleSetComplete => !SampleResultsWithConcentration.Any();

    [NotMapped]
    public AnalyticalBatchSampleAnalyteResult NavToFirstSampleAnalyteResult =>
        AnalyticalBatchSampleAnalyteResults.FirstOrDefault();

    [NotMapped]
    public AnalyticalBatchSop NavToFirstAnalyticalBatchSop => NavToFirstSampleAnalyteResult.NavToAnalyticalBatchSop;

    [NotMapped]
    public AnalyticalBatchSopAnalyte NavToAnalyticalBatchSopAnalyte =>
        NavToFirstSampleAnalyteResult.AnalyticalBatchSopAnalyte;

    [NotMapped] public Sample NavToSample => NavToSampleAssay.Sample;

    [NotMapped] public SampleAssay NavToSampleAssay => SampleAssay;

    [NotMapped] public Manifest NavToManifest => NavToSample.Manifest;

    #endregion

    public void ClearResults()
    {
        AverageResult = null;
        ContainerResult = null;
        ServingResult = null;
        LLoq = null;
        BelowLLoq = null;
        ExceedsULoq = null;
        CompleteResultSet = false;
        Failed = null;
    }
}






