using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Business.Lims6000.Analysis;

public interface INBAnalysisService
{
    Task Analyze(int anBatchSampleId, DateTime effectiveDate, bool harvestAliquotInfo = false);
    Task HarvestLegacyAliquotInfo(AnalyticalBatchPrepSample anPrepSample, NCLimsContext ctx);
}

public class NBAnalysisService(
    INCLimsContextFactory ctxFactory,
    ISodokuService sodokuService,
    IManifestSampleAnalysisMethod manifestSampleAnalysisMethod,
    IAggregateRollupMethod aggregateRollupMethod,
    IAnalyticalBatchUtilities analyticalBatchUtilities,
    IPassFailCompleteService passFailService,
    IMoistureContentService moistureContentService,
    IQCValidationService qcValidationService
//    IPotencyTargetAnalysisService potencyTargetAnalysisService
    ) : INBAnalysisService
{
    public int LabId { get; set; }
    public int StateId { get; set; }

    public async Task Analyze(int anBatchSampleId, DateTime effectiveDate, bool harvestAliquotInfo = false)
    {
        await using var ctx = ctxFactory.Create;

        var analyticalBatchSample = await ctx.AnalyticalBatchSamples
            .Include(abs => abs.AnalyticalBatch)
            .ThenInclude(ab => ab.AnalyticalBatchSop.InstrumentType)
            .Include(ab => ab.SampleAnalyteResults)
            .ThenInclude(sar => sar.AnalyticalBatchSopAnalyte.Analyte)
            .Include(ab => ab.SampleAnalyteResults)
            .ThenInclude(sar => sar.AnalyticalBatchSopAnalyte)
            .ThenInclude(saraop => saraop.ComputedAnalyteConstituents)
            .Include(ab => ab.SampleAnalyteResults)
            .ThenInclude(sar => sar.AnalyticalBatchSopAnalyte)
            .Include(ab => ab.SampleAnalyteResults)
            .ThenInclude(sar => sar.SampleAnalyteReportableResult)
            .Where(abcs => abcs.Id == anBatchSampleId)
            .SingleOrDefaultAsync();

        if (analyticalBatchSample is null)
            throw new InvalidOperationException($"Cannot find sample with AnalyticalSampleId of {anBatchSampleId}");

        var labInfo = await ctx.AnalyticalBatchSamples
            .Where(abcs => abcs.Id == anBatchSampleId)
            .Select(abcs => new { abcs.AnalyticalBatch.LabId, abcs.AnalyticalBatch.Lab.StateId })
            .SingleAsync();

        LabId = labInfo.LabId;
        StateId = labInfo.StateId;

        ClearAllCalculatedResults(analyticalBatchSample);
        DetectorOutOfRangeCheck(analyticalBatchSample);
        CollectComputedAnalyteMeasuredResults(analyticalBatchSample);
        await SetInstrumentLoqs(analyticalBatchSample, ctx);
        LoQCheck(analyticalBatchSample);
        await ScaleToConcentration(analyticalBatchSample, ctx, harvestAliquotInfo);

        if (analyticalBatchSample is AnalyticalBatchControlSample or AnalyticalBatchPrepSample
            {
                PrepBatchSample: PrepBatchControlSample
            })
            await qcValidationService.Validate(analyticalBatchSample);

        await ctx.SaveChangesAsync();

        await RollupReportableResults(analyticalBatchSample, DateTime.Now, ctx);

        await ctx.SaveChangesAsync();
    }

    private async Task ScaleToConcentration(AnalyticalBatchSample analyticalBatchSample, NCLimsContext ctx, bool harvestLegacyAliquotInfo = false)
    {
        var analysisMethod =
            manifestSampleAnalysisMethod.Create(analyticalBatchSample.NavToAnalyticalBatchSop.AnalysisMethodType);

        if (analyticalBatchSample is AnalyticalBatchControlSample anBatchControlSample)
            return;
        
        if (analyticalBatchSample is AnalyticalBatchPrepDupControlSample anBatchPrepDupControlSample)
        {
            var prepBatchSample =
                await FetchPrepBatchSample(anBatchPrepDupControlSample.PrepBatchSampleId, ctx);
            var prepBatchDupControlSample = prepBatchSample as PrepBatchDupControlSample;
            var prepBatchDupPartnerSample = 
                await FetchPrepBatchSample(prepBatchDupControlSample.PartnerSampleId, ctx);
            if (prepBatchDupPartnerSample is PrepBatchManifestSample prepBatchManifestSample)
            {
                if (harvestLegacyAliquotInfo) await HarvestLegacyAliquotInfo(anBatchPrepDupControlSample, ctx);
                analysisMethod.ManifestSampleScaleToConcentration(anBatchPrepDupControlSample, prepBatchManifestSample);
            }
            else
            {
                // This is a dupe of a prep control sample. Not yet implemented. 
                throw new NotImplementedException();
            }
        }
        else if (analyticalBatchSample is AnalyticalBatchPrepControlSample anBatchPrepControlSample)
        {
            var controlSpecDto = await qcValidationService.GetControlDto(analyticalBatchSample, ctx);
            var prepBatchSample =
                await FetchPrepBatchSample(anBatchPrepControlSample.PrepBatchSampleId, ctx);
            if (harvestLegacyAliquotInfo) await HarvestLegacyAliquotInfo(anBatchPrepControlSample, ctx);
            analysisMethod.PrepControlSampleScaleToConcentration1(anBatchPrepControlSample, prepBatchSample, controlSpecDto);

        }
        else if (analyticalBatchSample is AnalyticalBatchPrepManifestSample analyticalBatchPrepManifestSample)
        {
            var prepBatchSample =
                await FetchPrepBatchSample(analyticalBatchPrepManifestSample.PrepBatchSampleId, ctx);
            if (harvestLegacyAliquotInfo) await HarvestLegacyAliquotInfo(analyticalBatchPrepManifestSample, ctx);
            var prepBatchManifestSample =
                prepBatchSample as PrepBatchManifestSample ?? throw new InvalidOperationException("This should be a PrepBatchManifestSample.");
            analysisMethod.ManifestSampleScaleToConcentration(analyticalBatchPrepManifestSample, prepBatchManifestSample);
        }
    }

    public async Task HarvestLegacyAliquotInfo(AnalyticalBatchPrepSample anPrepSample, NCLimsContext ctx)
    {
        var instrumentSample = await ctx.InstrumentSamples.AsNoTracking()
            .SingleOrDefaultAsync(ins => ins.AnalyticalBatchSampleId == anPrepSample.Id)!;

        if (instrumentSample is not null)
        {
            anPrepSample.PrepBatchSample.SampleWeightG = instrumentSample.SampleWeightG;
            anPrepSample.PrepBatchSample.ExtractionVolumeMl = instrumentSample.VolumeL;
            anPrepSample.PrepBatchSample.Dilution = instrumentSample.Dilution;
        }
    }

    private async Task<PrepBatchSample> FetchPrepBatchSample(int prepBatchSampleId, NCLimsContext ctx)
    {
        var prepBatchSample = await ctx.PrepBatchSamples
            .Where(s => s.Id == prepBatchSampleId)
            .SingleAsync();
        return prepBatchSample;
    }

    private void LoQCheck(AnalyticalBatchSample analyticalBatchSample)
    {
        var nonComputedSampleAnalyteResults = analyticalBatchSample.NonComputedSampleAnalyteResults;
        var sop = analyticalBatchSample.NavToAnalyticalBatchSop;
        foreach (var nsar in nonComputedSampleAnalyteResults)
        {
            if (nsar.MeasuredResult is null) continue;
            if (nsar.InstrumentLLoq is not null && nsar.BelowLLoq is null)
                nsar.BelowLLoq =
                    analyticalBatchUtilities.Compare(nsar.MeasuredResult, sop.LLoqComparisonType, nsar.InstrumentLLoq);

            if (nsar.InstrumentULoq is not null && nsar.AboveULoq is null)
                nsar.AboveULoq =
                    analyticalBatchUtilities.Compare(nsar.MeasuredResult, sop.ULoqComparisonType, nsar.InstrumentULoq);
        }

        var computedSampleAnalyteResults = analyticalBatchSample.ComputedSampleAnalyteResults.ToList();

        // Computed analytes do not have LOQs of their own.  They are the sum of other constituent measured analytes.  
        // If any of the constituents are above InstrumentULOQ, then set the computed analyte's InstrumentULOQ to the sum of 
        // the offending constituent Instrument ULOQs.
        foreach (var csar in computedSampleAnalyteResults)
        {
            var constituentInfo = csar.ConstituentSampleAnalyteResults;
            var aboveUloqConstituents = constituentInfo
                .Where(ci => ci.sampleAnalyteResult.AboveULoq ?? false)
                .ToList();

            if (aboveUloqConstituents.Any())
            {
                csar.InstrumentULoq = aboveUloqConstituents
                    .Sum(ci => ci.sampleAnalyteResult.InstrumentULoq * ci.constituentInfo.Weight);
                csar.AboveULoq = true;
                csar.BelowLLoq = false;
            }
        }
    }

    private void ClearAllCalculatedResults(AnalyticalBatchSample analyticalBatchSample)
    {
        var analysisMethod =
            manifestSampleAnalysisMethod.Create(analyticalBatchSample.NavToAnalyticalBatchSop.AnalysisMethodType);
        var sampleAnalyteResults = analyticalBatchSample.SampleAnalyteResults.ToList();
        analysisMethod.ClearAllButMeasuredResults(analyticalBatchSample);
    }

    private void DetectorOutOfRangeCheck(AnalyticalBatchSample analyticalBatchSample)
    {
        var peakAreaSaturationThreshold = analyticalBatchSample.AnalyticalBatch.AnalyticalBatchSop.InstrumentType
            .PeakAreaSaturationThreshold;

        if (peakAreaSaturationThreshold is null) return;

        var sampleAnalyteResults = analyticalBatchSample.SampleAnalyteResults.ToList();
        // This condition can happen on GCMS, where a saturated detector can show a zero detected value, but a big peak area.
        foreach (var sar in sampleAnalyteResults)
        {
            if (sar.MeasuredResult == 0D && sar.PeakArea > peakAreaSaturationThreshold)
                sar.AboveULoq = true;
        }
    }

    #region Obsolete but keep this for a while

    //private async Task AnalyzeAnalyticalBatchControlSample(
    //    DateTime effectiveDate,
    //    AnalyticalBatchControlSample anControlSample,
    //    NCLimsContext ctx,
    //    bool harvestAliquotInfo)
    //{
    //    // These will marry the rest of the sample info in the context.  Don't delete.
    //    // ReSharper disable once EntityFramework.NPlusOne.IncompleteDataQuery (we already have the sampleanalyteresults in our context.
    //    var analyticalBatchControlSample = await ctx.AnalyticalBatchControlSamples
    //        .Include(abcs => abcs.AnalyticalBatchSopControlSample.ControlSampleSpecification)
    //        .Where(abcs => abcs.Id == anControlSample.Id)
    //        .SingleOrDefaultAsync();

    //    var sampleAnalyteResults = analyticalBatchControlSample.SampleAnalyteResults;

    //    if (!sampleAnalyteResults.Any())
    //        throw new InvalidOperationException(
    //            $"No SampleAnalyteResults for Analytical Batch Sample Id: {anControlSample.Id}");
    //  }

    //private async Task AnalyzeAnalyticalBatchPrepSample(DateTime effectiveDate,
    //    AnalyticalBatchPrepSample anPrepSample, NCLimsContext ctx, bool harvestAliquotInfo = false)
    //{
    //    // These will marry the rest of the sample info in the context.  Don't delete.
    //    var moreIncludes = await ctx.AnalyticalBatchPrepSamples
    //        .Include(s => s.PrepBatchSample)
    //        .Include(ab => ab.SampleAnalyteResults)
    //        .ThenInclude(sar => sar.SampleAnalyteReportableResult)
    //        .ThenInclude(sagr => sagr.SamplePanel.Sample.ItemCategory.ItemType)
    //        .Where(abcs => abcs.Id == anPrepSample.Id)
    //        .SingleOrDefaultAsync();

    //    if (harvestAliquotInfo)
    //    {
    //        var instrumentSample = await ctx.InstrumentSamples
    //            .SingleOrDefaultAsync(ins => ins.AnalyticalBatchSampleId == anPrepSample.Id)!;

    //        if (instrumentSample is not null)
    //        {
    //            anPrepSample.PrepBatchSample.SampleWeightG = instrumentSample.SampleWeightG;
    //            anPrepSample.PrepBatchSample.ExtractionVolumeMl = instrumentSample.VolumeL;
    //            anPrepSample.PrepBatchSample.Dilution = instrumentSample.Dilution;
    //        }
    //    }

    //    if (anPrepSample is AnalyticalBatchPrepManifestSample anPrepManSample)
    //    {
    //        var prepBatchSample = anPrepSample.PrepBatchSample;

    //        if (prepBatchSample is PrepBatchManifestSample pbManSample)
    //        {
    //            await AnalyzeAnBatchPrepManifestSample(anPrepManSample, effectiveDate, ctx);
    //            await AnalyzeDuplicate(anPrepSample, ctx);
    //        }
    //    }
    //    else if (anPrepSample is AnalyticalBatchPrepControlSample anPrepControlSample)
    //    {
    //        await AnalyzeAnalyticalBatchPrepControlSample(anPrepControlSample, effectiveDate, ctx);
    //    }
    //}

    //private async Task AnalyzeAnalyticalBatchPrepControlSample(AnalyticalBatchPrepControlSample anPrepControlSample,
    //    DateTime effectiveDate, NCLimsContext ctx)
    //{
    //    // These will marry the rest of the sample info in the context.  Don't delete.
    //    var moreIncludes = await ctx.AnalyticalBatchPrepControlSamples
    //        .Include(s => s.PrepBatchSample)
    //        .Include(ab => ab.SampleAnalyteResults)
    //        .Where(abcs => abcs.Id == anPrepControlSample.Id)
    //        .SingleOrDefaultAsync();

    //    var sampleAnalyteResults = anPrepControlSample.SampleAnalyteResults;

    //    if (!sampleAnalyteResults.Any())
    //        throw new InvalidOperationException(
    //            $"No SampleAnalyteResults for Analytical Batch Sample Id: {anPrepControlSample.Id}");

    //    // AnalyticalPrepBatchControlSamples are not traceable to any Manifest Sample.  But we need Manifest Sample Information to get LOQs.
    //    // So we use the first manifest sample we find in one of the prep batches that go with this analytical batch.
    //    var representativePrepBatchManifestSample = await ctx.PrepBatchManifestSamples
    //        .Where(s => s.PrepBatch.AnalyticalBatch.Id == anPrepControlSample.AnalyticalBatchId)
    //        .Include(s => s.AssayRequest.SamplePanel.Sample.ItemCategory.ItemType)
    //        .FirstOrDefaultAsync();

    //    var controlSpecification = await ctx.PrepBatchControlSamples
    //        .Include(pbcs => pbcs.PrepBatchSopControlSample)
    //        .Where(pbcs => pbcs.Id == anPrepControlSample.PrepBatchSampleId)
    //        .Select(pbcs => pbcs.PrepBatchSopControlSample.ControlSampleSpecification)
    //        .SingleOrDefaultAsync();

    //    var sop = anPrepControlSample.AnalyticalBatch.AnalyticalBatchSop;
    //    var analysisMethod = manifestSampleAnalysisMethod.Create(sop.AnalysisMethodType);
    //    analysisMethod.AnalyzeControlSampleConcentrations(anPrepControlSample, controlSpecification);
    //}


    //private async Task AnalyzeDuplicate(AnalyticalBatchPrepSample anPrepSample,  NCLimsContext ctx)
    //{
    //    // The goal is to calculate the RPD for a duplicate. 
    //    // At the moment the only duplicate we know how to process are duplicates of actual manifest samples.
    //    if (anPrepSample is AnalyticalBatchPrepDupControlSample anDupControlSample)
    //    {
    //        // If there is are no Concentration results in this sample, then bail out.
    //        if (anPrepSample.SampleAnalyteResults.All(sar => sar.Concentration is null))
    //            return;

    //        // See if the dupe partner of the prepBatchSample is a manifest sample.
    //        var dupPartnerPrepSample = await ctx.PrepBatchManifestSamples
    //            .Include(pbs => pbs.AnalyticalBatchPrepManifestSample)
    //            .ThenInclude(abs => abs.SampleAnalyteResults)
    //            .SingleOrDefaultAsync(s => s.Id == anDupControlSample.PrepBatchDupControlSample.PartnerSampleId)!;

    //        if (dupPartnerPrepSample is null) return;

    //        // So now we have the analyticalDupControlSample and the partner it is a duplicate of.
    //        // If there are no Concentration Results in this sample, then bail out.
    //        if (dupPartnerPrepSample.AnalyticalBatchPrepManifestSample.SampleAnalyteResults
    //            .All(sar => sar.Concentration is null))
    //            return;

    //        CalculateDuplicateRsd(anDupControlSample.SampleAnalyteResults, dupPartnerPrepSample.AnalyticalBatchPrepManifestSample.SampleAnalyteResults);
    //    }
    //    else // Else we might have the duplicate partner of a dup control sample.
    //    {
    //        // Get the Id of a possible prepBatchDupControl sample that has our prepBatchManifestSample as a partner.
    //        var prepBatchDupControlSampleId = await ctx.PrepBatchDupControlSamples
    //            .Where(pbs => pbs.PartnerSampleId == anPrepSample.PrepBatchSampleId)
    //            .Select(pbs => pbs.Id)
    //            .SingleOrDefaultAsync();

    //        if (prepBatchDupControlSampleId == default) return;   

    //        // Get the analyte results for the AnalyticalBatchPrepControlSample if it has results.
    //        var anBatchDupControlSample = await ctx.AnalyticalBatchPrepDupControlSamples
    //            .Include(s => s.SampleAnalyteResults)
    //            .Where(abs =>
    //                abs.PrepBatchSampleId == prepBatchDupControlSampleId
    //                && abs.SampleAnalyteResults.All(sar => sar.Concentration != null))
    //            .SingleOrDefaultAsync();

    //        if (anBatchDupControlSample is null) return;

    //        CalculateDuplicateRsd(anBatchDupControlSample.SampleAnalyteResults, anPrepSample.SampleAnalyteResults);
    //    }
    //}

    //private void CalculateDuplicateRsd(
    //    IEnumerable<AnalyticalBatchSampleAnalyteResult> duplicateResults,
    //    IEnumerable<AnalyticalBatchSampleAnalyteResult> duplicatePartnerResults)
    //{
    //    var resultPairs = (
    //        from dupe in duplicateResults
    //        join partner in duplicatePartnerResults
    //            on dupe.AnalyticalBatchSopAnalyteId equals partner.AnalyticalBatchSopAnalyteId
    //        where dupe.HasConcentration && partner.HasConcentration
    //        select new { dupe, partner }).ToList();

    //    foreach (var pair in resultPairs)
    //        pair.dupe.DuplicateRpd = MathExtensions.Rpd(pair.dupe.Concentration!.Value, pair.partner.Concentration!.Value);
    //}

    //public async Task AnalyzeAnBatchPrepManifestSample(AnalyticalBatchPrepManifestSample anSample, DateTime effectiveDate, NCLimsContext ctx)
    //{

    //    var prepBatchManifestSample = await ctx.PrepBatchManifestSamples
    //        .Include(pbs => pbs.AnalyticalBatchPrepManifestSample)
    //        .SingleAsync(pbs => pbs.Id == anSample.PrepBatchSampleId);


    //    var sampleAnalyteResults = anSample.SampleAnalyteResults;

    //    if (!sampleAnalyteResults.Any())
    //        throw new InvalidOperationException(
    //            $"No SampleAnalyteResults for Analytical Batch Sample Id: {anSample.Id}");

    //    ScaleToConcentration(sampleAnalyteResults);
    //    EvaluateResultLoqs(sampleAnalyteResults);
    //    await ctx.SaveChangesAsync();

    //    var pbSample = anSample.PrepBatchSample;

    //    await RollupReportableResults(anSample, effectiveDate, ctx);
    //    await ctx.SaveChangesAsync();
    //}

    //private void EvaluateResultLoqs(ICollection<AnalyticalBatchSampleAnalyteResult> sampleAnalyteResults)
    //{
    //    var sop = sampleAnalyteResults.First().NavToAnalyticalBatchSop;

    //    var x = sampleAnalyteResults.First().AnalyticalBatchSopAnalyte.Analyte.Name;

    //    foreach (var result in sampleAnalyteResults)
    //    {
    //        result.BelowLLoq =
    //            analyticalBatchUtilities.Compare(result.Concentration, sop.LLoqComparisonType, result.LLoq);

    //        result.AboveULoq =
    //            analyticalBatchUtilities.Compare(result.Concentration, sop.ULoqComparisonType, result.ULoq);
    //    }
    //}

    #endregion

    private async Task RollupReportableResults(AnalyticalBatchSample anSample, DateTime effectiveDate, NCLimsContext ctx)
    {
        if (anSample is not AnalyticalBatchPrepManifestSample anPrepManifestSample) return;

        // Married in Context.Keep this.
        var prepBatchManifestSample = await ctx.PrepBatchManifestSamples
            .Include(pbs => pbs.AssayRequest.SampleAssay.Assay)
            .Include(pbs => pbs.AssayRequest.SampleAssay.Sample.ItemCategory.ItemType)
            .Include(pbs => pbs.AssayRequest.SampleAssay.SampleAnalyteReportableResults)
            .ThenInclude(sagr => sagr.AnalyticalBatchSampleAnalyteResults)
            .Where(pbs => pbs.Id == anPrepManifestSample.PrepBatchSampleId)
            .SingleOrDefaultAsync();

        var analyteIds = anSample.SampleAnalyteResults
            .Select(sar => sar.AnalyticalBatchSopAnalyte.AnalyteId)
            .Distinct()
            .ToList();

        var limitsQuery = ctx.AnalyteLimits.AsNoTracking()
            .Where(l => l.StateId == StateId);

        var limits = await sodokuService.FetchDynamicRows(
            limitsQuery,
            anPrepManifestSample.PrepBatchSampleId,
            analyteIds,
            effectiveDate,
            ctx);

        var sampleAnalyteReportableResults = anSample.SampleAnalyteResults
            .Select(sar => sar.SampleAnalyteReportableResult)
            .ToList();

        if (!sampleAnalyteReportableResults.Any())
            return;   //TODO: Why would this be true?

        var prepBatchSampleIds = sampleAnalyteReportableResults
            .SelectMany(sagr => sagr.AnalyticalBatchSampleAnalyteResults)
            .Select(sar => sar.AnalyticalBatchSample)
            .OfType<AnalyticalBatchPrepSample>()
            .Select(abps => abps.PrepBatchSampleId)
            .ToList();

        // This marries in the context
        var prepBatchSamples = await ctx.PrepBatchSamples
            .Where(pbs => prepBatchSampleIds.Contains(pbs.Id))
            .ToListAsync();

        var sop = sampleAnalyteReportableResults.First().AnalyticalBatchSampleAnalyteResults.First().NavToAnalyticalBatchSop;

        var rollupMethod = aggregateRollupMethod.Create(sop.AggregateRollupMethodType);
        foreach (var result in sampleAnalyteReportableResults)
            result.SampleAssay = prepBatchManifestSample.NavToSampleAssay;

        rollupMethod.RollupAnalyteResultsToReportableResults(limits, sampleAnalyteReportableResults);
        passFailService.SetAggregatePassFail(sampleAnalyteReportableResults);
        passFailService.SamplePanelPassFailComplete(sampleAnalyteReportableResults);

        var sampleAssay = prepBatchManifestSample.NavToSampleAssay;
        //if (sampleAssay.Assay.Slug == "POT")
        //    await potencyTargetAnalysisService.UpdatePotencyTarget(samplePanel, ctx, true);


    }

    private void CollectComputedAnalyteMeasuredResults(AnalyticalBatchSample anBatchSample)
    {
        foreach (var csar in anBatchSample.ComputedSampleAnalyteResults)
        {
            var constituentInfos = csar.ConstituentSampleAnalyteResults;


            if (constituentInfos.Any(ci => ci.sampleAnalyteResult.MeasuredResult is null))
                continue;
            csar.MeasuredResult = constituentInfos
                .Sum(ci => ci.sampleAnalyteResult.MeasuredResult * ci.constituentInfo.Weight);
        }
    }

    private async Task SetInstrumentLoqs(AnalyticalBatchSample analyticalBatchSample, NCLimsContext ctx)
    {
        int? prepSampleId = default;

        // No Loqs for this guy.
        if (analyticalBatchSample is AnalyticalBatchControlSample)
            return;

        if (analyticalBatchSample is AnalyticalBatchPrepDupControlSample anBatchDupControlSample)
        {
            prepSampleId = await ctx.PrepBatchDupControlSamples
                .Where(pbs => pbs.Id == anBatchDupControlSample.PrepBatchSampleId)
                .Select(pbs => pbs.PartnerSampleId)
                .SingleAsync();
        }
           

        else if (analyticalBatchSample is AnalyticalBatchPrepManifestSample analyticalBatchPrepManifestSample)
            prepSampleId = analyticalBatchPrepManifestSample.PrepBatchSampleId;

        else
        {
            // Get a representative prepBatchSampleId that can get us some LOQs.
            prepSampleId = await ctx.AnalyticalBatchPrepManifestSamples
                .Where(absam => absam.AnalyticalBatchId == analyticalBatchSample.AnalyticalBatchId)
                .Select(absam => absam.PrepBatchSampleId)
                .FirstAsync();
        }

        var effectiveDate = await ctx.AssayRequests
            .Where(ar => ar.PrepBatch.AnalyticalBatchId == analyticalBatchSample.AnalyticalBatchId)
            .Select(ar => ar.SampleAssay.Sample.Manifest.ReceivedOn)
            .FirstAsync(); // Yes, First() is appropriate here.  We just want to get to the manifest.

        var nonComputedSampleAnalyteResults = analyticalBatchSample.NonComputedSampleAnalyteResults;

        var analyteIds = nonComputedSampleAnalyteResults
            .Select(sa => sa.AnalyticalBatchSopAnalyte.AnalyteId)
            .ToList();


        var loqsQuery = ctx.InstrumentTypeAnalyteLoqs.AsNoTracking()
            .Where(l => l.InstrumentType.LabId ==LabId);

        var loqs = await sodokuService.FetchDynamicRows(
            loqsQuery,
            prepSampleId.Value,
            analyteIds,
            effectiveDate,
            ctx);

        foreach (var sar in nonComputedSampleAnalyteResults)
        {
            var loq = loqs.FirstOrDefault(l => l.AnalyteId == sar.AnalyticalBatchSopAnalyte.AnalyteId);
            sar.InstrumentLLoq = loq?.InstrumentLLoq;
            sar.InstrumentULoq = loq?.InstrumentULoq;
        }

        var computedAnalytes = analyticalBatchSample.ComputedSampleAnalyteResults;

        foreach (var sar in computedAnalytes)
        {
            sar.InstrumentLLoq = null;
            sar.InstrumentULoq = null;
        }
    }

}