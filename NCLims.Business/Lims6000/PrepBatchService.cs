using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EnumerableExtensions;
using Microsoft.EntityFrameworkCore;
using NCLims.Business.Lims6000.LabAssets;
using NCLims.Data;
using NCLims.Models.Lims6000;
using Telerik.DataSource.Extensions;

namespace NCLims.Business.Lims6000;

public interface IPrepBatchService
{
    Guid? TestTag { get; set; }
    Task<PrepBatch> UpsertPrepBatch(PrepBatchVm activePrepBatchVm);
    Task<List<PrepBatchService.AssayRequestReplicates>> GenerateManifestSampleNames(PrepBatchVm prepBatchVm);
    Task<List<int>> EffectivePrepBatchSopIds(string sopGroup);

    Task<PrepBatch> CreateNewPrepBatchGraph(PrepBatchVm prepBatchVm,
        NCLimsContext ctx);

    Task<List<PrepBatchDashboardVm>> FetchPrepBatchDashboardVms(int? prepBatchSopId = null, bool includeSamples = false);
    Task<List<PrepBatchVm>> FetchInProcessOrReadyForAnalysisPrepBatchVms(int prepBatchSopId);
    Task<PrepBatchSop> FetchPrepBatchSopGraph(int prepBatchSopId, NCLimsContext ctx);
    Task<PrepBatch> FetchPrepBatchGraph(int prepBatchId, NCLimsContext ctx);
    Task<(int AssayRequestCount, bool AnyRush)> UnbatchedAssayRequestCount(string sopGroup, int labId);
    Task<int> FindEffectivePrepBatchSopId(AssayRequest assayRequest);
}

public class PrepBatchService : BatchService, IPrepBatchService
{
    private readonly INCLimsContextFactory _ctxFactory;
    private readonly ILabCounterService _labCounterService;
    private readonly IUserDetailService _userDetailService;
    private readonly ILabAssetsService _labAssetService;

    public PrepBatchService(INCLimsContextFactory ctxFactory,
        ILabCounterService labCounterService,
        IUserDetailService userDetailService,
        ILabAssetsService labAssetService) : base(labAssetService)
    {
        _ctxFactory = ctxFactory;
        _labCounterService = labCounterService;
        _userDetailService = userDetailService;
        _labAssetService = labAssetService ?? throw new ArgumentNullException(nameof(labAssetService));
    }

    public Guid? TestTag { get; set; } = null;

    public async Task<PrepBatch> UpsertPrepBatch(PrepBatchVm activePrepBatchVm)
    {
        await using var ctx = _ctxFactory.Create;
        await using var transaction = await ctx.Database.BeginTransactionAsync();

        try
        {
            var prepBatchGraph = (activePrepBatchVm.PrepBatchId is null)
                ? await CreateNewPrepBatchGraph(activePrepBatchVm, ctx)
                : await FetchPrepBatchGraph(activePrepBatchVm.PrepBatchId.Value, ctx);

            if (prepBatchGraph == null)
                throw new InvalidOperationException($"Cannot fetch PrepBatch of Id {activePrepBatchVm.PrepBatchId}");

            // This hard-deletes all the collection items for a fresh start.
            StripDownPrepBatchGraph(prepBatchGraph, ctx);
            // This gets rid of the hard-deleted collection items from the context. 
            await ctx.SaveChangesAsync();

            if (activePrepBatchVm.Samples?.Any() ?? false)
            {
                // PrepBatch is built up anew from the stuff in the incoming VM.
                CreateBatchManifestSamples(prepBatchGraph, activePrepBatchVm, ctx);
                AddControlSamples(prepBatchGraph, activePrepBatchVm, ctx);
                CreateBatchObjects(prepBatchGraph, activePrepBatchVm);
                UpdateBatchState(prepBatchGraph, activePrepBatchVm);
                FixUpBatchPosition(prepBatchGraph, activePrepBatchVm);
            }

            await ctx.SaveChangesAsync();
            await transaction.CommitAsync();
            return prepBatchGraph;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<List<AssayRequestReplicates>> GenerateManifestSampleNames(PrepBatchVm prepBatchVm)
    {
        await using var ctx = _ctxFactory.Create;
        var arReplicates = new List<AssayRequestReplicates>();
        foreach (var sample in prepBatchVm.Samples)
        {
            var arReps = await GenerateManifestSampleName(sample, ctx);
            arReplicates.AddRange(arReps);
        }
        return arReplicates;
    }

    public async Task<List<int>> EffectivePrepBatchSopIds(string sopGroup)
    {
        await using var ctx = _ctxFactory.Create;
        var prepBatchSopIds = await ctx.EffectiveManifestSampleTypePrepBatchSops
            .Where(sop => sop.SopGroup == sopGroup)
            .Select(sop => sop.PrepBatchSopId)
            .ToListAsync();
        return prepBatchSopIds;
    }

    private async Task<List<AssayRequestReplicates>> GenerateManifestSampleName(PrepBatchSampleVm sampleVm, NCLimsContext ctx)
    {
        var SampleAssayId = await ctx.AssayRequests
            .Where(ar => ar.Id == sampleVm.AssayRequestId)
            .Select(ar => ar.SampleAssayId)
            .SingleAsync();

        var labSampleNr = int.Parse(sampleVm.LabSampleNr);

        var siblingAssayRequests = await ctx.AssayRequests
            .Where(ar =>
                ar.SampleAssayId == SampleAssayId
                && ar.SampleAssay.Sample.LabSampleNr == labSampleNr
                && ar.Id <= sampleVm.AssayRequestId)
            .OrderBy(ar => ar.RequestedOn)
            .Select(ar => new { ar.Id, ar.NumberOfReplicates })
            .ToListAsync();

        var thisAssayRequest = siblingAssayRequests
            .Single(ar => ar.Id == sampleVm.AssayRequestId);

        var earlierAssayRequests = siblingAssayRequests
            .Where(ar => ar.Id != thisAssayRequest.Id)
            .ToList();

        var sumEarlierReplicates = earlierAssayRequests.Sum(ar => ar.NumberOfReplicates);
        var sampleNames = Enumerable.Range(sumEarlierReplicates + 1, thisAssayRequest.NumberOfReplicates)
            .Select(rep => new SampleSpecification(sampleVm.LabSampleNr, rep))
            .Select(sampleSpec => sampleSpec.FullSampleName)
            .ToList();

        var arReplicates = sampleNames.Select(sn => new AssayRequestReplicates
        {
            AssayRequestId = sampleVm.AssayRequestId,
            SampleReplicateName = sn,
        }).ToList();

        return arReplicates;
    }

    private void CreateBatchObjects(PrepBatch prepBatchGraph, PrepBatchVm activePrepBatchVm)
    {
        ArgumentNullException.ThrowIfNull(prepBatchGraph);
        ArgumentNullException.ThrowIfNull(activePrepBatchVm);

        if (prepBatchGraph.BatchObjects.Any()) return;

        prepBatchGraph.BatchObjects = prepBatchGraph.PrepBatchSop.SopFields
            .OfType<SingleValueSopField>()
            .Select(sopf => sopf.CreateBatchObject()).ToList();
        PopulateStandardBatchObjects(prepBatchGraph, _labAssetService);
    }

    private void StripDownPrepBatchGraph(PrepBatch prepBatchGraph, NCLimsContext ctx)
    {
        prepBatchGraph.PrepBatchControlSamples.ForEach(s => ctx.Entry(s).State = EntityState.Deleted);
        prepBatchGraph.PrepBatchManifestSamples.ForEach(s => ctx.Entry(s).State = EntityState.Deleted);
        prepBatchGraph.AssayRequests.ForEach(ar => ar.PrepBatchId = null);
    }

    public async Task<PrepBatch> CreateNewPrepBatchGraph(PrepBatchVm prepBatchVm,
         NCLimsContext ctx)
    {
        if (ctx == null) throw new ArgumentNullException(nameof(ctx));
        var prepBatchSopGraph = await FetchPrepBatchSopGraph(prepBatchVm.PrepBatchSopId, ctx);
        if (prepBatchSopGraph == null)
            throw new ArgumentOutOfRangeException($"No prepBatchSop found for id {prepBatchVm.PrepBatchSopId}");

        var labId = 1001;//_userDetailService.Lab.Id;
        var labBatchNr =
            _labCounterService.IncrementAndReturnNewValue(labId, LabCounterService.LabCounters.PrepBatchNr, 1);
        var userId = 208;// _userDetailService.User.Id;
        var startedOn = DateTime.Now;

        var prepBatch = new PrepBatch
        {
            PrepBatchSop = prepBatchSopGraph,
            StartedOn = startedOn,
            ApplicationUserId = userId,
            LabBatchId = $"PR{labBatchNr}",
            LabId = labId,
            PrepBatchState = PrepBatchState.InProcess,
            TestTag = TestTag
        };

        ctx.Batches.Add(prepBatch);

        await ctx.SaveChangesAsync();

        foreach (var bo in prepBatch.BatchObjects)
            bo.Batch = prepBatch;

        return prepBatch;
    }

    public async Task<List<PrepBatchDashboardVm>> FetchPrepBatchDashboardVms(int? prepBatchSopId = null, bool includeSamples = false)
    {
        await using var ctx = _ctxFactory.Create;
        var ret = PrepBatchDashboardVm.FetchBatchDashboardVms(ctx, prepBatchSopId, includeSamples);
        return ret;
    }

    public async Task<List<PrepBatchVm>> FetchInProcessOrReadyForAnalysisPrepBatchVms(int prepBatchSopId)
    {
        await using var ctx = _ctxFactory.Create;
        var prepBatches = ctx.PrepBatches.ProjectToInProcessOrReadyForAnalysisPrepBatchVms(prepBatchSopId);
        return prepBatches.ToList();
    }

    public async Task<PrepBatchSop> FetchPrepBatchSopGraph(int prepBatchSopId, NCLimsContext ctx)
    {
        var prepBatchSopGraph = await ctx.PrepBatchSops
            .Include(pbsop => pbsop.SopFields)
            .Include(pbsop => pbsop.PrepBatchSopControlSamples)
            .ThenInclude(cs => cs.ControlSampleSpecification)
            .SingleAsync(pbsop => pbsop.Id == prepBatchSopId);

        if (prepBatchSopGraph?.SopFields == null) return prepBatchSopGraph;
        if (prepBatchSopGraph.SopFields.IsEmpty()) return prepBatchSopGraph;

        var labAssetTypeFieldIds = prepBatchSopGraph.SopFields.OfType<LabAssetSopField>()
            .Select(f => f.LabAssetTypeId).ToList();

        // These will marry up with the lab asset type fields in the EF context.
        var labAssetGraphs = await ctx.LabAssetTypes
            .Include(lat => lat.LabAssets)
            .Where(lat => labAssetTypeFieldIds.Contains(lat.Id))
            .ToListAsync();

        var instrumentTypeFieldIds = prepBatchSopGraph.SopFields.OfType<InstrumentTypeSopField>()
            .Select(f => f.InstrumentTypeId).ToList();

        // These will marry up with the lab asset type fields in the EF context.
        var instrumentTypeGraphs = await ctx.InstrumentTypes
            .Include(it => it.Instruments)
            .Where(it => instrumentTypeFieldIds.Contains(it.Id))
            .ToListAsync();


        return prepBatchSopGraph;
    }

    public async Task<PrepBatch> FetchPrepBatchGraph(int prepBatchId, NCLimsContext ctx)
    {
        var prepBatchGraph = await ctx.PrepBatches
            .Include(pb => pb.BatchObjects)
            .Include(pb => pb.AssayRequests)
            .ThenInclude(ar => ar.SampleAssay)
            .Include(pb => pb.PrepBatchSamples)
            .Where(pb => pb.Id == prepBatchId)
            .SingleAsync();

        // The context will marry the PrepBatchSop with the PrepBatch
        await FetchPrepBatchSopGraph(prepBatchGraph.PrepBatchSopId, ctx);

        return prepBatchGraph;
    }

    public async Task<(int AssayRequestCount, bool AnyRush)> UnbatchedAssayRequestCount(string sopGroup, int labId)
    {
        await using var ctx = _ctxFactory.Create;

        var distinctEffectiveManifestSampleTypeIds = ctx.EffectiveManifestSampleTypePrepBatchSops
            .Where(mstb =>
                mstb.LabId == labId
                && mstb.SopGroup == sopGroup)
            .Select(mstb => mstb.ManifestSampleTypeId)
            .Distinct();

        var pendingAssayRequests = ctx.AssayRequests
            .Where(ar => ar.PrepBatchId == null);

        var assayRequests = await (from effectiveManifestSampleTypeId in distinctEffectiveManifestSampleTypeIds
                                   join par in pendingAssayRequests
                                       on effectiveManifestSampleTypeId equals par.ManifestSampleTypeId
                                   select par.Rush).ToListAsync();

        return (assayRequests.Count, assayRequests.Any(ar => ar));
    }

    public async Task<int> FindEffectivePrepBatchSopId(AssayRequest assayRequest)
    {
        await using var ctx = _ctxFactory.Create;
        var panelGroupId = await ctx.AssayRequests
            .Where(ar => ar.Id == assayRequest.Id)
            .Select(ar => ar.SampleAssay.AssayId)
            .SingleAsync();

        var effectiveSopId = await ctx.EffectiveManifestSampleTypePrepBatchSops
            .Where(mstb =>
                mstb.ManifestSampleTypeId == assayRequest.ManifestSampleTypeId
                && mstb.PanelGroupId == panelGroupId)
            .Select(mstb => mstb.PrepBatchSopId)
            .SingleAsync();

        return effectiveSopId;
    }

    private void FixUpBatchPosition(PrepBatch prepBatchGraph, PrepBatchVm activePrepBatchVm)
    {
        var beforeControlSamples = prepBatchGraph.PrepBatchControlSamples
            .Where(cs => cs.PrepBatchSopControlSample.SopBatchPositionType == SopBatchPositionType.BeforeSamples)
            .OrderBy(cs => cs.PrepBatchSopControlSample.ControlSampleOrder)
            .ToList();
        var afterControlSamples = prepBatchGraph.PrepBatchControlSamples
            .Where(cs => cs.PrepBatchSopControlSample.SopBatchPositionType == SopBatchPositionType.AfterSamples)
            .OrderBy(cs => cs.PrepBatchSopControlSample.ControlSampleOrder)
            .ToList();

        var batchSamples = prepBatchGraph.PrepBatchManifestSamples;

        var batchPosition = 1;
        foreach (var beforeControlSample in beforeControlSamples)
            beforeControlSample.BatchPosition = batchPosition++;

        foreach (var sampleVm in activePrepBatchVm.Samples)
        {
            var batchSample = batchSamples
                .Single(bs => bs.AssayRequestId == sampleVm.AssayRequestId
                              && bs.RepNumber == sampleVm.RepNumber);
            batchSample.BatchPosition = batchPosition++;
            foreach (var afterControlSample in afterControlSamples)
                afterControlSample.BatchPosition = batchPosition++;
        }
    }

    protected void AddControlSamples(PrepBatch prepBatchGraph, PrepBatchVm activePrepBatchVm, NCLimsContext ctx)
    {
        ArgumentNullException.ThrowIfNull(prepBatchGraph);
        ArgumentNullException.ThrowIfNull(activePrepBatchVm);
        ArgumentNullException.ThrowIfNull(ctx);

        if (prepBatchGraph.PrepBatchSop.PrepBatchSopControlSamples.IsEmpty()) return;

        var defaultManifestSampleForDup = prepBatchGraph.PrepBatchManifestSamples.First();

        var sopDupControls =
            prepBatchGraph.PrepBatchSop.PrepBatchSopControlSamples.OfType<PrepBatchSopDupControlSample>()
                .ToList();

        var nonDupSopControls = prepBatchGraph.PrepBatchSop.PrepBatchSopControlSamples
            .Except(sopDupControls);

        var nonDupControlSamples = nonDupSopControls
            .Select(sopCs => sopCs.CreateControlSample(
                prepBatchGraph.LabBatchId,
                1))
            .ToList();

        foreach (var sopDupControl in sopDupControls)
        {
            var dupSopControlPartnerId = sopDupControl.PartnerSopControlSampleId;
            // Assume that the dup sample is a dup of a manifest sample.
            PrepBatchSample dupPartnerSample = defaultManifestSampleForDup;

            // If the sopDupControlSample already has a dupControlSample partner 
            //   then override the default with the partner control sample.
            if (dupSopControlPartnerId != null)
                dupPartnerSample = nonDupControlSamples
                        .Single(s => s.PrepBatchSopControlSampleId == dupSopControlPartnerId);

            var dupControlSample = sopDupControl.CreateControlSample(dupPartnerSample.BatchSampleNr, 1, dupPartnerSample);
            nonDupControlSamples.Add(dupControlSample);
        }

        foreach (var controlSample in nonDupControlSamples)
        {
            var baseNr = prepBatchGraph.LabBatchId;

            if (controlSample is PrepBatchDupControlSample dupControlSample)
                if (dupControlSample.PartnerSample is PrepBatchManifestSample dupPartnerManifestSample)
                    baseNr = dupPartnerManifestSample.BatchSampleNr;

            var sampleSpec = new SampleSpecification(baseNr,
                controlSample.PrepBatchSopControlSample.ControlSampleSpecification.ControlSampleType, 1);
            controlSample.BatchSampleNr = sampleSpec.FullSampleName;
        }

        prepBatchGraph.PrepBatchSamples.AddRange(nonDupControlSamples);
        ctx.PrepBatchSamples.AddRange(nonDupControlSamples);
    }

    protected void CreateBatchManifestSamples(
         PrepBatch prepBatchGraph,
         PrepBatchVm prepBatchVm,
         NCLimsContext ctx)
    {
        ArgumentNullException.ThrowIfNull(prepBatchGraph);
        ArgumentNullException.ThrowIfNull(prepBatchVm);

        if (prepBatchVm?.Samples is null || !prepBatchVm.Samples.Any())
            return;

        foreach (var sampleVm in prepBatchVm.Samples)
        {
            var prepBatchSample = new PrepBatchManifestSample
            {
                AssayRequestId = sampleVm.AssayRequestId,
                PrepBatch = prepBatchGraph,
                Description = "Sample",
                RepNumber = sampleVm.RepNumber,
                Dilution = sampleVm.Dilution ?? prepBatchGraph.PrepBatchSop.DefaultDilution,
                ExtractionVolumeMl = sampleVm.ExtractionVolumeMl ?? prepBatchGraph.PrepBatchSop.DefaultExtractionVolumeMl,
                SampleWeightG = sampleVm.SampleWeightG,
                PanTareG = sampleVm.PanTareG,
                GrossWetWeightG = sampleVm.GrossWetWeightG,
                Comments = sampleVm.Comments,
                SampleSlotType = "Sample",
                BatchSampleNr = sampleVm.BatchSampleNr,
                AliquotInfoRequired = true,
                SampleWeightRequired = true
            };
            prepBatchGraph.PrepBatchSamples.Add(prepBatchSample);
            ctx.PrepBatchSamples.Add(prepBatchSample);

            var assayRequest = ctx.AssayRequests
                .Single(ar => ar.Id == sampleVm.AssayRequestId);

            assayRequest.PrepBatchId = prepBatchGraph.Id;
            assayRequest.PrepBatch = prepBatchGraph;
        }
    }

    protected void UpdateBatchState(PrepBatch prepBatchGraph, PrepBatchVm activePrepBatchVm)
    {
        prepBatchGraph.PrepBatchState = activePrepBatchVm.PrepBatchState;
    }

    public class AssayRequestReplicates
    {
        public int AssayRequestId { get; set; }
        public string SampleReplicateName { get; set; }
    }
}
