using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NCLims.Business.Lims6000.LabAssets;
using NCLims.Data;
using NCLims.Models.DTOs;
using NCLims.Models.Lims6000;

namespace NCLims.Business.Lims6000.ReagentPrepLog;

public class ReagentPrepLogService(
    INCLimsContextFactory ctxFactory,
    ISelectorService selectorService,
    IUserDetailService userDetailService,
    ILabCounterService labCounterService,
    ILabAssetsService _labAssetService) : BatchService(_labAssetService)
{
    public Guid? TestTag { get; set; } = null;
    public async Task<PrepBatchBenchSheetVm> CreateOrGetReagentPrepLogBenchSheet(PreparedReagentLabAssetVm preparedReagentLabAsset)
    {
        await using var ctx = ctxFactory.Create;
        var batch = await CreateOrFetchReagentPrepLogBatch(preparedReagentLabAsset.Id, ctx);
        var benchSheet = await GetReagentPrepLogBenchSheet(batch.Id);
        benchSheet.NCTLId = preparedReagentLabAsset.NCTLId;
        benchSheet.ExpiresOn = preparedReagentLabAsset.ExpiresOn;
        return benchSheet;
    }

    public async Task<PrepBatchBenchSheetVm> GetReagentPrepLogBenchSheet(int prepLogBatchId)
    {
        await using var ctx = ctxFactory.Create;

        var prepLogVm = await PrepBatchBenchSheetVm.FetchReagentPrepLogVm(ctx, prepLogBatchId, selectorService);

        var batchObjectVms = prepLogVm.SingleValuedBatchObjects;

        var today = DateTime.Today;

        foreach (var bovm in batchObjectVms.OfType<UserBatchObjectVm>())
        {
            if (!string.IsNullOrEmpty(bovm.Role) || !string.IsNullOrEmpty(bovm.Permission))
            {
                bovm.Selector = await selectorService.UsersByRoleAndPermissionSelector(bovm.Role, bovm.Permission, prepLogVm.LabId, true, false);
            }
            else
            {
                bovm.Selector = await selectorService.UsersByRoleSelector(bovm.SelectionTypeId, prepLogVm.LabId, true, false);
            }
        }

        foreach (var bovm in batchObjectVms.OfType<LabAssetBatchObjectVm>())
        {
            bovm.Selector = await selectorService.LabAssetsSelector(bovm.SelectionTypeId, today, true, false);
        }

        foreach (var bovm in batchObjectVms.OfType<SopEnumSelectionBatchObjectVm>())
        {
            bovm.Selector = await selectorService.SopEnumSelector(prepLogVm.PrepLogSopId, bovm.Name, true, false);
        }

        return prepLogVm;
    }

    public async Task<ReagentPrepLogBatch> UpsertReagentPrepLog(PrepBatchBenchSheetVm vm)
    {
        await using var ctx = ctxFactory.Create;
        var ReagentPrepLogBatchGraph = (vm.ReagentPrepLogBatchId is null)
                ? await CreateNewReagentPrepLogBatchGraph(vm, ctx)
                : await FetchReagentPrepLogBatch(vm.ReagentPrepLogBatchId.Value, ctx);

        if (ReagentPrepLogBatchGraph == null)
            throw new InvalidOperationException($"Cannot fetch PrepBatch of Id {vm.ReagentPrepLogBatchId}");
        CreateBatchObjects(ReagentPrepLogBatchGraph, vm);

        if (vm.ReagentPrepLogBatchId is not null)
        {
            BatchObject.UpdateWritableSingleValueBatchObjects(
               vm.SingleValuedBatchObjects,
               ReagentPrepLogBatchGraph.BatchObjects.OfType<SingleValueBatchObject>());
        }
        else
        {
            BatchObject.CreateWritableSingleValueBatchObjects(
               vm.SingleValuedBatchObjects,
               ReagentPrepLogBatchGraph.BatchObjects.OfType<SingleValueBatchObject>());
        }

        UpdateReagentPrepLogBatch(vm, ReagentPrepLogBatchGraph);
        await ctx.SaveChangesAsync();
        return ReagentPrepLogBatchGraph;
    }

    private void CreateBatchObjects(ReagentPrepLogBatch reagentPrepBatchGraph, PrepBatchBenchSheetVm vm)
    {
        ArgumentNullException.ThrowIfNull(reagentPrepBatchGraph);
        ArgumentNullException.ThrowIfNull(vm);

        if (reagentPrepBatchGraph.BatchObjects.Any()) return;

        reagentPrepBatchGraph.BatchObjects = reagentPrepBatchGraph.ReagentPrepLogBatchSop.SopFields
            .OfType<SingleValueSopField>()
            .Select(sopf => sopf.CreateBatchObject()).ToList();
        PopulateStandardBatchObjects(reagentPrepBatchGraph, _labAssetService);
    }

    public async Task<ReagentPrepLogBatch> CreateNewReagentPrepLogBatchGraph(PrepBatchBenchSheetVm reagentPrepLogVm,
        NCLimsContext ctx)
    {
        try
        {
            if (ctx == null) throw new ArgumentNullException(nameof(ctx));
            var prepBatchSopGraph = await FetchReagentPrepLogBatchSopGraph(reagentPrepLogVm.PrepLogSopId, ctx);
            if (prepBatchSopGraph == null)
                throw new ArgumentOutOfRangeException($"No prepBatchSop found for id {reagentPrepLogVm.PrepLogSopId}");

            var labId = userDetailService.Lab.Id;
            var labBatchNr =
                labCounterService.IncrementAndReturnNewValue(labId, LabCounterService.LabCounters.PrepBatchNr, 1);
            var userId = userDetailService.User.Id;
            var startedOn = DateTime.Now;

            var reagentPrepLogBatch = new ReagentPrepLogBatch
            {
                ReagentPrepLogBatchSop = prepBatchSopGraph,
                ReagentPrepLogSopId = reagentPrepLogVm.PrepLogSopId,
                StartedOn = startedOn,
                ApplicationUserId = userId,
                LabBatchId = $"PR{labBatchNr}",
                LabId = labId,
                //PrepBatchState = PrepBatchState.InProcess,
                TestTag = TestTag,
                PreparedReagentLabAssetId = reagentPrepLogVm.PreparedReagentLabAssetId,
                AnalystNotes = reagentPrepLogVm.AnalystNotes
            };

            ctx.Batches.Add(reagentPrepLogBatch);

            await ctx.SaveChangesAsync();

            foreach (var bo in reagentPrepLogBatch.BatchObjects)
                bo.Batch = reagentPrepLogBatch;

            return reagentPrepLogBatch;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<ReagentPrepLogBatch> CreateOrFetchReagentPrepLogBatch(int labAssetId, NCLimsContext ctx)
    {
        if (ctx == null) throw new ArgumentNullException(nameof(ctx));
        var ids = await ctx.PreparedReagentLabAssets
            .Where(x=>x.Id == labAssetId)
            .Select(la => new
            {
                ReagentPrepLogBatchId = la.ReagentPrepLogBatch == null
                    ? (int?)null
                    : la.ReagentPrepLogBatch.Id,
                ReagentPrepLogBatchSopId = !la.LabAssetType.ReagentPrepLogBatchSops.Any()
                    ? (int?)null
                    : la.LabAssetType.ReagentPrepLogBatchSops.OrderBy(log => log.EffectiveOn).Select(log => log.Id).Last()

            })
            .SingleOrDefaultAsync();

        if (ids.ReagentPrepLogBatchId is not null)
            return await FetchReagentPrepLogBatch(ids.ReagentPrepLogBatchId.Value, ctx);

        if (ids.ReagentPrepLogBatchSopId is null)
            throw new InvalidOperationException("Asset Type has no Standards Preparation Log Sop");

        var prepLogBatchSop = await FetchReagentPrepLogBatchSopGraph(ids.ReagentPrepLogBatchSopId.Value, ctx);

        var prepLogBatch = new ReagentPrepLogBatch
        {
            ReagentPrepLogBatchSop = prepLogBatchSop,
            LabId = prepLogBatchSop.LabId,
            ApplicationUserId = userDetailService.User.Id,
            PreparedReagentLabAssetId = labAssetId
        };

        ctx.Batches.Add(prepLogBatch);

        var batchObjects = prepLogBatchSop.SopFields.OfType<SingleValueSopField>()
            .Select(sopf => sopf.CreateBatchObject())
            .ToList();

        foreach (var bo in batchObjects)
            bo.Batch = prepLogBatch;

        prepLogBatch.BatchObjects = batchObjects;

        await ctx.SaveChangesAsync();

        return prepLogBatch;
    }

    private void UpdateReagentPrepLogBatch(PrepBatchBenchSheetVm vm, ReagentPrepLogBatch ReagentPrepLogBatch)
    {
        ReagentPrepLogBatch.AnalystNotes = vm.AnalystNotes;
        ReagentPrepLogBatch.PreparedReagentLabAssetId = vm.PreparedReagentLabAssetId;
    }

    public async Task<ReagentPrepLogBatch> FetchReagentPrepLogBatch(int prepLogBatchId, NCLimsContext ctx)
    {
        var prepLogBatch = await ctx.ReagentPrepLogBatches
            .Include(pb => pb.BatchObjects)
            .Where(pb => pb.Id == prepLogBatchId)
            .FirstOrDefaultAsync();

        // Returning graph will marry the prepLogGraphBatchGraph in the context.
        await FetchReagentPrepLogBatchSopGraph(prepLogBatch.ReagentPrepLogSopId, ctx);
        return prepLogBatch;
    }

    public async Task<ReagentPrepLogBatchSop> FetchReagentPrepLogBatchSopGraph(int prepLogSopId, NCLimsContext ctx)
    {
        var prepLogSopGraph = await ctx.ReagentPrepLogBatchSops
            .Include(pbsop => pbsop.SopFields)
            .Where(pbsop => pbsop.Id == prepLogSopId)
            .SingleOrDefaultAsync();

        var labAssetTypeFieldIds = prepLogSopGraph.SopFields.OfType<LabAssetSopField>()
            .Select(f => f.LabAssetTypeId).ToList();

        // These will marry up with the lab asset type fields in the EF context.
        var labAssetGraphs = await ctx.LabAssetTypes
            .Include(lat => lat.LabAssets)
            .Where(lat => labAssetTypeFieldIds.Contains(lat.Id))
            .ToListAsync();

        return prepLogSopGraph;
    }

    public async Task<PrepBatchBenchSheetVm> CreateReagentPrepLogBatchVm(int labAssetTypeId)
    {
        await using var ctx = ctxFactory.Create;
        var sop = await ctx.ReagentPrepLogBatchSops.AsNoTracking()
            .Include(s => s.SopFields)
            .Include(lat => lat.LabAssetType)
            .Include(s => s.SopProcedures)
            .ThenInclude(sopProcedure => sopProcedure.SopProcedureItems)
            .Where(s => s.LabAssetTypeId == labAssetTypeId)
            .SingleOrDefaultAsync();

        if (sop is null) throw new Exception("Sop is null");

        var reagentPrepLogVm = new PrepBatchBenchSheetVm()
        {
            PrepLogSopId = sop.Id,
            LabId = sop.LabId,
            Name = sop.Name,
            FullName = sop.FullName,
            Sop = sop.Sop,
            Version = sop.Version,
            ExpiresOn = DateTime.UtcNow.AddDays(sop.ExpiryDays)
        };

        var batchObjects = sop.SopFields.OfType<SingleValueSopField>()
            .Select(sf => sf.CreateBatchObject())
            .ToList();

        var batchObjectVms = batchObjects.Select(bo => bo.CreateBatchFieldVm()).ToList();

        foreach (var bovm in batchObjectVms.OfType<UserBatchObjectVm>())
        {
            if (!string.IsNullOrEmpty(bovm.Role) || !string.IsNullOrEmpty(bovm.Permission))
            {
                bovm.Selector = await selectorService.UsersByRoleAndPermissionSelector(bovm.Role, bovm.Permission, reagentPrepLogVm.LabId, true, false);
            }
            else
            {
                bovm.Selector = await selectorService.UsersByRoleSelector(bovm.SelectionTypeId, reagentPrepLogVm.LabId, true, false);
            }
        }

        foreach (var bovm in batchObjectVms.OfType<LabAssetBatchObjectVm>())
        {
            bovm.Selector = await selectorService.LabAssetsSelector(bovm.SelectionTypeId, DateTime.Today, true, false);
        }

        foreach (var bovm in batchObjectVms.OfType<SopEnumSelectionBatchObjectVm>())
        {
            bovm.Selector = await selectorService.SopEnumSelector(reagentPrepLogVm.PrepLogSopId, bovm.Name, true, false);
        }

        reagentPrepLogVm.BatchObjects = batchObjectVms;

        var procedureVms = sop.SopProcedures.Select(sp => new BenchSheetProcedureVm
        {
            Section = sp.Section,
            ProcedureName = sp.ProcedureName,
            Items = sp.SopProcedureItems.Select(si => new BenchSheetProcedureItemVm
            {
                Order = si.Order,
                Text = si.Text,
                IndentLevel = si.IndentLevel,
                ItemNumber = si.ItemNumber
            }).ToList()
        }).ToList();

        reagentPrepLogVm.BenchSheetSopProcedures = procedureVms;

        return reagentPrepLogVm;
    }
}