using System;
using System.Collections.Generic;
using System.Linq;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Business.Lims6000;

public interface IAnalyticalBatchUtilities
{
    bool ReportPercent(IEnumerable<AnalyticalBatchSampleAnalyteResult> sampleAnalyteResults);
    bool? Compare(double? a, NcComparisonType comparisonType, double? b);
}

public class AnalyticalBatchUtilities : IAnalyticalBatchUtilities
{
    public AnalyticalBatchUtilities()
    {
    }

    public bool ReportPercent(IEnumerable<AnalyticalBatchSampleAnalyteResult> sampleAnalyteResults)
    {
        var firstResult = sampleAnalyteResults.First();
        var sopPreference = firstResult.NavToAnalyticalBatchSop.ReportPercentType;
        var itemTypePreference =
            (firstResult.AnalyticalBatchSample as AnalyticalBatchPrepManifestSample)?.NavToSample.ItemCategory.ItemType
            .ReportPercent;

        return sopPreference switch
        {
            ReportPercentType.ReportPercent => true,
            ReportPercentType.DoNotReportPercent => false,
            ReportPercentType.DeferToItemType => itemTypePreference ?? false,
            _ => throw new InvalidOperationException("Unknown Sop Report Percent Preference"),
        };
    }

    public bool? Compare(double? a, NcComparisonType comparisonType, double? b)
    {
        if (a is null || b is null) return null;
        return comparisonType switch
        {
            NcComparisonType.GreaterThan => a > b,
            NcComparisonType.LessThan => a < b,
            NcComparisonType.LessThanOrEqualTo => a <= b,
            NcComparisonType.GreaterThanOrEqualTo => a >= b,
            _ => throw new ArgumentOutOfRangeException(nameof(comparisonType), comparisonType, null)
        };
    }


}