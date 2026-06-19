using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using EnumerableExtensions;
using NCLims.Models;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Business.Lims6000.Analysis;

public interface IAggregateRollupMethod
{
    AggregateRollupMethod Create(AggregateRollupMethodType rollupType);
}

public class AggregateRollupMethod(IAnalyticalBatchUtilities analyticalBatchUtilities) : IAggregateRollupMethod
{
    public AggregateRollupMethod Create(AggregateRollupMethodType rollupType)
    {
        return rollupType switch
        {
            AggregateRollupMethodType.PotFlower => new PotFlowerAggregateRollupMethod(analyticalBatchUtilities),
            AggregateRollupMethodType.PotProduct => new PotProductAggregateRollupMethod(analyticalBatchUtilities),
            _ => throw new ArgumentOutOfRangeException(nameof(rollupType), rollupType, null)
        };
    }

    public virtual void RollupAnalyteResultsToReportableResults(
         IEnumerable<AnalyteLimit> limits,
         IEnumerable<SampleAnalyteReportableResult> sampleAnalyteReportableResults)
    {
        ArgumentNullException.ThrowIfNull(limits);
        if (sampleAnalyteReportableResults == null)
            throw new ArgumentNullException(nameof(sampleAnalyteReportableResults));
        var results = sampleAnalyteReportableResults.ToList();
        
        ClearReportableResults(results);
        SetLimits(limits, results);
        SetLoqs(results);
        RollupStatistics(results);
        PostRollupAverageForComputedAnalytes(results);
        RollupLoqStatus(results);
        RollupServingAndContainerResults(results);
        EvaluateLimits(results);
    }

    private void ClearReportableResults(IEnumerable<SampleAnalyteReportableResult> sampleAnalyteReportableResults)
    {
        foreach (var sampleAnalyteReportableResult in sampleAnalyteReportableResults)
            sampleAnalyteReportableResult.ClearResults();
    }

    public virtual void RollupServingAndContainerResults(IEnumerable<SampleAnalyteReportableResult> sampleAnalyteReportableResults)
    {
        var sop = sampleAnalyteReportableResults.FirstOrDefault().NavToFirstAnalyticalBatchSop;

        foreach (var saar in sampleAnalyteReportableResults)
        {
            var sars = saar.AnalyticalBatchSampleAnalyteResults
                .Where(sar => !sar.AnalyticalBatchSample?.Excluded ?? false)
                .ToList();
            saar.ServingResult = sars.Select(sar => sar.ServingConcentration).Average();
            saar.ContainerResult = sars.Select(sar => sar.ContainerConcentration).Average();
        }
    }

    public virtual void RollupLoqStatus(IEnumerable<SampleAnalyteReportableResult> sampleAnalyteReportableResults)
    {
        foreach (var saar in sampleAnalyteReportableResults)
        {
            var sampleResults = saar.AnalyticalBatchSampleAnalyteResults
                .Where(sar => !sar.AnalyticalBatchSample?.Excluded ?? false)
                .ToList();

            var sampleReplicateOrderedBySampleWeight = sampleResults
                .OrderBy(sr => sr.AnalyticalBatchPrepManifestSample.PrepBatchManifestSample.SampleWeightG);

            var heaviestSampleReplicate = sampleReplicateOrderedBySampleWeight.Last();
            saar.LLoq = heaviestSampleReplicate.LLoq;

            var lightestSampleReplicate = sampleReplicateOrderedBySampleWeight.First();
            saar.ULoq = lightestSampleReplicate.ULoq;
        }
    }

    public virtual void PostRollupAverageForComputedAnalytes(IEnumerable<SampleAnalyteReportableResult> sampleAnalyteReportableResults)
    {
        if (sampleAnalyteReportableResults == null)
            throw new ArgumentNullException(nameof(sampleAnalyteReportableResults));

        var computedAnalyteReportableResults = sampleAnalyteReportableResults
            .Where(saar => saar.NavToAnalyticalBatchSopAnalyte.Computed);

        if (!computedAnalyteReportableResults.Any()) return;

        var sop = sampleAnalyteReportableResults.First().NavToFirstAnalyticalBatchSop;
        var precision = sop.SignificantDigits;
        var decimalFormatType = sop.DecimalFormatType;

        foreach (var csaar in computedAnalyteReportableResults)
        {
            var constituentAnalytesAndWeightings = csaar.NavToAnalyticalBatchSopAnalyte.ComputedAnalyteConstituents;
            if (constituentAnalytesAndWeightings is null || !constituentAnalytesAndWeightings.Any())
                continue;

            double? weightedSum = null;
            foreach (var x in constituentAnalytesAndWeightings)
            {
                var constituent = sampleAnalyteReportableResults
                    .Single(saar => saar.NavToAnalyticalBatchSopAnalyte.Analyte.Cas.Equals(x.Cas,
                        StringComparison.InvariantCultureIgnoreCase));
                if (constituent.AverageResult is null) break;

                var roundedConstituentAverageValueString =
                    constituent.AverageResult.FormatDouble(precision, decimalFormatType);
                var roundedConsituentAverageValue = Convert.ToDouble(roundedConstituentAverageValueString);
                weightedSum = (weightedSum ?? 0) + roundedConsituentAverageValue * x.Weight;
            }
        }
    }

    public virtual void EvaluateLimits(IEnumerable<SampleAnalyteReportableResult> sampleAnalyteReportableResults)
    {
        var aSampleResult = sampleAnalyteReportableResults
            .SelectMany(sagr => sagr.AnalyticalBatchSampleAnalyteResults)
            .FirstOrDefault();

        if (aSampleResult is null) return;

        var sop = aSampleResult.NavToAnalyticalBatchSop;

        var index = 0;
        foreach (var aggResult in sampleAnalyteReportableResults)
            aggResult.Failed = analyticalBatchUtilities.Compare(aggResult.AverageResult, sop.ActionLimitComparisonType,
                aggResult.ActionLimit);
    }

    public virtual AnalyticalBatchSampleAnalyteResult HeaviestAnalyticalBatchSampleResult(
         IEnumerable<AnalyticalBatchSampleAnalyteResult> sampleAnalyteResults)
    {
        if (sampleAnalyteResults == null) throw new ArgumentNullException(nameof(sampleAnalyteResults));

        var ret = sampleAnalyteResults
            .OrderBy(sar => sar.AnalyticalBatchPrepManifestSample.PrepBatchManifestSample.SampleWeightG)
            .Last();
        return ret;
    }

    public virtual AnalyticalBatchSampleAnalyteResult LightestAnalyticalBatchSampleResult(
         IEnumerable<AnalyticalBatchSampleAnalyteResult> sampleAnalyteResults)
    {
        if (sampleAnalyteResults == null) throw new ArgumentNullException(nameof(sampleAnalyteResults));

        var ret = sampleAnalyteResults
            .OrderBy(sar => sar.AnalyticalBatchPrepManifestSample.PrepBatchManifestSample.SampleWeightG)
            .First();
        return ret;
    }

    public virtual void SetLoqs(IEnumerable<SampleAnalyteReportableResult> sampleAnalyteReportableResults)
    {
        if (sampleAnalyteReportableResults == null)
            throw new ArgumentNullException(nameof(sampleAnalyteReportableResults));

        var percentScaling = sampleAnalyteReportableResults.First().NavToFirstAnalyticalBatchSop.PercentScaleFactor;

        foreach (var aggResult in sampleAnalyteReportableResults)
        {
            aggResult.LLoq = null;
            aggResult.ULoq = null;
            aggResult.PercentScaling = percentScaling;

            var eligibleSampleAnalyteResults = aggResult.NonExcludedDetectableSampleResultsWithConcentration
                .ToList();

            if (!eligibleSampleAnalyteResults.Any()) continue;

            aggResult.LLoq = HeaviestAnalyticalBatchSampleResult(eligibleSampleAnalyteResults).LLoq;
            aggResult.ULoq = LightestAnalyticalBatchSampleResult(eligibleSampleAnalyteResults).ULoq;
        }
    }

    public virtual void RollupStatistics(IEnumerable<SampleAnalyteReportableResult> sampleAnalyteReportableResults)
    {
        if (sampleAnalyteReportableResults == null)
            throw new ArgumentNullException(nameof(sampleAnalyteReportableResults));

        var firstAggResult = sampleAnalyteReportableResults.First();
        var sop = firstAggResult.NavToFirstAnalyticalBatchSop;
        var percentScaling = sop.PercentScaleFactor;
        var reportPercent = ReportPercent(firstAggResult);

        foreach (var aggResult in sampleAnalyteReportableResults)
        {
            var x = aggResult.Analyte.Name;

            var debugInfo = $"Analyte: {aggResult.Analyte.Name}, " +
                $"Conc:{aggResult.SampleResultsWithConcentration.Count()}, " +
                            $"Complete: {aggResult.CompleteResultSet}, " +
                            $"Excluded: {aggResult.ExcludedSampleResults.Count()}, " +
                            $"Undetectable: {aggResult.UnDetectableSampleResults.Count()}";

            Debug.WriteLine(debugInfo);

            var nonExcludedDetectableSampleResultsWithConcentration =
                aggResult.NonExcludedDetectableSampleResultsWithConcentration.ToList();

            aggResult.CompleteResultSet = aggResult.IsSampleSetComplete;

            if (!nonExcludedDetectableSampleResultsWithConcentration.Any())
            {
                aggResult.AverageResult = 0D;
            }
            else
            {
                var concentrations = nonExcludedDetectableSampleResultsWithConcentration
                    .Select(r => r.Concentration.Value)
                    .ToList();
                aggResult.AverageResult = concentrations.Average();
                aggResult.StdDev = concentrations.StdDev();
                aggResult.Rsd = concentrations.Rsd(aggResult.StdDev);
                aggResult.Rpd = concentrations.Count == 2 ? MathExtensions.Rpd(concentrations[0], concentrations[1]) : null;
            }

            aggResult.PercentScaling = percentScaling;
            aggResult.ReportPercent = reportPercent;
        }
    }

    private bool ReportPercent(SampleAnalyteReportableResult aggResult)
    {
        var sop = aggResult.NavToFirstAnalyticalBatchSop;
        var itemCategory = aggResult.NavToSample.ItemCategory;

        return sop.ReportPercentType switch
        {
            ReportPercentType.DoNotReportPercent => false,
            ReportPercentType.ReportPercent => true,
            ReportPercentType.DeferToItemType => itemCategory.ItemType.ReportPercent,
            _ => throw new ArgumentOutOfRangeException($"{sop.ReportPercentType}")
        };
    }

    public virtual void SetLimits(IEnumerable<AnalyteLimit> limits, IEnumerable<SampleAnalyteReportableResult> sampleAnalyteReportableResults)
    {
        if (limits == null) throw new ArgumentNullException(nameof(limits));
        if (sampleAnalyteReportableResults == null) throw new ArgumentNullException(nameof(sampleAnalyteReportableResults));

        if (IsSuppressLimits(sampleAnalyteReportableResults)) return;

        foreach (var saar in sampleAnalyteReportableResults)
        {
            var limit = limits.SingleOrDefault(l => l.AnalyteId == saar.NavToAnalyticalBatchSopAnalyte.AnalyteId);
            if (limit == null) continue;
            saar.ActionLimit = limit.UpperLimit;
            saar.ServingLimitMg = limit.ServingLimitMg;
            saar.ContainerLimitMg = limit.ContainerLimitMg;
        }
    }

    public virtual bool IsSuppressLimits(IEnumerable<SampleAnalyteReportableResult> sampleAnalyteReportableResults)
    {
        ArgumentNullException.ThrowIfNull(sampleAnalyteReportableResults);
        if (sampleAnalyteReportableResults.IsEmpty())
            throw new ArgumentOutOfRangeException("sampleAnalyteReportableResults is empty.");

        var sample = sampleAnalyteReportableResults.First().NavToSample;
        return sample.ItemCategory.SuppressLimits;
    }
}

public class PotFlowerAggregateRollupMethod(IAnalyticalBatchUtilities analyticalBatchUtilities)
    : AggregateRollupMethod(analyticalBatchUtilities);

public class PotProductAggregateRollupMethod(IAnalyticalBatchUtilities analyticalBatchUtilities)
    : AggregateRollupMethod(analyticalBatchUtilities);