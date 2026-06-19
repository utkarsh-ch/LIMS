using System.Collections.Generic;
using System.Linq;
using Ardalis.GuardClauses;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Business.Lims6000;

public interface IPassFailCompleteService
{
    void SamplePanelPassFailComplete(
        IEnumerable<SampleAnalyteReportableResult> samplePanelampleAnalyteReportableResults);

    void SetAggregatePassFail(
        IEnumerable<SampleAnalyteReportableResult> samplePanelampleAnalyteReportableResults);
}

public class PassFailCompleteService : IPassFailCompleteService
{
    private readonly IAnalyticalBatchUtilities _anBatchUtilities;

    public PassFailCompleteService(IAnalyticalBatchUtilities anBatchUtilities)
    {
        _anBatchUtilities = anBatchUtilities;
    }

    public virtual void SamplePanelPassFailComplete(
        IEnumerable<SampleAnalyteReportableResult> samplePanelampleAnalyteReportableResults)
    {
        Guard.Against.Null(samplePanelampleAnalyteReportableResults,
            nameof(samplePanelampleAnalyteReportableResults));

        var resultsGroupedByAssayRequest = samplePanelampleAnalyteReportableResults
            .GroupBy(saar => saar.NavToSampleAssay)
            .ToList();

        var allowPartialAnalyteResults = samplePanelampleAnalyteReportableResults.First().NavToFirstAnalyticalBatchSop
            .AllowPartialAnalyteResults;

        foreach (var groupedResults in resultsGroupedByAssayRequest)
        {
            if (!groupedResults.Any())
                groupedResults.Key.PassFailComplete = PassFailComplete.NoResult;

            else if (groupedResults.Any(r => r.Failed ?? false))
                groupedResults.Key.PassFailComplete = PassFailComplete.Fail;

            else if (groupedResults.All(saar => saar.AverageResult is null))
                groupedResults.Key.PassFailComplete = PassFailComplete.NoResult;

            else if (!allowPartialAnalyteResults
                     && groupedResults.Any(saar => saar.AverageResult is null))
                groupedResults.Key.PassFailComplete = PassFailComplete.MissingResults;

            if (groupedResults.All(saar => saar.ActionLimit is null))
                groupedResults.Key.PassFailComplete = PassFailComplete.Complete;

            else if (groupedResults.All(saar => saar.Failed ?? false))
                groupedResults.Key.PassFailComplete = PassFailComplete.Pass;

            else
                groupedResults.Key.PassFailComplete = PassFailComplete.Complete;
        }
    }

    public virtual void SetAggregatePassFail(
        IEnumerable<SampleAnalyteReportableResult> sampleAnalyteReportableResults)
    {
        Guard.Against.Null(sampleAnalyteReportableResults,
            nameof(sampleAnalyteReportableResults));
        var sop = sampleAnalyteReportableResults.First().NavToFirstAnalyticalBatchSop;
        var rollupRsd = sop.RollupRsd;
        var limitCompareType = sop.ActionLimitComparisonType;

        if (rollupRsd)
            foreach (var sampleReportableResult in sampleAnalyteReportableResults)
                sampleReportableResult.Failed = _anBatchUtilities
                    .Compare(sampleReportableResult.Rsd, limitCompareType,
                        sampleReportableResult.ActionLimit);

        else
            foreach (var sampleReportableResult in sampleAnalyteReportableResults)
                sampleReportableResult.Failed = _anBatchUtilities
                    .Compare(sampleReportableResult.AverageResult, limitCompareType,
                        sampleReportableResult.ActionLimit);
    }
}