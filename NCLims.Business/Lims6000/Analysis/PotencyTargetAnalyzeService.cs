//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.EntityFrameworkCore;
//using NCLims.Data;
//using NCLims.Models;
//using NCLims.Models.Enums;
//using NCLims.Models.Lims6000.Analytical;

//namespace NCLims.Business.Lims6000.Analysis;

//public interface IPotencyTargetAnalysisService
//{
//    bool ForceReAnalyze { get; set; }
//    Task UpdatePotencyTargetByManifestId(int manifestId, NCLimsContextFactory ctxFactory);
//    Task UpdatePotencyTargetBySampleId(int sampleId, NCLimsContextFactory ctxFactory);
//    Task UpdatePotencyTarget(SamplePanel samplePanel, NCLimsContext ctx, bool backFill = false);
//}

//public class PotencyTargetAnalysisService : IPotencyTargetAnalysisService
//{
//    private readonly NCLimsContextFactory _ctxFactory;
//    private const int HistoricalDays = 548;
//    private List<string> ThcClassAnalytes = new List<string> { "TOTTHC" };
//    private List<string> CbdClassAnalytes = new List<string> { "TOTCBD" };

//    // Used for development and testing.
//    public bool ForceReAnalyze { get; set; } = true;

//    public PotencyTargetAnalysisService(NCLimsContextFactory ctxFactory)
//    {
//        _ctxFactory = ctxFactory;
//    }

//    // Manages its own context and saves changes.
//    public async Task UpdatePotencyTargetByManifestId(int manifestId, NCLimsContextFactory ctxFactory)
//    {
//        if (manifestId <= 0) throw new ArgumentOutOfRangeException(nameof(manifestId));

//        var ctx = ctxFactory.Create;
//        var sampleIds = await ctx.Samples
//            .Where(s => s.ManifestId == manifestId)
//            .Select(s => s.Id)
//            .ToListAsync();

//        foreach (var sampleId in sampleIds)
//        {
//            await UpdatePotencyTargetBySampleId(sampleId, ctxFactory);
//        }
//    }

//    // Manages its own context and saves changes.
//    public async Task UpdatePotencyTargetBySampleId(int sampleId, NCLimsContextFactory ctxFactory)
//    {
//        var ctx = ctxFactory.Create;
//        var sampleGraph = new SampleGraph(null);

//        await sampleGraph.GetSample(sampleId, ctx, null);
//        var potPanel = sampleGraph.Sample.SamplePanels
//            .Single(sp => sp.Panel.PanelType == Panel.PanelTypes.Cannabinoid);
//        await UpdatePotencyTarget(potPanel, ctx);
//        await ctx.SaveChangesAsync();
//    }

//    // Assumes samplepanel is part of a SampleGraph.
//    public async Task UpdatePotencyTarget(SamplePanel samplePanel, NCLimsContext ctx, bool backFill = false)
//    {
//        FillUOMIfNull(ctx, samplePanel);

//        var targetInfo = await DeterminePotencyTargetType(samplePanel, ctx);
//        var potencyTargetType = targetInfo.Item1;
//        var otherSamplePanelIdsOfSameKind = targetInfo.Item2;
//        Debug.WriteLine($"--------------------- PotencyTargetType = {potencyTargetType.ToString()}");

//        var potencyTargetGroup = samplePanel.Sample.ItemCategory.PotencyTargetGroup;
//        var thcClassAnalyteIds = await FetchAnalyteIds(ThcClassAnalytes, ctx);
//        var cbdClassAnalyteIds = samplePanel.SampleAnalyteAggregateResults
//            .Select(spa => spa.AnalyteId)
//            .Except(thcClassAnalyteIds)
//            .ToList();

//        switch (potencyTargetType)
//        {
//            case null:
//                return;
//            case PotencyTargetType.UserSupplied:
//                ClearPotencySampleResults(samplePanel);
//                ClearAllAnalyteResults(samplePanel);
//                var analyteIds = thcClassAnalyteIds.Concat(cbdClassAnalyteIds).ToList();
//                await ApplyUserSuppliedTargetMethod(samplePanel, analyteIds, potencyTargetGroup);
//                break;

//            case PotencyTargetType.HistoricalAverage:
//                ClearPotencySampleResults(samplePanel);
//                ClearAllAnalyteResults(samplePanel);
//                ClearAllTargetValues(samplePanel);
//                analyteIds = thcClassAnalyteIds;
//                await ApplyHistoricalAverageMethod(samplePanel, analyteIds, otherSamplePanelIdsOfSameKind, potencyTargetGroup, ctx);
//                break;

//            case PotencyTargetType.ManifestAverage:
//                ClearPotencySampleResults(samplePanel);
//                ClearAllAnalyteResults(samplePanel);
//                ClearAllTargetValues(samplePanel);
//                if (!(await AllOtherSamplePanelsHaveResults(otherSamplePanelIdsOfSameKind, ctx)))
//                    return;
//                analyteIds = thcClassAnalyteIds;
//                await ApplyManifestAverageMethod(samplePanel, analyteIds, otherSamplePanelIdsOfSameKind,
//                    potencyTargetGroup, ctx, backFill);
//                break;

//            case PotencyTargetType.ManifestPair:
//                ClearPotencySampleResults(samplePanel);
//                ClearAllAnalyteResults(samplePanel);
//                ClearAllTargetValues(samplePanel);
//                if (!(await AllOtherSamplePanelsHaveResults(otherSamplePanelIdsOfSameKind, ctx)))
//                    return;
//                analyteIds = thcClassAnalyteIds;
//                await ApplyManifestPairMethod(samplePanel, analyteIds, otherSamplePanelIdsOfSameKind, 
//                    potencyTargetGroup, ctx, backFill);
//                break;

//            default:
//                throw new ArgumentOutOfRangeException(nameof(potencyTargetType), "Unknown type.");
//        }
//    }

//    private async Task<Tuple<PotencyTargetType?, List<int>>> DeterminePotencyTargetType(SamplePanel samplePanel, NCLimsContext ctx)
//    {
//        var manifestSamplePanelIdsOfSameKind = await FindManifestSamplePanelIdsOfSameKind(samplePanel, ctx);
//        var currentPotencyTargetType = samplePanel.Sample.PotencyTargetType;

//        if (!manifestSamplePanelIdsOfSameKind.Any())  // No same-kind samplepanels in the manifest.
//        {
//            var allAnalyteClasses = ThcClassAnalytes.Concat(CbdClassAnalytes).ToList();
//            var allAnalyteClassesIds = await FetchAnalyteIds(allAnalyteClasses, ctx);

//            var anyUserSuppliedTargets = samplePanel.SampleAnalyteAggregateResults
//                .Where(spa => allAnalyteClassesIds.Contains(spa.AnalyteId))
//                .Any(spa =>
//                    spa.PotencyTargetLow != null
//                    || spa.PotencyTargetHigh != null);

//            if (anyUserSuppliedTargets && currentPotencyTargetType is PotencyTargetType.UserSupplied) 
//                return new Tuple<PotencyTargetType?, List<int>>(PotencyTargetType.UserSupplied, new List<int>());

//            var historicalSamplePanelIdsOfSameKind = await FindHistoricalSamplePanelIdsOfSameKindWithResults(samplePanel, ctx);
//            if (historicalSamplePanelIdsOfSameKind.Any())
//                return new Tuple<PotencyTargetType?, List<int>>(PotencyTargetType.HistoricalAverage,
//                    historicalSamplePanelIdsOfSameKind);

//            return new Tuple<PotencyTargetType?, List<int>>(null, new List<int>());
//        }
//        else  // There are same-kind samplepanels in the manifest.
//        {
//            if (manifestSamplePanelIdsOfSameKind.Count == 1)  // One other same-kind sample in the manifest.
//                return new Tuple<PotencyTargetType?, List<int>>(PotencyTargetType.ManifestPair,
//                    manifestSamplePanelIdsOfSameKind);

//            if (manifestSamplePanelIdsOfSameKind.Count > 1)  // More than one other same-kind sample in the manifest.
//                return new Tuple<PotencyTargetType?, List<int>>(PotencyTargetType.ManifestAverage,
//                    manifestSamplePanelIdsOfSameKind);
//        }
//        return new Tuple<PotencyTargetType?, List<int>>(null, new List<int>());
//    }


//    private async Task ApplyUserSuppliedTargetMethod(
//        SamplePanel samplePanel,
//        List<int> analyteIds,
//        PotencyTargetGroup potencyTargetGroup)
//    {
//        ClearPotencySampleResults(samplePanel);
//        var sampleAnalyteAggregateResults = sampleAnalyteAggregateResultsByAnalyteIds(samplePanel, analyteIds);
//        var hasAnalysisResults = HasAnalysisResults(sampleAnalyteAggregateResults.First());

//        if (!hasAnalysisResults)
//        {
//            ClearAllAnalyteResults(samplePanel);
//            return;
//        }
   
//        foreach (var sampleAnalyteAggregateResult in sampleAnalyteAggregateResults)
//        {
//            if (HasPotencyUserTargetRange(sampleAnalyteAggregateResult))
//                ApplyPotencyUserTargetRangeRule(sampleAnalyteAggregateResult, potencyTargetGroup);

//            if (HasPotencyUserTarget(sampleAnalyteAggregateResult))
//                ApplyPotencyUserTargetRule(sampleAnalyteAggregateResult, potencyTargetGroup);
//        }

//        samplePanel.Sample.PotencyTargetType = PotencyTargetType.UserSupplied;
//    }

//    private async Task ApplyHistoricalAverageMethod(
//    SamplePanel samplePanel,
//    List<int> analyteIds,
//    List<int> samplePanelIdsOfSameKind,
//    PotencyTargetGroup potencyTargetGroup,
//    NCLimsContext ctx)
//    {
//        // Don't redo this unless forced.
//        if (samplePanel.Sample.PotencyTargetType == PotencyTargetType.HistoricalAverage && ForceReAnalyze is false)
//            return;

//        ClearPotencySampleResults(samplePanel);
//        ClearAllAnalyteResults(samplePanel);
//        ClearAllTargetValues(samplePanel);

//        var analyteResultsOfSameKindSamples = await FetchAnalyteAnalysisResults(
//            samplePanelIdsOfSameKind,
//            analyteIds,
//            potencyTargetGroup.PotencyRule,
//            ctx);

//        foreach (var analyteResult in analyteResultsOfSameKindSamples)
//        {
//            var sampleAnalyteAggregateResult =
//                samplePanel.SampleAnalyteAggregateResults.Single(spa => spa.AnalyteId == analyteResult.AnalyteId);

//            var measuredResult = sampleAnalyteAggregateResult.ReportingResult;

//            var avg = analyteResult.AnalysisResults.Select(ar => ar.Value).Average();

//            if (samplePanelIdsOfSameKind.Count >= 20)
//            {
//                var stdDev = analyteResult.AnalysisResults.Select(ar => ar.Value).StdDev().Value;
//                var potencyTargetLow = (float)Math.Round((float)(avg - 2 * stdDev), 2);
//                var potencyTargetHigh = (float)Math.Round((float)(avg + 2 * stdDev), 2);

//                sampleAnalyteAggregateResult.PotencyTargetLow = potencyTargetLow;
//                sampleAnalyteAggregateResult.PotencyTargetHigh = potencyTargetHigh;
//                sampleAnalyteAggregateResult.PotencyTargetDifference = Math.Round(stdDev, 2);

//                if (measuredResult is null)
//                    sampleAnalyteAggregateResult.PotencyOffTarget = false;
//                else
//                    sampleAnalyteAggregateResult.PotencyOffTarget = 
//                        measuredResult >= potencyTargetLow && measuredResult <= potencyTargetHigh;
//            }
            
//            else
//            {
//                var target = avg;
//                sampleAnalyteAggregateResult.PotencyTargetLow = (float)Math.Round((float)(target), 2);
//                sampleAnalyteAggregateResult.PotencyTargetHigh = (float)Math.Round((float)(target), 2);

//                if (measuredResult is null) continue;   
//                if (potencyTargetGroup.PotencyRule == PotencyRuleEnum.PlantRule)
//                {
//                    ApplyPlantRule(sampleAnalyteAggregateResult, measuredResult.Value, target);
//                }
//                else
//                {
//                    ApplyNonPlantRule(sampleAnalyteAggregateResult, measuredResult.Value, target);
//                }
//            }
//        }
//        samplePanel.Sample.PotencyTargetType = PotencyTargetType.HistoricalAverage;
//        samplePanel.Sample.PotencyTargetUnit = potencyTargetGroup.UnitsOfMeasure;
//    }


//    private async Task ApplyManifestAverageMethod(
//        SamplePanel samplePanel, 
//        List<int> analyteIds, 
//        List<int> samplePanelIdsOfSameKind, 
//        PotencyTargetGroup potencyTargetGroup,
//        NCLimsContext ctx,
//        bool backFill)
//    {
//        // Don't redo this unless forced.
//        if (samplePanel.Sample.PotencyTargetType == PotencyTargetType.ManifestAverage && ForceReAnalyze is false)
//            return;

//        ClearPotencySampleResults(samplePanel);
//        ClearAllAnalyteResults(samplePanel);
//        ClearAllTargetValues(samplePanel);

//        var sampleAnalyteAggregateResults = sampleAnalyteAggregateResultsByAnalyteIds(samplePanel, analyteIds);
//        var hasTargetSampleAnalysisResults = HasAnalysisResults(sampleAnalyteAggregateResults.First());

//        if (!hasTargetSampleAnalysisResults) return;
        
//        var analyteAnalysisResults =
//            await FetchAnalyteAnalysisResults(samplePanelIdsOfSameKind, analyteIds, potencyTargetGroup.PotencyRule, ctx);

//        var hasManifestSamplesAnalysisResults = !analyteAnalysisResults.First().AnalysisResults.Any(ar => ar is null);
//        if (!hasManifestSamplesAnalysisResults) return;

//        foreach (var analyteAnalysisResult in analyteAnalysisResults)
//        {
//            var sampleAnalyteAggregateResult =
//                samplePanel.SampleAnalyteAggregateResults.Single(spa => spa.AnalyteId == analyteAnalysisResult.AnalyteId);

//            var averageResultForSampleUnderTest = sampleAnalyteAggregateResult.ReportingResult;

//            analyteAnalysisResult.AnalysisResults.Add(averageResultForSampleUnderTest);
//            var target = analyteAnalysisResult.AnalysisResults.Average();
//            ClearPotencyAnalyteResults(sampleAnalyteAggregateResult);
//            sampleAnalyteAggregateResult.PotencyTargetLow = (float)Math.Round(target.Value, 2);
//            sampleAnalyteAggregateResult.PotencyTargetHigh = sampleAnalyteAggregateResult.PotencyTargetLow;
//            var measuredResult = sampleAnalyteAggregateResult.ReportingResult;

//            if (potencyTargetGroup.PotencyRule == PotencyRuleEnum.PlantRule)
//            {
//                ApplyPlantRule(sampleAnalyteAggregateResult, measuredResult.Value, target.Value);
//            }
//            else
//            {
//                ApplyNonPlantRule(sampleAnalyteAggregateResult, measuredResult.Value, target.Value);
//            }
//        }

//        samplePanel.Sample.PotencyTargetUnit = samplePanel.Sample.ItemCategory.PotencyTargetGroup.UnitsOfMeasure;
//        samplePanel.Sample.PotencyTargetType = PotencyTargetType.ManifestAverage;
//        if (backFill)
//            await BackfillSameKindSamplesInManifest(samplePanelIdsOfSameKind, analyteIds);
//    }

//    private async Task ApplyManifestPairMethod(
//      SamplePanel samplePanel,
//      List<int> analyteIds,
//      List<int> samplePanelIdsOfSameKind,
//      PotencyTargetGroup potencyTargetGroup,
//      NCLimsContext ctx, 
//      bool backFill)
//    {
//        // Don't redo this unless forced.
//        if (samplePanel.Sample.PotencyTargetType == PotencyTargetType.ManifestPair && ForceReAnalyze is false)
//            return;

//        ClearPotencySampleResults(samplePanel);
//        ClearAllAnalyteResults(samplePanel);
//        ClearAllTargetValues(samplePanel);

//        var sampleAnalyteAggregateResults = sampleAnalyteAggregateResultsByAnalyteIds(samplePanel, analyteIds);
//        var hasTargetSampleAnalysisResults = HasAnalysisResults(sampleAnalyteAggregateResults.First());

//        if (!hasTargetSampleAnalysisResults) return;

//        var othersamplePanelAnalyteAnalysisResults =
//            await FetchAnalyteAnalysisResults(samplePanelIdsOfSameKind, analyteIds, potencyTargetGroup.PotencyRule, ctx);

//        // There should be results from one other samplepanel.
//        if (othersamplePanelAnalyteAnalysisResults.First().AnalysisResults.Count != 1)
//            throw new InvalidOperationException("Should be analyte results for only one sample panel.");

//        var otherSampleAnalyteResults = othersamplePanelAnalyteAnalysisResults
//            .Select(ar => new { AnalyteId = ar.AnalyteId, AnalysisResult = ar.AnalysisResults.First() })
//            .ToList();

//        // No measurement data from the other samplepanel yet.
//        if (otherSampleAnalyteResults.First() is null)
//            return;

//        samplePanel.Sample.PotencyTargetUnit = samplePanel.Sample.ItemCategory.PotencyTargetGroup.UnitsOfMeasure;

//        foreach (var testSampleAnalyteAnalyteAggregateResult in samplePanel.SampleAnalyteAggregateResults)
//        {
//            var otherSampleAnalyteResult = otherSampleAnalyteResults
//                .SingleOrDefault(sar => sar.AnalyteId == testSampleAnalyteAnalyteAggregateResult.AnalyteId);
//            if (otherSampleAnalyteResult is null) continue;

//            var otherSampleAnalyteResultValue = otherSampleAnalyteResult.AnalysisResult;

//            var testSampleAnalyteResultValue = testSampleAnalyteAnalyteAggregateResult.ReportingResult;

//            var potencyTargetUnit = samplePanel.Sample.ItemCategory.PotencyTargetGroup.UnitsOfMeasure;

//            var target = otherSampleAnalyteResultValue.Value;
//            var difference = Math.Round(Math.Abs(target - testSampleAnalyteResultValue.Value), 2);
//            var potencyTargetLow = (float)Math.Round(target, 2);
//            var potencyTargetHigh = (float)Math.Round(target, 2);
//            var offTarget = difference > 3.5;

//            testSampleAnalyteAnalyteAggregateResult.PotencyTargetHigh = potencyTargetHigh;
//            testSampleAnalyteAnalyteAggregateResult.PotencyTargetLow = potencyTargetLow;
//            testSampleAnalyteAnalyteAggregateResult.PotencyTargetDifference = difference;
//            testSampleAnalyteAnalyteAggregateResult.PotencyOffTarget = offTarget;
//        }
//        samplePanel.Sample.PotencyTargetType = PotencyTargetType.ManifestPair;
//        if (backFill)
//            await BackfillSameKindSamplesInManifest(samplePanelIdsOfSameKind, analyteIds);
//    }

//    private async Task BackfillSameKindSamplesInManifest(
//        List<int> sameKindSamplePanelIds,
//        List<int> analyteIds)
//    {
//        foreach (var sameKindSamplePanelId in sameKindSamplePanelIds)
//        {
//            using (var ctx = _ctxFactory.Create)
//            {
//                var sameKindSampleId = await ctx.SamplePanels
//                    .Where(sp => sp.Id == sameKindSamplePanelId)
//                    .Select(sp => sp.SampleId)
//                    .SingleAsync();
//                var sampleGraph = new SampleGraph(null);
//                await sampleGraph.GetSample(sameKindSampleId, ctx, null);
//                var potPanel = sampleGraph.Sample.SamplePanels
//                    .Single(sp => sp.Panel.PanelType == Panel.PanelTypes.Cannabinoid);
//                await UpdatePotencyTarget(potPanel, ctx, false);
//            }
//        }
//    }

//    private void ApplyPotencyUserTargetRule(SampleAnalyteAggregateResult sampleAnalyteAggregateResult, PotencyTargetGroup potencyTargetGroup)
//    {
//        var target = sampleAnalyteAggregateResult.PotencyTargetHigh.Value;

//        var measuredValue = sampleAnalyteAggregateResult.ReportingResult;
        
//        sampleAnalyteAggregateResult.PotencyTargetHigh = (float)Math.Round(target, 2);
//        sampleAnalyteAggregateResult.PotencyTargetLow = (float)Math.Round(target, 2);

//        if (potencyTargetGroup.PotencyRule is PotencyRuleEnum.PlantRule)
//            ApplyPlantRule(sampleAnalyteAggregateResult, measuredValue.Value, target);
//        else if (potencyTargetGroup.PotencyRule is PotencyRuleEnum.NonPlantRule)
//            ApplyNonPlantRule(sampleAnalyteAggregateResult, measuredValue.Value, target);
//    }


//    private void ApplyPotencyUserTargetRangeRule(SampleAnalyteAggregateResult sampleAnalyteAggregateResult, PotencyTargetGroup potencyTargetGroup)
//    {
//        sampleAnalyteAggregateResult.PotencyOffTarget = false;
//        var measuredValue = sampleAnalyteAggregateResult.ReportingResult;

//        sampleAnalyteAggregateResult.PotencyOffTarget = (measuredValue < sampleAnalyteAggregateResult.PotencyTargetLow
//                                               || measuredValue > sampleAnalyteAggregateResult.PotencyTargetHigh);
//        sampleAnalyteAggregateResult.PotencyTargetDifference = GetDifference(measuredValue, sampleAnalyteAggregateResult.PotencyTargetHigh);
//    }


//    private static void ApplyPlantRule(SampleAnalyteAggregateResult sampleAnalyteAggregateResult, double result, double target)
//    {
//        var difference = GetDifference(result, target);
//        if (difference is null) return;

//        sampleAnalyteAggregateResult.PotencyTargetDifference = Math.Round(difference.Value, 2);

//        if (target >= 20 && difference > 4)
//            sampleAnalyteAggregateResult.PotencyOffTarget = true;
//        else if (target < 20 && difference > 3.5)
//            sampleAnalyteAggregateResult.PotencyOffTarget = true;
//        else
//            sampleAnalyteAggregateResult.PotencyOffTarget = false;
//    }

//    private static void ApplyNonPlantRule(SampleAnalyteAggregateResult sampleAnalyteAggregateResult, double result, double target)
//    {
//        var difference = GetDifference(result, target);
//        if (difference is null) return;

//        sampleAnalyteAggregateResult.PotencyTargetDifference = Math.Round(difference.Value, 2);
//        sampleAnalyteAggregateResult.PotencyOffTarget = difference > 10;
//    }


//    private static double? GetDifference(double? measuredValue, double? target)
//    {
//        if (measuredValue is null) return null;
//        if (target is null) return null;
//        return Math.Abs(measuredValue.Value - target.Value);
//    }

//    private bool HasPotencyUserTarget(SampleAnalyteAggregateResult sampleAnalyteAggregateResult)
//    {
//        return sampleAnalyteAggregateResult.PotencyTargetHigh is not null
//               && sampleAnalyteAggregateResult.PotencyTargetLow is not null
//               && sampleAnalyteAggregateResult.PotencyTargetLow == sampleAnalyteAggregateResult.PotencyTargetHigh;
//    }

//    private bool HasPotencyUserTargetRange(SampleAnalyteAggregateResult sampleAnalyteAggregateResult)
//    {
//        return sampleAnalyteAggregateResult.PotencyTargetHigh is not null
//               && sampleAnalyteAggregateResult.PotencyTargetLow is not null
//               && sampleAnalyteAggregateResult.PotencyTargetLow != sampleAnalyteAggregateResult.PotencyTargetHigh;
//    }

//    private bool HasAnalysisResults(SampleAnalyteAggregateResult sampleAnalyteAggregateResult)
//    {
//        return sampleAnalyteAggregateResult.AverageResult is not null;
//    }

//    private async Task<bool> AllOtherSamplePanelsHaveResults(List<int> samplePanelIds, NCLimsContext ctx)
//    {
//        var anySamplePanelsWithNoResults = await ctx.SampleAnalyteAggregateResults
//            .Where(spa => samplePanelIds.Contains(spa.SamplePanelId))
//            .AnyAsync(spa => spa.AverageResult == null);
//        return !anySamplePanelsWithNoResults;
//    }

//    private async Task<List<int>> FetchAnalyteIds(List<string> analyteCasList, NCLimsContext ctx)
//    {
//        var ret = await ctx.Analytes.AsNoTracking()
//            .Where(a => analyteCasList.Contains(a.Cas))
//            .Select(a => a.Id)
//            .ToListAsync();
//        return ret;
//    }

//    private async Task<List<int>> FindManifestSamplePanelIdsOfSameKind(SamplePanel samplePanel, NCLimsContext ctx)
//    {
//        var targetSample = samplePanel.Sample;
//        var ret = await ctx.SamplePanels
//            .Where(sp => 
//                sp.Sample.ManifestId == targetSample.ManifestId
//                && sp.Sample.ItemBrand == targetSample.ItemBrand
//                && sp.Sample.ItemCategory.PotencyTargetGroup.TargetGroup == targetSample.ItemCategory.PotencyTargetGroup.TargetGroup
//                && sp.Panel.PanelType == Panel.PanelTypes.Cannabinoid
//                )
//            .Select(s => s.Id)
//            .ToListAsync();

//       ret = ret.Where(spId => spId != samplePanel.Id).ToList();

//        return ret;
//    }

//    private async Task<List<int>> FindHistoricalSamplePanelIdsOfSameKindWithResults(SamplePanel samplePanel, NCLimsContext ctx)
//    {
//        var targetSample = samplePanel.Sample;
//        var last548days = targetSample.Manifest.ReceivedOn.AddDays(-HistoricalDays); 
//        var samplePanelIds = await ctx.SamplePanels
//            .Where(sp =>
//                sp.Sample.Manifest.ClientStateLicense.ClientId == targetSample.Manifest.ClientStateLicense.ClientId
//                && sp.Sample.ItemCategory.PotencyTargetGroup.TargetGroup == targetSample.ItemCategory.PotencyTargetGroup.TargetGroup
//                && sp.Sample.ItemBrand == targetSample.ItemBrand
//                && sp.Panel.PanelType == Panel.PanelTypes.Cannabinoid
//                && sp.SampleAnalyteAggregateResults.First().AverageResult != null
//                && sp.Sample.Manifest.ReceivedOn >= last548days
//                && sp.Sample.Manifest.ReceivedOn <= targetSample.Manifest.ReceivedOn
//            )
//            .Select(s => s.Id)
//            .ToListAsync();

//        // Remove our target samplepanel from the list.
//        samplePanelIds = samplePanelIds.Where(spid => spid != samplePanel.Id).ToList();
//        return samplePanelIds;
//    }

//    private async Task<List<AnalyteAnalysisResults>> FetchAnalyteAnalysisResults(List<int> samplePanelIds, List<int> analyteIds, PotencyRuleEnum potencyRule, NCLimsContext ctx)
//    {
//        var averageTargetByAnalyte = await ctx.SampleAnalyteAggregateResults
//            .Where(spa => 
//                samplePanelIds.Contains(spa.SamplePanelId)
//                && analyteIds.Contains(spa.AnalyteId))
//            .GroupBy(s => s.AnalyteId)
//            .Select(g => new AnalyteAnalysisResults
//            {
//                AnalyteId = g.Key,
//                AnalysisResults = potencyRule == PotencyRuleEnum.NonPlantRule
//                    ? g.Select(s => s.AverageResult).ToList()
//                    : g.Select(s => s.AverageResult / s.PercentScaling).ToList()
//            })
//            .ToListAsync();
//        return averageTargetByAnalyte;
//    }

//    private void FillUOMIfNull(NCLimsContext ctx, SamplePanel samplePanel)
//    {
//        samplePanel.Sample.PotencyTargetUnit ??= samplePanel.Sample.ItemCategory.PotencyTargetGroup.UnitsOfMeasure;
//    }

//    private void ClearPotencySampleResults(SamplePanel samplePanel)
//    {
//        samplePanel.Sample.PotencyTargetType = null;
//        samplePanel.Sample.PotencyTargetUnit = null;
//    }

//    private void ClearPotencyAnalyteResults(SampleAnalyteAggregateResult sampleAnalyteAggregateResult)
//    {
//        sampleAnalyteAggregateResult.PotencyOffTarget = null;
//        sampleAnalyteAggregateResult.PotencyTargetDifference = null;
//    }

//      private void ClearTargetValues(SampleAnalyteAggregateResult sampleAnalyteAggregateResult)
//    {
//        sampleAnalyteAggregateResult.PotencyTargetHigh = null;
//        sampleAnalyteAggregateResult.PotencyTargetLow = null;
//    }

//    private void ClearAllAnalyteResults(SamplePanel samplePanel)
//    {
//        foreach (var sampleAnalyteAggregateResult in samplePanel.SampleAnalyteAggregateResults)
//        {
//            ClearPotencyAnalyteResults(sampleAnalyteAggregateResult);
//        }
//    }

//    private void ClearAllTargetValues(SamplePanel samplePanel)
//    {
//        foreach (var sampleAnalyteAggregateResult in samplePanel.SampleAnalyteAggregateResults)
//        {
//            ClearTargetValues(sampleAnalyteAggregateResult);
//        }
//    }


//    private List<SampleAnalyteAggregateResult> sampleAnalyteAggregateResultsByAnalyteIds(SamplePanel samplePanel, List<int> analyteIds)
//    {
//        var ret = samplePanel.SampleAnalyteAggregateResults
//            .Where(spa => analyteIds.Contains(spa.AnalyteId))
//            .ToList();
//        return ret;
//    }
//}

//public class AnalyteAnalysisResults
//{
//    public int AnalyteId { get; set; }
//    public List<double?> AnalysisResults { get; set; }
//}