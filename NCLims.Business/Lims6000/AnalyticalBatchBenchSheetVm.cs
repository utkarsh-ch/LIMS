using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NCLims.Business.Lims6000.Analysis;
using NCLims.Data;
using NCLims.Data.Utilities;
using NCLims.Models.DTOs;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;
using Z.EntityFramework.Plus;

namespace NCLims.Business.Lims6000;

public class AnalyticalBatchBenchSheetVm
{
    public int AnalyticalBatchSopId { get; set; }
    public int AnalyticalBatchId { get; set; }
    public string Name { get; set; }
    public string Sop { get; set; }
    public string Version { get; set; }
    public string FullName { get; set; }
    public string LabBatchId { get; set; }
    public int LabId { get; set; }
    public int? MaxSamplesPerBatch { get; set; }
    public AnalyticalBatchState AnalyticalBatchState { get; set; }
    public string AnalyticalBatchStateDescription => AnalyticalBatchState.GetDescription();
    public string AnalystNotes { get; set; }
    public IList<string> PrepBatchNrs { get; set; }
    public IList<AnalyticalBatchPrepBatchVm>AnalyticalBatchPrepBatchVms { get; set; }
    public IList<BatchObjectVm> BatchObjects { get; set; }
    public IList<BenchSheetProcedureVm> BenchSheetProcedures { get; set; }
    public IList<AnalyticalBatchSampleVm> AnalyticalBatchSamples { get; set; }
    public IList<SopField>  SopFields { get; set; }
    public int BatchObjectMaxNumberOfColumns =>
        BatchObjects != null && BatchObjects.OfType<SingleValueBatchObjectVm>().Any()
            ? BatchObjects.OfType<SingleValueBatchObjectVm>().Max(bo => bo.Column)
            : 0;

    public int BatchObjectMaxNumberOfRows =>
        BatchObjects != null && BatchObjects.OfType<SingleValueBatchObjectVm>().Any()
            ? BatchObjects.OfType<SingleValueBatchObjectVm>().Max(bo => bo.Row)
            : 0;

    [ValidateComplexType]
    public IList<SingleValueBatchObjectVm> SingleValuedBatchObjects
    {
        get
        {
            return BatchObjects
                .OfType<SingleValueBatchObjectVm>()
                .OrderBy(bo => bo.Row)
                .ThenBy(bo => bo.Column)
                .ToList();
        }
    }

    //[ValidateComplexType]1
    public IList<TableColumnBatchObjectVm> TableColumnBatchObjects { get; set; } = new List<TableColumnBatchObjectVm>(); 
    

    public static async Task<AnalyticalBatchBenchSheetVm> FetchBenchSheetVms(
        int anBatchId, 
        NCLimsContext ctx,
        ISelectorService selectorService,
        IMoistureContentService moistureContentService)
    {
        try
        { 
            var benchsheetVmFuture = ctx.AnalyticalBatches
         .Where(ab => ab.Id == anBatchId)
         .Select(ab => new AnalyticalBatchBenchSheetVm
         {
             AnalyticalBatchSopId = ab.AnalyticalBatchSopId,
             AnalyticalBatchId = ab.Id,
             Name = ab.AnalyticalBatchSop.Name,
             FullName = $"{ab.AnalyticalBatchSop.Name} | Sop-{ab.AnalyticalBatchSop.Sop}",
             Sop = ab.AnalyticalBatchSop.Sop,
             Version = ab.AnalyticalBatchSop.Version,
             LabBatchId = ab.LabBatchId,
             LabId = ab.LabId,
             MaxSamplesPerBatch = 0,
             AnalyticalBatchState = ab.AnalyticalBatchState ?? AnalyticalBatchState.Ready,
             AnalystNotes = ab.AnalystNotes,
             PrepBatchNrs = ab.PrepBatches.Select(pb => pb.LabBatchId).ToList(),
             AnalyticalBatchPrepBatchVms = ab.PrepBatches.Select(pb => new AnalyticalBatchPrepBatchVm
             {
                 AnalyticalBatchId = pb.AnalyticalBatchId,
                 AnalyticalBatchSopId = pb.AnalyticalBatch.AnalyticalBatchSopId,
                 ContainsRush = pb.PrepBatchSamples.OfType<PrepBatchManifestSample>().Any(s => s.AssayRequest.Rush),
                 LabBatchNr = pb.LabBatchId,
                 PrepBatchId = pb.Id,
                 PrepBatchState = (PrepBatchState)pb.PrepBatchState,
                 PrepBatchSopId = pb.PrepBatchSopId,
                 ManifestSampleCount = pb.PrepBatchSamples.OfType<PrepBatchManifestSample>().Count(),
                 PreparedOn = pb.StartedOn,
                 PreparedBy = pb.StartedBy.FirstName + " " + pb.StartedBy.LastName,
                 ControlSampleCount = pb.PrepBatchSamples.OfType<PrepBatchControlSample>().Count(),
                 MinimumNeededBy = pb.PrepBatchSamples.OfType<PrepBatchManifestSample>().Min(x => x.AssayRequest.NeededBy),
             }).ToList(),
             BenchSheetProcedures = ab.AnalyticalBatchSop.SopProcedures.Select(sopp => new BenchSheetProcedureVm
             {
                 Section = sopp.Section,
                 ProcedureName = sopp.ProcedureName,
                 Items = sopp.SopProcedureItems.Select(soppi => new BenchSheetProcedureItemVm
                 {
                     Order = soppi.Order,
                     Text = soppi.Text,
                     IndentLevel = soppi.IndentLevel,
                     ItemNumber = soppi.ItemNumber
                 }).ToList()
             }).ToList(),
             SopFields = ab.AnalyticalBatchSop.SopFields.ToList()
         }).Future();

            var batchObjectsFuture = ctx.BatchObjects
                .Where(bo => bo.BatchId == anBatchId)
                .Include(bo => bo.SopField)
                .Future();

            var prepBatchSamplesFuture = ctx.AnalyticalBatchPrepManifestSamples
                .Where(abs => abs.AnalyticalBatchId == anBatchId)
                .Select(abs => new AnalyticalBatchSampleVm
                {
                    AnalyticalBatchId = anBatchId,
                    AnalyticalBatchSampleId = abs.Id,
                    BaseSampleNr = abs.PrepBatchSample.BatchSampleNr,
                    RepNumber = abs.PrepBatchSample.RepNumber,
                    SampleType = abs.PrepBatchSample.SampleSlotType,
                    Comments = abs.PrepBatchSample.Comments,
                    Order = abs.SampleOrder,
                    PanTareG = abs.PrepBatchSample.PanTareG,
                    GrossWetWeightG = abs.PrepBatchSample.GrossWetWeightG,
                    GrossDryWeightG = abs.GrossDryWeightG,
                    IsPrepBatchSample = true,
                    DecimalFormatType = abs.AnalyticalBatch.AnalyticalBatchSop.DecimalFormatType,
                    SignificantDigits = abs.AnalyticalBatch.AnalyticalBatchSop.SignificantDigits,
                }).Future();

            var analyticalControlSamplesFuture = ctx.AnalyticalBatchControlSamples
                .Where(abs => abs.AnalyticalBatchId == anBatchId)
                .Select(abs => new AnalyticalBatchSampleVm
                {
                    AnalyticalBatchId = anBatchId,
                    AnalyticalBatchSampleId = abs.AnalyticalBatchId,
                    ControlSampleSpecification = abs.AnalyticalBatchSopControlSample.ControlSampleSpecification,
                    BaseSampleNr = abs.AnalyticalBatch.LabBatchId,
                    RepNumber = abs.RepNumber,
                    SampleType = abs.AnalyticalBatchSopControlSample.ControlSampleSpecification.Description,
                    Order = abs.SampleOrder
                }).Future();

            var benchSheetVm = benchsheetVmFuture.SingleOrDefault();
            var batchObjects = batchObjectsFuture.ToList();
            var prepBatchSamples = prepBatchSamplesFuture.ToList();
            prepBatchSamples.ForEach(pbs => pbs.MoistureContentService = moistureContentService);
            var analyticalControlSamples = analyticalControlSamplesFuture.ToList();

            var allSamples = analyticalControlSamples.Concat(prepBatchSamples)
                .OrderBy(s => s.Order)
                .ToList();

            benchSheetVm.AnalyticalBatchSamples = allSamples;
            benchSheetVm.BatchObjects = batchObjects.Select(bo => bo.CreateBatchFieldVm()).ToList();

            benchSheetVm.TableColumnBatchObjects = benchSheetVm.SopFields
                .OfType<TableColumnSopField>().Select(tsf => tsf.CreateBatchObjectVm()).ToList();

            foreach (var bovm in benchSheetVm.BatchObjects.OfType<UserBatchObjectVm>())
            {
                if (!string.IsNullOrEmpty(bovm.Role) || !string.IsNullOrEmpty(bovm.Permission))
                {
                    bovm.Selector = await selectorService.UsersByRoleAndPermissionSelector(bovm.Role, bovm.Permission, benchSheetVm.LabId, true, false);
                }
                else
                {
                    bovm.Selector = await selectorService.UsersByRoleSelector(bovm.SelectionTypeId, benchSheetVm.LabId, true, false);
                }
            }

            var today = DateTime.Today;
            foreach (var bovm in benchSheetVm.BatchObjects.OfType<LabAssetBatchObjectVm>())
            {
                bovm.Selector = await selectorService.LabAssetsSelector(bovm.SelectionTypeId, today, true, false);
            }

            foreach (var bovm in benchSheetVm.BatchObjects.OfType<SopEnumSelectionBatchObjectVm>())
            {
                bovm.Selector = await selectorService.SopEnumSelector(benchSheetVm.AnalyticalBatchSopId, bovm.Name, true, false);
            }

            foreach (var prepBatchVm in benchSheetVm.AnalyticalBatchPrepBatchVms
                         .OrderBy(b => b.PrepBatchId)
                         .Select((pb, i) => new { i, pb }))
                prepBatchVm.pb.BatchPosition = prepBatchVm.i + 1;

            return benchSheetVm;

        }
        catch ( Exception ex)
        {

            throw;
        }
    }
}