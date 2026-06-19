using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Data.Utilities;
using NCLims.Models.DTOs;

namespace NCLims.Business.Lims6000.ReagentPrepLog;

public class ReagentPrepLogVm
{
    public int PrepLogSopId { get; set; }
    public int? ReagentPrepLogBatchId { get; set;}
    public string NCTLId { get; set; }
    public DateTime? ExpiresOn { get; set; }
    public int PreparedReagentLabAssetId { get; set; }
    public int LabId { get; set; }
    [Required][StringLength(150)] public string Name { get; set; }
    [Required][StringLength(50)] public string Sop { get; set; }
    [Required][StringLength(10)] public string Version { get; set; }
    public string FullName { get; set; }

    public IList<BenchSheetProcedureVm> BenchSheetSopProcedures { get; set; }
    public string AnalystNotes { get; set; }
    public IList<BatchObjectVm> BatchObjects { get; set; }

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

    public int BatchObjectMaxNumberOfColumns =>
       BatchObjects != null && BatchObjects.OfType<SingleValueBatchObjectVm>().Any()
           ? BatchObjects.OfType<SingleValueBatchObjectVm>().Max(bo => bo.Column)
           : 0;

    public int BatchObjectMaxNumberOfRows =>
        BatchObjects != null && BatchObjects.OfType<SingleValueBatchObjectVm>().Any()
            ? BatchObjects.OfType<SingleValueBatchObjectVm>().Max(bo => bo.Row)
            : 0;

    public static async Task<ReagentPrepLogVm> FetchReagentPrepLogVm(
        NCLimsContext ctx,
        int ReagentPrepLogBatchId,
        ISelectorService selectorService)
    {
        try
        {
            var prepLogVm = await ctx.ReagentPrepLogBatches
                .Where(pb => pb.Id == ReagentPrepLogBatchId)
                .Select(pb => new ReagentPrepLogVm
                {
                    Name = pb.ReagentPrepLogBatchSop.Name,
                    LabId = pb.LabId,
                    Version = pb.ReagentPrepLogBatchSop.Version,
                    AnalystNotes = pb.AnalystNotes,
                    PrepLogSopId = pb.ReagentPrepLogSopId,
                    Sop = pb.ReagentPrepLogBatchSop.Sop,
                    PreparedReagentLabAssetId = pb.PreparedReagentLabAssetId,
                    ReagentPrepLogBatchId = pb.Id,
                    BenchSheetSopProcedures = pb.ReagentPrepLogBatchSop.SopProcedures.Select(sopp => new BenchSheetProcedureVm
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
                        }).ToList()
                })
                .SingleOrDefaultAsync();

            var batchObjects = await ctx.BatchObjects.AsNoTracking()
                .Include(bo => bo.SopField.BatchSop)
                .Where(bo => bo.BatchId == ReagentPrepLogBatchId)
                .ToListAsync();

            var batchObjectVms = batchObjects
                .Select(bo => bo.CreateBatchFieldVm())
                .ToList();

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

            var today = DateTime.Today;
            foreach (var bovm in batchObjectVms.OfType<LabAssetBatchObjectVm>())
            {
                bovm.Selector = await selectorService.LabAssetsSelector(bovm.SelectionTypeId, today, true, false);
            }

            foreach (var bovm in batchObjectVms.OfType<SopEnumSelectionBatchObjectVm>())
            {
                bovm.Selector = await selectorService.SopEnumSelector(prepLogVm.PrepLogSopId, bovm.Name, true, false);
            }

            prepLogVm.BatchObjects = batchObjectVms;
            return prepLogVm;
        }
        catch (Exception ex)
        {
            throw;
        }
    }
}