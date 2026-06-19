using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using EnumerableExtensions;
using Microsoft.EntityFrameworkCore;
using NCLims.Business.Lims6000.LabAssets;
using NCLims.Business.Lims6000.Parsers;
using NCLims.Data;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;
using Telerik.DataSource.Extensions;
using InstrumentFile = NCLims.Models.Lims6000.InstrumentFile;


namespace NCLims.Business.Lims6000;

public interface IAnalyticalBatchService
{
    Guid? TestTag { get; set; }
    Task<AnalyticalBatch> UpsertAnalyticalBatch(int? analyticalBatchSopId, int? analyticalBatchId, List<int> prepBatchIds);
    Task<(int PrepBatchCount, int AssayRequestCount, bool AnyRush)> UnbatchedPrepBatches(string sopGroup, int labId);
    Task<List<AnalyticalBatchDashboardVm>> FetchAnalyticalBatchDashboardVm(int? analyticalBatchSopId = null);

    Task<int> FindAnalyticalBatchForSample(
        ISampleSpecification sampleSpec,
        int instrumentTypeId,
        int labId, InstrumentFileRaw rawData,
        NCLimsContext ctx);

    Task<int> EffectiveAnalyticalBatchSopId(int prepBatchSopId, DateTime effectiveDate);
    Task<AnalyticalBatchSop> FetchAnalyticalBatchSopGraph(int? analyticalBatchSopId, NCLimsContext ctx);
    Task<AnalyticalBatch> FetchAnalyticalBatchGraph(int? analyticalBatchId, string analyticalBatchNr, NCLimsContext ctx);

    Task<InstrumentFile> MapRawInstrumentDataToStorageEntities(
        int analyticalBatchId,
        int analyticalBatchSampleId,
        Models.FileStorage fileStorage,
        InstrumentFileRaw rawResults,
        int userId,
        int labId,
        NCLimsContext ctx);

    Task MapRawResultsToAnBatchSampleResults(
        int analyticalBatchSampleId,
        IEnumerable<InstrumentSampleAnalyte> rawResults,
        NCLimsContext ctx);

    List<AnalyticalBatchSampleAnalyteResult> CreateResultBranch(InstrumentSample instrumentSample, int analyticalBatchSampleId, int analyticalBatchId, NCLimsContext ctx);

    int FindAnalyticalBatchSampleId(
        string rawSampleName,
        int analyticalBatchId,
        NCLimsContext ctx);
}

public class AnalyticalBatchService : BatchService, IAnalyticalBatchService
{
    private readonly IPrepBatchService _prepBatchService;
    private readonly INCLimsContextFactory _ctxFactory;
    private readonly IUserDetailService _userDetailService;
    private readonly ILabCounterService _labCounterService;
    private readonly ILabAssetsService _labAssetService;

    public AnalyticalBatchService(IPrepBatchService prepBatchService,
        INCLimsContextFactory ctxFactory,
        IUserDetailService userDetailService,
        ILabCounterService labCounterService,
        ILabAssetsService labAssetService) : base(labAssetService)
    {
        _prepBatchService = prepBatchService;
        _ctxFactory = ctxFactory;
        _userDetailService = userDetailService;
        _labCounterService = labCounterService;
        _labAssetService = labAssetService ?? throw new ArgumentNullException(nameof(labAssetService));
    }

    public Guid? TestTag { get; set; }

    public async Task<AnalyticalBatch> UpsertAnalyticalBatch(int? analyticalBatchSopId, int? analyticalBatchId, List<int> prepBatchIds)
    {
        ArgumentNullException.ThrowIfNull(prepBatchIds);
        //if (analyticalBatchSopId is not null && analyticalBatchId is not null)
        //    throw new InvalidOperationException("sop id and batch id cannot both be non null");

        await using var ctx = _ctxFactory.Create;
        await using var transaction = await ctx.Database.BeginTransactionAsync();

        try
        {
            List<int> newPrepBatchIds;
            AnalyticalBatch analyticalBatchGraph;

            if (analyticalBatchId != null)
            {
                analyticalBatchGraph = await FetchAnalyticalBatchGraph(analyticalBatchId, null, ctx);
                var existingPrepBatchIds = analyticalBatchGraph.PrepBatches.Select(pb => pb.Id);
                var obsoletePrepBatchIds = existingPrepBatchIds.Except(prepBatchIds).ToList();
                newPrepBatchIds = prepBatchIds.Except(existingPrepBatchIds).ToList();

                // If prepBatches are the same, return;
                if (!obsoletePrepBatchIds.Any() && !newPrepBatchIds.Any())
                {
                    await transaction.RollbackAsync();
                    return analyticalBatchGraph;
                }

                if (obsoletePrepBatchIds.Any())
                    UnRegisterObsoletePrepBatches(analyticalBatchGraph, obsoletePrepBatchIds);

                StripDownAnalyticalBatchSamples(analyticalBatchGraph, ctx);
                await ctx.SaveChangesAsync();
            }
            else
            {
                newPrepBatchIds = prepBatchIds;
                analyticalBatchGraph = await CreateAnalyticalBatchGraph(analyticalBatchSopId, ctx);
            }

            if (prepBatchIds.Any())
            {
                await AddNewPrepBatches(analyticalBatchGraph, newPrepBatchIds, ctx);
                CreateBatchSamples(analyticalBatchGraph, ctx);
                CreateControlSamples(analyticalBatchGraph, ctx);
                CreateSampleAnalyteResults(analyticalBatchGraph, ctx);
                await CreateSampleAnalyteReportableResults(analyticalBatchGraph, ctx);
                ReorderAllSamples(analyticalBatchGraph);
                CreateBatchObjects(analyticalBatchGraph);
            }


            await ctx.SaveChangesAsync();
            //           await transaction.RollbackAsync();  // Only for testing.
            await transaction.CommitAsync();

            return analyticalBatchGraph;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<(int PrepBatchCount, int AssayRequestCount, bool AnyRush)> UnbatchedPrepBatches(string sopGroup, int labId)
    {
        await using var ctx = _ctxFactory.Create;

        var pendingPrepBatches = ctx.PrepBatches
            .Where(pb =>
                pb.AnalyticalBatchId == null
                && pb.PrepBatchSop.SopGroup == sopGroup
                && pb.PrepBatchState == PrepBatchState.ReadyForAnalysis)
            .Select(pb => new
            {
                pb.PrepBatchSopId,
                SampleRushes = pb.AssayRequests.Select(ar => ar.Rush).ToList()
            }).ToList();

        var pendingPrepBatchCount = pendingPrepBatches.Count;
        var pendingSamplesCount = pendingPrepBatches.SelectMany(r => r.SampleRushes).Count();
        var anyRush = pendingPrepBatches.SelectMany(r => r.SampleRushes).Any(sr => sr == true);

        return (pendingPrepBatchCount, pendingSamplesCount, anyRush);


    }

    private void UnRegisterObsoletePrepBatches(AnalyticalBatch analyticalBatchGraph, List<int> obsoletePrepBatchIds)
    {
        var obsoletePrepBatches = analyticalBatchGraph.PrepBatches
            .Where(pb => obsoletePrepBatchIds.Contains(pb.Id))
            .ToList();

        foreach (var opb in obsoletePrepBatches)
        {
            analyticalBatchGraph.PrepBatches.Remove(opb);
            opb.PrepBatchState = PrepBatchState.ReadyForAnalysis;
        }
    }

    public async Task<List<AnalyticalBatchDashboardVm>> FetchAnalyticalBatchDashboardVm(int? analyticalBatchSopId = null)
    {
        await using var ctx = _ctxFactory.Create;
        var ret = AnalyticalBatchDashboardVm.FetchAnalyticalBatchDashboardVms(ctx, analyticalBatchSopId);
        return ret;
    }

    public async Task<int> FindAnalyticalBatchForSample(
        ISampleSpecification sampleSpec,
        int instrumentTypeId,
        int labId, InstrumentFileRaw rawData,
        NCLimsContext ctx)
    {
        var anBatchId = default(int);
        // If the sample is an analytical batch sample, the LabBatchNr is right in the sample name.  (e.g. AN12345)
        if (sampleSpec.AnalyticalBatchNr is not null)
        {
            anBatchId = await ctx.AnalyticalBatches
                .Where(ab =>
                    ab.LabId == labId
                    && ab.LabBatchId == sampleSpec.AnalyticalBatchNr)
                .Select(ab => ab.Id)
                .SingleOrDefaultAsync();

            if (anBatchId == default(int))
                throw new InvalidOperationException($"No Analytical Batch {sampleSpec.AnalyticalBatchNr} found for sample {sampleSpec.FullSampleName}");

            return anBatchId;
        }

        // If the sample is prep batch control sample that is not traceable to a manifest sample, look up the
        // Analytical batch that is associated with this its prep batch. (e.g. PR12345)
        else if (sampleSpec.PrepBatchNr is not null)
        {
            anBatchId = await ctx.AnalyticalBatches.AsNoTracking()
                .Where(ab => ab.PrepBatches.Any(pb => pb.LabBatchId == sampleSpec.PrepBatchNr))
                .Select(ab => ab.Id)
                .SingleOrDefaultAsync();

            if (anBatchId == default(int))
                throw new InvalidOperationException($"No Analytical Batch found for sample {sampleSpec.FullSampleName} in Prep Batch {sampleSpec.PrepBatchNr}");
        }

        // If it is a manifest traceable sample, ....
        // So now try to find using sample Nr and instrument type.
        else
        {
            anBatchId = await ctx.PrepBatchSamples
                .Where(pbs =>
                    pbs.BatchSampleNr == sampleSpec.FullSampleName
                    && pbs.PrepBatch != null
                    && pbs.PrepBatch.AnalyticalBatch != null
                    && pbs.PrepBatch.AnalyticalBatch.AnalyticalBatchSop.InstrumentTypeId == instrumentTypeId)
                .Select(pbs => pbs.PrepBatch.AnalyticalBatch.Id)
                .SingleOrDefaultAsync();


            if (anBatchId == default(int))
            {
                Debug.WriteLine($"No Analytical Batch found for sample {sampleSpec.FullSampleName} with InstrumentType Id {instrumentTypeId}");
                throw new InvalidOperationException(
                    $"No Analytical Batch found for sample {sampleSpec.FullSampleName} with InstrumentType Id {instrumentTypeId}");
            }
        }

        return anBatchId;
    }

    public async Task<int> EffectiveAnalyticalBatchSopId(int prepBatchSopId, DateTime effectiveDate)
    {
        await using var ctx = _ctxFactory.Create;

        var mapRow = await (
            from map in ctx.PrepBatchSopAnalyticalBatchSops
            where map.EffectiveOn <= effectiveDate
                  && map.PrepBatchSopId == prepBatchSopId
            orderby map.EffectiveOn
            select map).LastAsync();

        return mapRow.AnalyticalBatchSopId;
    }

    public async Task<List<AnalyticalBatchControlAndTestSampleListVm>> GetControlAndTestSampleVmList(int analyticalBatchId)
    {
        await using var ctx = _ctxFactory.Create;

        var analyticalBatch = await ctx.AnalyticalBatches
            .Include(ab => ab.AnalyticalBatchSop)
            .ThenInclude(absop => absop.AnalyticalBatchSopControlSamples)
            .ThenInclude(sops => sops.ControlSampleSpecification)
            .Include(ab => ab.AnalyticalBatchSamples)
            .SingleOrDefaultAsync(ab => ab.Id == analyticalBatchId);

        var prepBatches = await ctx.PrepBatches
            .Include(pb => pb.PrepBatchSop)
            .ThenInclude(pbsop => pbsop.PrepBatchSopControlSamples)
            .ThenInclude(sops => sops.ControlSampleSpecification)
            .Include(pb => pb.PrepBatchSamples)
            .Where(pb => pb.AnalyticalBatchId == analyticalBatchId)
            .ToListAsync();

        var prepBatchSamples = prepBatches.SelectMany(pb => pb.PrepBatchSamples).ToList();
        var retPbVms = prepBatchSamples
            .Select(pbs => new AnalyticalBatchControlAndTestSampleListVm(pbs))
            .ToList();

        var analyticalBatchControlSamples = analyticalBatch.AnalyticalBatchSamples
            .OfType<AnalyticalBatchControlSample>()
            .ToList();

        var retAbVms = analyticalBatchControlSamples
            .Select(acs => new AnalyticalBatchControlAndTestSampleListVm(acs))
            .ToList();

        var retVms = retPbVms.Concat(retAbVms).OrderBy(l => l.Order).ToList();
        return retVms;

    }

    private void CreateBatchObjects(AnalyticalBatch analyticalBatchGraph)
    {
        if (analyticalBatchGraph.BatchObjects.Any()) return;

        analyticalBatchGraph.BatchObjects = analyticalBatchGraph.AnalyticalBatchSop.SopFields
            .OfType<SingleValueSopField>()
            .Select(sopf => sopf.CreateBatchObject()).ToList();

        PopulateStandardBatchObjects(analyticalBatchGraph, _labAssetService);
    }

    private async Task AddNewPrepBatches(AnalyticalBatch analyticalBatchGraph, List<int> newPrepBatchIds, NCLimsContext ctx)
    {
        var newPrepBatches = new List<PrepBatch>();
        foreach (var prepBatchId in newPrepBatchIds)
        {
            var prepBatch = await _prepBatchService.FetchPrepBatchGraph(prepBatchId, ctx);
            newPrepBatches.Add(prepBatch);
        }

        var alreadyAssignedPrepBatchIds = newPrepBatches
            .Where(pb => pb.AnalyticalBatchId != null)
            .Select(pb => pb.Id)
            .ToList();

        if (alreadyAssignedPrepBatchIds.Any())
        {
            var badIds = string.Join(", ", alreadyAssignedPrepBatchIds.ToString());
            throw new InvalidOperationException($"PrepBatches {alreadyAssignedPrepBatchIds} are already assigned.");
        }

        foreach (var prepBatch in newPrepBatches)
        {
            analyticalBatchGraph.PrepBatches.Add(prepBatch);
            prepBatch.PrepBatchState = PrepBatchState.SentToAnalysis;
        }
    }

    private void CreateBatchSamples(AnalyticalBatch analyticalBatchGraph, NCLimsContext ctx)
    {
        foreach (var prepBatch in analyticalBatchGraph.PrepBatches)
        {
            var newAnBatchSamples = prepBatch.PrepBatchSamples
                .Select(pbSample => pbSample.CreateAnalyticalBatchPrepSample(analyticalBatchGraph, 1)).ToList();

            foreach (var sample in newAnBatchSamples)
                analyticalBatchGraph.AnalyticalBatchSamples.Add(sample);
        }
    }

    private void CreateControlSamples(AnalyticalBatch analyticalBatchGraph, NCLimsContext ctx)
    {
        var sopControlSamples = analyticalBatchGraph.AnalyticalBatchSop.AnalyticalBatchSopControlSamples;
        var batchControlSamples = new List<AnalyticalBatchControlSample>();

        var beforeSamplesBatch = sopControlSamples
            .Where(sop => sop.SopBatchPositionType == SopBatchPositionType.BeforeSamples)
            .Select(sop => sop.CreateControlSample(analyticalBatchGraph, 1));
        batchControlSamples.AddRange(beforeSamplesBatch);

        var afterSamplesBatch = sopControlSamples
            .Where(sop => sop.SopBatchPositionType == SopBatchPositionType.AfterSamples)
            .Select(sop => sop.CreateControlSample(analyticalBatchGraph, 1));
        batchControlSamples.AddRange(afterSamplesBatch);

        var beforeAndAfterSamplesSop = sopControlSamples
            .Where(sop => sop.SopBatchPositionType == SopBatchPositionType.BeforeAndAfterSamples);

        foreach (var sop in beforeAndAfterSamplesSop)
        {
            for (var i = 1; i <= 2; i++)
                batchControlSamples.Add(sop.CreateControlSample(analyticalBatchGraph, i));
        }

        var everyNSamplesSop = sopControlSamples
            .Where(sop => sop.SopBatchPositionType == SopBatchPositionType.EveryNSamples);

        var prepBatchCount = analyticalBatchGraph.AnalyticalBatchSamples
            .OfType<AnalyticalBatchPrepSample>()
            .Count();

        foreach (var sop in everyNSamplesSop)
        {
            var nrSamplesNeeded = analyticalBatchGraph.EveryNSamplesNeeded(sop);
            for (var i = 1; i <= nrSamplesNeeded; i++)
                batchControlSamples.Add(sop.CreateControlSample(analyticalBatchGraph, i));
        }

        analyticalBatchGraph.AnalyticalBatchSamples.AddRange(batchControlSamples);
        ctx.AnalyticalBatchControlSamples.AddRange(batchControlSamples);
    }

    private void CreateSampleAnalyteResults(AnalyticalBatch analyticalBatchGraph, NCLimsContext ctx)
    {
        var analytes = analyticalBatchGraph.AnalyticalBatchSop.AnalyticalBatchSopAnalytes;
        var samples = analyticalBatchGraph.AnalyticalBatchSamples;
        foreach (var sample in samples)
            foreach (var analyte in analytes)
                sample.SampleAnalyteResults.Add(new AnalyticalBatchSampleAnalyteResult
                {
                    AnalyticalBatchSopAnalyteId = analyte.Id,
                    AnalyticalBatchSopAnalyte = analyte
                });
    }

    private async Task CreateSampleAnalyteReportableResults(AnalyticalBatch analyticalBatchGraph, NCLimsContext ctx)
    {
        var anPrepManifestSamples = analyticalBatchGraph.AnalyticalBatchSamples.OfType<AnalyticalBatchPrepManifestSample>()
            .Where(ps => ps.PrepBatchSample is PrepBatchManifestSample)
            .ToList();

        if (!anPrepManifestSamples.Any())
        {
            var x = 5;
        }

        var sampleAssay = anPrepManifestSamples.First().NavToSampleAssay;

        var existingSamplePanelAggregateResults = await ctx.SampleAnalyteReportableResults
            .Where(agr => agr.SampleAssayId == sampleAssay.Id)
            .ToListAsync();

        var resultsGroupedByAnalyteid = anPrepManifestSamples
            .SelectMany(s => s.SampleAnalyteResults)
            .GroupBy(sar => sar.AnalyticalBatchSopAnalyte.AnalyteId);

        foreach (var resultGroup in resultsGroupedByAnalyteid)
        {
            var aggregate = existingSamplePanelAggregateResults
                .SingleOrDefault(ag => ag.AnalyteId == resultGroup.Key);

            aggregate ??= new SampleAnalyteReportableResult
            {
                AnalyteId = resultGroup.Key,
                SampleAssayId = sampleAssay.Id
            };

            foreach (var result in resultGroup)
            {
                result.SampleAnalyteReportableResult = aggregate;
            }
        }
    }

    private void ReorderAllSamples(AnalyticalBatch analyticalBatchGraph)
    {
        // BeforeSamples control samples
        var beforeSamplesControlSamples = analyticalBatchGraph.AnalyticalBatchSamples
            .OfType<AnalyticalBatchControlSample>()
            .Where(cs => cs.AnalyticalBatchSopControlSample.SopBatchPositionType == SopBatchPositionType.BeforeSamples)
            .OrderBy(cs => cs.AnalyticalBatchSopControlSample.ControlSampleOrder)
            .ToList();

        var beforeAndAfterControlSampleGroups = analyticalBatchGraph.AnalyticalBatchSamples
            .OfType<AnalyticalBatchControlSample>()
            .Where(cs =>
                cs.AnalyticalBatchSopControlSample.SopBatchPositionType == SopBatchPositionType.BeforeAndAfterSamples)
            .GroupBy(cs => cs.AnalyticalBatchSopControlSample.ControlSampleSpecificationId)
            .OrderBy(csg => csg.First().AnalyticalBatchSopControlSample.ControlSampleOrder)
            .ToList();

        var everyNSampleGroups = analyticalBatchGraph.AnalyticalBatchSamples
            .OfType<AnalyticalBatchControlSample>()
            .Where(cs =>
                cs.AnalyticalBatchSopControlSample.SopBatchPositionType == SopBatchPositionType.EveryNSamples)
            .GroupBy(cs => cs.AnalyticalBatchSopControlSample.ControlSampleSpecificationId)
            .OrderBy(csg => csg.First().AnalyticalBatchSopControlSample.ControlSampleOrder)
            .ToList();

        var afterSamplesControlSamples = analyticalBatchGraph.AnalyticalBatchSamples
            .OfType<AnalyticalBatchControlSample>()
            .Where(cs => cs.AnalyticalBatchSopControlSample.SopBatchPositionType == SopBatchPositionType.AfterSamples)
            .OrderBy(cs => cs.AnalyticalBatchSopControlSample.ControlSampleOrder)
            .ToList();

        var prepSamples = analyticalBatchGraph.AnalyticalBatchSamples.OfType<AnalyticalBatchPrepSample>()
            .OrderBy(s => s.PrepBatchSample.BatchPosition)
            .ToList();

        var sampleOrder = 0;
        sampleOrder = OrderControlSamplesThatGoBeforePrepSamples(
            sampleOrder,
            beforeSamplesControlSamples,
            beforeAndAfterControlSampleGroups);

        _ = OrderPrepSamples(sampleOrder, prepSamples);

        sampleOrder = OrderEveryNControlSamples(analyticalBatchGraph);
        OrderControlSamplesThatGoAfterPrepSamples(
            sampleOrder,
            afterSamplesControlSamples,
            beforeAndAfterControlSampleGroups);
    }

    private void OrderControlSamplesThatGoAfterPrepSamples(
        int sampleOrder,
        List<AnalyticalBatchControlSample> afterSamplesControlSamples,
        List<IGrouping<int, AnalyticalBatchControlSample>> beforeAndAfterControlSampleGroups)
    {
        foreach (var sample in afterSamplesControlSamples)
            sample.SampleOrder = sampleOrder++;

        foreach (var sampleGroup in beforeAndAfterControlSampleGroups)
            sampleGroup.Last().SampleOrder = sampleOrder++;
    }

    private int OrderEveryNControlSamples(AnalyticalBatch anBatchGraph)
    {
        anBatchGraph.ValidateEveryNControlSampleCount();
        var prepSamples = anBatchGraph.AnalyticalBatchSamples
            .OfType<AnalyticalBatchPrepSample>()
            .OrderBy(s => s.PrepBatchSample.BatchPosition)
            .ToList();

        var everyNGroups = anBatchGraph.AnalyticalBatchSamples
            .OfType<AnalyticalBatchControlSample>()
            .Where(cs => cs.AnalyticalBatchSopControlSample.SopBatchPositionType == SopBatchPositionType.EveryNSamples)
            .GroupBy(cs => cs.AnalyticalBatchSopControlSample.Id)
            .OrderBy(csg => csg.First().AnalyticalBatchSopControlSample.ControlSampleOrder)
            .ToList();

        var everyNListGroups = everyNGroups
            .Select(g => new
            {
                Key = g.Key,
                everyN = g.First().AnalyticalBatchSopControlSample.EveryNSamples,
                controlSamples = g.ToList()
            }).ToList();

        var sampleOrder = prepSamples.First().SampleOrder;

        // Put one of each grouped control sample before all the prepSamples
        foreach (var everyNListGroup in everyNListGroups)
        {
            var controlSample = everyNListGroup.controlSamples.First();
            controlSample.SampleOrder = sampleOrder++;
            everyNListGroup.controlSamples.Remove(controlSample);
        }

        // Insert control samples between prep samples.
        var prepBatchIndex = 0;
        while (prepBatchIndex < prepSamples.Count())
        {
            foreach (var everyNListGroup in everyNListGroups)
            {
                if (prepBatchIndex == 0) continue;
                if (prepBatchIndex % everyNListGroup.everyN != 0) continue;
                var firstControlSample = everyNListGroup.controlSamples.First();
                firstControlSample.SampleOrder = sampleOrder++;
                everyNListGroup.controlSamples.Remove(firstControlSample);
            }

            prepSamples[prepBatchIndex++].SampleOrder = sampleOrder++;
        }

        // Put any remaining ones after the prep samples.
        foreach (var everyNListGroup in everyNListGroups)
        {
            var controlSample = everyNListGroup.controlSamples.FirstOrDefault();
            if (controlSample is null) continue;
            controlSample.SampleOrder = sampleOrder++;
            everyNListGroup.controlSamples.Remove(controlSample);
        }

        return sampleOrder;
    }

    private int OrderPrepSamples(int sampleOrder, List<AnalyticalBatchPrepSample> anSamples)
    {
        var prepManifestSamples = anSamples.OfType<AnalyticalBatchPrepManifestSample>();
        var prepControlSamples = anSamples.OfType<AnalyticalBatchPrepControlSample>();

        var anPrepBatchSamples = new List<AnalyticalBatchSample>();
        anPrepBatchSamples.AddRange(prepControlSamples);
        anPrepBatchSamples.AddRange(prepManifestSamples);

        foreach (var sample in anPrepBatchSamples)
            sample.SampleOrder = sampleOrder++;

        return sampleOrder;
    }

    private int OrderControlSamplesThatGoBeforePrepSamples(
        int sampleOrder,
        List<AnalyticalBatchControlSample> beforeSamplesControlSamples,
        List<IGrouping<int, AnalyticalBatchControlSample>> beforeAndAfterControlSampleGroups)
    {
        foreach (var sample in beforeSamplesControlSamples)
            sample.SampleOrder = sampleOrder++;

        foreach (var b4AfterGroup in beforeAndAfterControlSampleGroups)
            b4AfterGroup.First().SampleOrder = sampleOrder++;

        return sampleOrder;
    }

    private void StripDownAnalyticalBatchSamples(AnalyticalBatch analyticalBatchGraph, NCLimsContext ctx)
    {
        analyticalBatchGraph.AnalyticalBatchSamples.SelectMany(s => s.SampleAnalyteResults).ForEach(ar => ctx.Entry(ar).State = EntityState.Deleted);
        analyticalBatchGraph.AnalyticalBatchSamples.ForEach(sample => ctx.Entry(sample).State = EntityState.Deleted);
    }

    private async Task<AnalyticalBatch> CreateAnalyticalBatchGraph(int? analyticalBatchSopId, NCLimsContext ctx)
    {
        if (analyticalBatchSopId == null) throw new ArgumentNullException(nameof(analyticalBatchSopId));
        if (ctx == null) throw new ArgumentNullException(nameof(ctx));

        var anBatchSopGraph = await FetchAnalyticalBatchSopGraph(analyticalBatchSopId, ctx);
        if (anBatchSopGraph == null)
            throw new InvalidOperationException($"AnalyticalBatchSop {analyticalBatchSopId} not found.");

        var labId = _userDetailService.Lab.Id;
        var labBatchNr =
            _labCounterService.IncrementAndReturnNewValue(labId, LabCounterService.LabCounters.PrepBatchNr, 1);
        var userId = _userDetailService.User.Id;
        var startedOn = DateTime.Now;

        var anBatch = new AnalyticalBatch
        {
            AnalyticalBatchSop = anBatchSopGraph,
            BatchObjects = anBatchSopGraph.SopFields.OfType<SingleValueSopField>()
                .Select(sopf => sopf.CreateBatchObject()).ToList(),
            StartedOn = startedOn,
            ApplicationUserId = userId,
            LabBatchId = $"AN{labBatchNr}",
            LabId = labId,
            AnalyticalBatchState = AnalyticalBatchState.Ready,
            TestTag = TestTag
        };

        ctx.Batches.Add(anBatch);

        await ctx.SaveChangesAsync();

        foreach (var bo in anBatch.BatchObjects)
            bo.Batch = anBatch;

        return anBatch;
    }

    public async Task<AnalyticalBatchSop> FetchAnalyticalBatchSopGraph(int? analyticalBatchSopId, NCLimsContext ctx)
    {
        if (analyticalBatchSopId == null) throw new ArgumentNullException(nameof(analyticalBatchSopId));
        var anSop = ctx.AnalyticalBatchSops
            .Include(asop => asop.AnalyticalBatchSopAnalytes)
            .Include(asop => asop.AnalyticalBatchSopControlSamples)
            .ThenInclude(acs => acs.ControlSampleSpecification)
            .Include(asop => asop.SopFields)
            .SingleOrDefault(asop => asop.Id == analyticalBatchSopId.Value);
        return anSop;
    }

    public async Task<AnalyticalBatch> FetchAnalyticalBatchGraph(int? analyticalBatchId, string analyticalBatchNr, NCLimsContext ctx)
    {
        try
        {
            var anBatch = await ctx.AnalyticalBatches
                .Include(ab => ab.BatchObjects)
                .Include(ab => ab.AnalyticalBatchSop)
                .Include(ab => ab.AnalyticalBatchSamples)
                .ThenInclude(abs => abs.SampleAnalyteResults)
                .Include(ab => ab.PrepBatches)
                .SingleOrDefaultAsync(ab =>
                    (analyticalBatchId != null && ab.Id == analyticalBatchId)
                || (analyticalBatchNr != null && ab.LabBatchId == analyticalBatchNr));

            await FetchAnalyticalBatchSopGraph(anBatch.AnalyticalBatchSopId, ctx);

            foreach (var prepBatch in anBatch.PrepBatches)
            {
                await _prepBatchService.FetchPrepBatchGraph(prepBatch.Id, ctx);
            }
            return anBatch;
        }
        catch (Exception ex)
        {

            throw;
        }
    }

    public async Task<InstrumentFile> MapRawInstrumentDataToStorageEntities(
        int analyticalBatchId,
        int analyticalBatchSampleId,
        Models.FileStorage fileStorage,
        InstrumentFileRaw rawResults,
        int userId,
        int labId,
        NCLimsContext ctx)
    {
        var instrumentFile = rawResults.MapToInstrumentFile(userId, labId);
        instrumentFile.FileStorage = fileStorage;

        var instrumentSampleRaw = rawResults.InstrumentSampleRaws.Single();

        var assayRequestId = await FindAssayRequestId(analyticalBatchSampleId, ctx);

        var instrumentSample = instrumentSampleRaw.MapToInstrumentSample(assayRequestId, analyticalBatchSampleId);
        instrumentFile.InstrumentSamples.Add(instrumentSample);

        var instrumentTypeAnalytes = ctx.InstrumentTypeAnalytes.AsNoTracking()
            .Where(ia => ia.InstrumentTypeId == rawResults.InstrumentTypeId)
            .Select(ia => new { ia.AnalyteId, ia.AnalyteAlias })
            .ToList();

        foreach (var rawAnalyte in instrumentSampleRaw.InstrumentAnalyteRaws)
        {
            var analyteId = instrumentTypeAnalytes
                .Where(ia => ia.AnalyteAlias.Equals(rawAnalyte.InstrumentAnalyteName))
                .Select(ia => ia.AnalyteId)
                .SingleOrDefault();
            if (analyteId is default(int))
                continue;
            var instrumentSampleAnalyte = rawAnalyte.MapToInstrumentSampleAnalyte(analyteId);
            instrumentSample.InstrumentAnalytes.Add(instrumentSampleAnalyte);
        }

        return instrumentFile;
    }

    private async Task<int?> FindAssayRequestId(int analyticalBatchSampleId, NCLimsContext ctx)
    {
        var assayRequestId = await ctx.PrepBatchManifestSamples
            .Where(pbs => pbs.AnalyticalBatchPrepManifestSample.Id == analyticalBatchSampleId)
            .Select(pbs => pbs.AssayRequestId)
            .SingleOrDefaultAsync();

        return assayRequestId == default ? null : assayRequestId;
    }

    public async Task MapRawResultsToAnBatchSampleResults(
        int analyticalBatchSampleId,
        IEnumerable<InstrumentSampleAnalyte> rawResults,
        NCLimsContext ctx)
    {
        var nonComputedBatchAnalyteResults = await ctx.AnalyticalBatchSampleAnalyteResults
            .Include(ar => ar.AnalyticalBatchSopAnalyte)
            .ThenInclude(sopa => sopa.Analyte)
            .Where(res =>
                res.AnalyticalBatchSampleId == analyticalBatchSampleId
                && !res.AnalyticalBatchSopAnalyte.Computed)
            .ToListAsync();

        foreach (var batchAnalyteResult in nonComputedBatchAnalyteResults)
        {
            var rawResult = rawResults
                .SingleOrDefault(rr => rr.AnalyteId == batchAnalyteResult.AnalyticalBatchSopAnalyte.AnalyteId);
            //if (rawResult is null)
            //    throw new InvalidOperationException(
            //        $"Cannot find raw result for {batchAnalyteResult.AnalyticalBatchSopAnalyte.Analyte.Name}");

            batchAnalyteResult.MeasuredResult = rawResult?.MeasuredResult;
            batchAnalyteResult.PeakArea = rawResult?.PeakArea;
        }
    }

    public List<AnalyticalBatchSampleAnalyteResult> CreateResultBranch(InstrumentSample instrumentSample, int analyticalBatchSampleId, int analyticalBatchId, NCLimsContext ctx)
    {
        var x = ctx.AnalyticalBatches
            .Where(ab => ab.Id == analyticalBatchId)
            .Select(ab => ab.AnalyticalBatchSop.AnalyticalBatchSopAnalytes)
            .Single();

        var sopAnalytes = ctx.AnalyticalBatches
            .Where(ab => ab.Id == analyticalBatchId)
            .Select(ab => ab.AnalyticalBatchSop.AnalyticalBatchSopAnalytes
                .Select(absan => new { absan.Id, absan.AnalyteId, absan.Computed }).ToList())
            .Single();



        var sampleAnalyteResults = new List<AnalyticalBatchSampleAnalyteResult>();

        foreach (var sopAnalyte in sopAnalytes)
        {
            var sampleAnalyteResult = new AnalyticalBatchSampleAnalyteResult
            { AnalyticalBatchSopAnalyteId = sopAnalyte.Id, AnalyticalBatchSampleId = analyticalBatchSampleId };

            var rawAnalyteResult = instrumentSample.InstrumentAnalytes
                .SingleOrDefault(ia => ia.AnalyteId == sopAnalyte.AnalyteId);

            if (!sopAnalyte.Computed)
                sampleAnalyteResult.MeasuredResult = double.TryParse(rawAnalyteResult.RawMeasuredResult, out var measuredResult)
                    ? measuredResult
                    : 0D;

            sampleAnalyteResults.Add(sampleAnalyteResult);
        }
        return sampleAnalyteResults;
    }

    public int FindAnalyticalBatchSampleId(
         string rawSampleName,
        int analyticalBatchId,
        NCLimsContext ctx)
    {
        try
        {
            if (string.IsNullOrEmpty(rawSampleName))
                throw new ArgumentException("Value cannot be null or empty.", nameof(rawSampleName));

            var sampleSpecification = new SampleSpecification(rawSampleName);

            // If the sample is an analytical batch control sample.
            if (sampleSpecification.AnalyticalBatchNr is not null)
            {
                var x = ctx.AnalyticalBatchControlSamples
                    .Where(acs =>
                        acs.AnalyticalBatch.LabBatchId == sampleSpecification.AnalyticalBatchNr
                        && acs.AnalyticalBatchSopControlSample.ControlSampleSpecification.ControlSampleType == sampleSpecification.ControlSampleType
                        && acs.RepNumber == sampleSpecification.ControlTypeIndex)
                    .Select(acs => acs)
                    .ToList();

                var analyticalControlSampleId = ctx.AnalyticalBatchControlSamples
                    .Where(acs =>
                        acs.AnalyticalBatch.LabBatchId == sampleSpecification.AnalyticalBatchNr
                        && acs.AnalyticalBatchSopControlSample.ControlSampleSpecification.ControlSampleType == sampleSpecification.ControlSampleType
                        && acs.RepNumber == sampleSpecification.ControlTypeIndex)
                    .Select(acs => acs.Id)
                    .SingleOrDefault();

                if (analyticalControlSampleId == default(int))
                    throw new InvalidOperationException(
                        $"Cannot find AnalyticalControl Sample for Instrument Sample {rawSampleName}");

                return analyticalControlSampleId;
            }

            // If the sample is a prep batch control sample.
            else if (sampleSpecification.PrepBatchNr is not null)
            {
                var analyticalControlSampleId = ctx.AnalyticalBatchPrepSamples
                    .Where(aps =>
                        aps.AnalyticalBatch.Id == analyticalBatchId
                        && aps.PrepBatchSample.BatchSampleNr == sampleSpecification.FullSampleName)
                    .Select(aps => aps.Id)
                    .SingleOrDefault();

                if (analyticalControlSampleId == default)
                    throw new InvalidOperationException(
                        $"Cannot find AnalyticalBatchSample for PrepBatchControlSample {rawSampleName}");

                return analyticalControlSampleId;
            }

            // Else the sample is a manifest traceable sample.
            else
            {
                var analyticalControlSampleId = ctx.AnalyticalBatchPrepSamples
                    .Where(aps =>
                        aps.AnalyticalBatch.Id == analyticalBatchId
                        && aps.PrepBatchSample.BatchSampleNr == sampleSpecification.FullSampleName)
                    .Select(aps => aps.Id)
                    .SingleOrDefault();

                if (analyticalControlSampleId == default(int))
                    throw new InvalidOperationException(
                        $"Cannot find AnalyticalBatchSample for PrepBatchSample {rawSampleName}");

                return analyticalControlSampleId;
            }
        }

        catch (Exception ex)
        {

            throw;
        }
    }
}