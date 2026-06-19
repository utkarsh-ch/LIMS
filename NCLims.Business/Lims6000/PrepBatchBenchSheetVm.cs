using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NCLims.Business.Lims6000.Analysis;
using NCLims.Data;
using NCLims.Data.Utilities;
using NCLims.Models.DTOs;
using NCLims.Models.Lims6000;
using Z.EntityFramework.Plus;

namespace NCLims.Business.Lims6000;

public class PrepBatchBenchSheetVm
{
    public int PrepLogSopId { get; set; }
    public int PrepBatchSopId { get; set; }
    public int PrepBatchId { get; set; }
    public int LabId { get; set; }
    public int? ReagentPrepLogBatchId { get; set; }
    public string NCTLId { get; set; }
    public DateTime? ExpiresOn { get; set; }
    public int PreparedReagentLabAssetId { get; set; }
    [Required][StringLength(150)] public string Name { get; set; }
    [Required][StringLength(50)] public string Sop { get; set; }
    [Required][StringLength(10)] public string Version { get; set; }
    public string FullName { get; set; }
    public string LabBatchId { get; set; }
    public DateTime? CreatedOn { get; set; }

    #region Remove - Used for Validation discovery
    [Required]
    public LabAssetBatchObjectVm MeOHLot => BatchObjects.OfType<LabAssetBatchObjectVm>().Single(x => x.Name == "MeOH Lot");

    [Required]
    [MinLength(4)]
    public string Fred = "Fred";

    #endregion

    public int BatchObjectMaxNumberOfColumns =>
        BatchObjects != null && BatchObjects.OfType<SingleValueBatchObjectVm>().Any()
            ? BatchObjects.OfType<SingleValueBatchObjectVm>().Max(bo => bo.Column)
            : 0;

    public int BatchObjectMaxNumberOfRows =>
        BatchObjects != null && BatchObjects.OfType<SingleValueBatchObjectVm>().Any()
            ? BatchObjects.OfType<SingleValueBatchObjectVm>().Max(bo => bo.Row)
            : 0;

    public int? MaxSamplesPerBatch { get; set; }
    public double? DefaultDilution { get; set; }
    public double? DefaultExtractionVolumeMl { get; set; }
    public double? DefaultInjectionVolumnUl { get; set; }
    public double? MaxWeightG { get; set; }
    public double? MinWeightG { get; set; }
    public PrepBatchState PrepBatchState { get; set; }
    public string PrepBatchStateDescription => PrepBatchState.GetDescription();

    public double? NominalWeightG
    {
        get
        {
            if (MaxWeightG is null || MinWeightG is null) return null;
            return (MaxWeightG + MinWeightG) / 2;
        }
    }

    public double? WeightToleranceG
    {
        get
        {
            if (MaxWeightG is null || MinWeightG is null) return null;
            return (MaxWeightG - MinWeightG) / 2;
        }
    }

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

    //[ValidateComplexType]
    public IList<TableColumnBatchObjectVm> TableColumnBatchObjects =>
        BatchObjects
            .OfType<TableColumnBatchObjectVm>()
            .ToList();

    [ValidateComplexType]
    public IList<PrepBatchBenchSheetSampleVm> PrepBatchSamples { get; set; }
    public IList<BenchSheetProcedureVm> BenchSheetSopProcedures { get; set; }
    public string AnalystNotes { get; set; }
    public IList<BatchObjectVm> BatchObjects { get; set; }

    public static async Task<PrepBatchBenchSheetVm> FetchBatchBenchSheetVms(
        int prepBatchId, NCLimsContext ctx,
        ISelectorService selectorService,
        IMoistureContentService moistureContentService)
    {
        try
        {
            var benchSheetVmFuture = ctx.PrepBatches.AsNoTracking()
           .Where(pb => pb.Id == prepBatchId)
           .Select(pb => new PrepBatchBenchSheetVm
           {
               PrepBatchId = pb.Id,
               DefaultExtractionVolumeMl = pb.PrepBatchSop.DefaultExtractionVolumeMl,
               DefaultDilution = pb.PrepBatchSop.DefaultDilution,
               FullName = pb.PrepBatchSop.FullName,
               LabBatchId = pb.LabBatchId,
               LabId = pb.PrepBatchSop.LabId,
               MaxSamplesPerBatch = pb.PrepBatchSop.MaxSamplesPerBatch,
               MaxWeightG = pb.PrepBatchSop.MaxWeightG,
               MinWeightG = pb.PrepBatchSop.MinWeightG,
               Name = pb.PrepBatchSop.Name,
               PrepBatchSopId = pb.PrepBatchSopId,
               PrepBatchState = pb.PrepBatchState.Value,
               Sop = pb.PrepBatchSop.Sop,
               Version = pb.PrepBatchSop.Version,
               AnalystNotes = pb.AnalystNotes,
               CreatedOn = pb.CreatedOn,
               BenchSheetSopProcedures = pb.PrepBatchSop.SopProcedures.Select(sopp => new BenchSheetProcedureVm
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
           }).Future();

            var batchObjectsFuture = ctx.BatchObjects
                .Include(bo => bo.SopField.BatchSop)
                .Where(bo => bo.BatchId == prepBatchId)
                .Future();

            var batchManifestSamplesFuture = ctx.PrepBatchManifestSamples.AsNoTracking()
                .Where(bs => bs.PrepBatchId == prepBatchId)
                .Select(bs => new
                {
                    Id = bs.Id,
                    Sample = (PrepBatchSample)bs,
                    ManifestPackageNr = bs.AssayRequest.SampleAssay.Sample.MetrcPackageNr,
                    SampleType = bs.AssayRequest.ManifestSampleType.Name,
                    ItemCategory = bs.AssayRequest.SampleAssay.Sample.ItemCategory.Name,
                })

                .Future();

            var batchControlSamplesFuture = ctx.PrepBatchControlSamples.AsNoTracking()
                .Where(bs => bs.PrepBatchId == prepBatchId)
                .Select(bs => new
                {
                    Id = bs.Id,
                    Sample = (PrepBatchSample)bs,
                    ManifestPackageNr = (string)null,
                    SampleType = bs.PrepBatchSopControlSample.ControlSampleSpecification.Description,
                    ItemCategory = "NA",
                })
                .Future();

            var batchDupControlSamplesFuture = ctx.PrepBatchDupControlSamples.AsNoTracking()
                .Where(bs => bs.PrepBatchId == prepBatchId)
                .Select(bs => new
                {
                    Id = bs.Id,
                    Sample = (PrepBatchSample)bs,
                    ManifestPackageNr = string.Empty,
                    SampleType = bs.PrepBatchSopControlSample.ControlSampleSpecification.Description,
                    ItemCategory = "NA",
                })
                .Future();

            var benchSheetVm = (await benchSheetVmFuture.ToListAsync()).FirstOrDefault();
            var batchObjects = await batchObjectsFuture.ToListAsync();
            var batchManifestSamples = await batchManifestSamplesFuture.ToListAsync();
            var batchControlSamples = await batchControlSamplesFuture.ToListAsync();
            var batchDupControlSamples = await batchDupControlSamplesFuture.ToListAsync(); ;

            var tableColumnSopFields = (await ctx.SopFields
                    .Where(f => f.BatchSopId == benchSheetVm.PrepBatchSopId)
                    .ToListAsync())
                .OfType<TableColumnSopField>()
                .ToList();

            var dupControlSampleIds = batchDupControlSamples.Select(cs => cs.Id).ToList();

            // Remove the extra Dup control samples from the batch control samples.
            batchControlSamples = batchControlSamples.Where(bcs => !dupControlSampleIds.Contains(bcs.Id)).ToList();

            var allSamples = batchManifestSamples
                .Concat(batchControlSamples)
                .Concat(batchDupControlSamples)
                .OrderBy(s => s.Sample.BatchPosition)
                .ToList();

            if (benchSheetVm is null) return null;

            var batchObjectVms = batchObjects
                .Select(bo => bo.CreateBatchFieldVm())
                .ToList();

            // Populate computed/derived text fields with actual values
            foreach (var bovm in batchObjectVms.OfType<TextBatchObjectVm>())
            {
                switch (bovm.Name?.ToLower())
                {
                    case "prepbatchid":
                        bovm.TextValue = benchSheetVm.PrepBatchId.ToString();
                        break;
                    case "labbatchid":
                        bovm.TextValue = benchSheetVm.LabBatchId;
                        break;
                    case "sopname":
                        bovm.TextValue = benchSheetVm.Sop;
                        break;
                    case "version":
                        bovm.TextValue = benchSheetVm.Version;
                        break;
                }
            }

            var tableColumnBatchObjectVms = tableColumnSopFields
                .Select(sopf => sopf.CreateBatchObjectVm())
                .OrderBy(sopvm => sopvm.Column)
                .ToList();

            batchObjectVms.AddRange(tableColumnBatchObjectVms);

            var allSamplesVm = allSamples
                .Select(bo =>
                    PrepBatchBenchSheetSampleVm.Create(
                        bo.Sample,
                        bo.ManifestPackageNr,
                        bo.SampleType,
                        bo.ItemCategory,
                        moistureContentService))
                .OrderBy(vm => vm.BatchPosition)
                .ToList();

            benchSheetVm.PrepBatchSamples = allSamplesVm;

            foreach (var bovm in batchObjectVms.OfType<UserBatchObjectVm>())
            {
                // Use role and permission from UserSopField if available
                if (!string.IsNullOrEmpty(bovm.Role) || !string.IsNullOrEmpty(bovm.Permission))
                {
                    bovm.Selector = await selectorService.UsersByRoleAndPermissionSelector(bovm.Role, bovm.Permission, benchSheetVm.LabId, true, false);
                }
                else
                {
                    // Fallback to all users in lab if no role or permission specified
                    bovm.Selector = await selectorService.UsersSelector(benchSheetVm.LabId, true, false);
                }
            }

            var today = DateTime.Today;
            foreach (var bovm in batchObjectVms.OfType<LabAssetBatchObjectVm>())
            {
                bovm.Selector = await selectorService.LabAssetsSelector(bovm.SelectionTypeId, today, true, false);
            }

            foreach (var bovm in batchObjectVms.OfType<SopEnumSelectionBatchObjectVm>())
            {
                bovm.Selector = await selectorService.SopEnumSelector(benchSheetVm.PrepBatchSopId, bovm.Name, true, false);
            }

            foreach (var bovm in batchObjectVms.OfType<InstrumentBatchObjectVm>())
            {
                bovm.Selector =
                    await selectorService.InstrumentsSelector(bovm.SelectionTypeId, today, true, false);
            }
            benchSheetVm.BatchObjects = batchObjectVms;
            return benchSheetVm;

        }
        catch (Exception ex)
        {

            throw;
        }
    }

    public static async Task<PrepBatchBenchSheetVm> FetchReagentPrepLogVm(
        NCLimsContext ctx,
        int ReagentPrepLogBatchId,
        ISelectorService selectorService)
    {
        try
        {
            var prepLogVm = await ctx.ReagentPrepLogBatches
                .Where(pb => pb.Id == ReagentPrepLogBatchId)
                .Select(pb => new PrepBatchBenchSheetVm
                {
                    Name = pb.ReagentPrepLogBatchSop.Name,
                    FullName = pb.ReagentPrepLogBatchSop.FullName,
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
                // Use role and permission from UserSopField if available
                if (!string.IsNullOrEmpty(bovm.Role) || !string.IsNullOrEmpty(bovm.Permission))
                {
                    bovm.Selector = await selectorService.UsersByRoleAndPermissionSelector(bovm.Role, bovm.Permission, prepLogVm.LabId, true, false);
                }
                else
                {
                    // Fallback to all users in lab if no role or permission specified
                    bovm.Selector = await selectorService.UsersSelector(prepLogVm.LabId, true, false);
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

public class BatchObjectVmValidator : AbstractValidator<BatchObjectVm>
{
    public BatchObjectVmValidator()
    {
        var b = this;
        var a = 1;
        RuleFor(x => x)
            .Custom((obj, context) =>
            {
                var b = obj;
                switch (obj)
                {
                    case TextBatchObjectVm textBatchObjectVm:
                        {
                            var validator = new TextBatchObjectVm.TextBatchObjectVmValidator();
                            var validationResult = validator.Validate(textBatchObjectVm);
                            foreach (var error in validationResult.Errors)
                            {
                                context.AddFailure(error);
                            }

                            break;
                        }
                    case LabAssetBatchObjectVm labAssetBatchObjectVm:
                        {
                            var validator = new IdSelectionBatchObjectVm.IdSelectionBatchObjectVmValidator();
                            var validationResult = validator.Validate(labAssetBatchObjectVm);
                            foreach (var error in validationResult.Errors)
                            {
                                context.AddFailure(error);
                            }

                            break;
                        }
                    case SopEnumSelectionBatchObjectVm sopEnumSelectionBatchObjectVm:
                        {
                            var validator = new IdSelectionBatchObjectVm.IdSelectionBatchObjectVmValidator();
                            var validationResult = validator.Validate(sopEnumSelectionBatchObjectVm);
                            foreach (var error in validationResult.Errors)
                            {
                                context.AddFailure(error);
                            }

                            break;
                        }
                    case IdSelectionBatchObjectVm idSelectionBatchObjectVm:
                        {
                            var validator = new IdSelectionBatchObjectVm.IdSelectionBatchObjectVmValidator();
                            var validationResult = validator.Validate(idSelectionBatchObjectVm);
                            foreach (var error in validationResult.Errors)
                            {
                                context.AddFailure(error);
                            }

                            break;
                        }
                }
            });
    }
}
public class SopEnumSelectionBatchObjectVmValidator : AbstractValidator<SopEnumSelectionBatchObjectVm>
{
    public SopEnumSelectionBatchObjectVmValidator()
    {

    }
}

public class PrepBatchBenchSheetVmValidator : AbstractValidator<PrepBatchBenchSheetVm>
{
    public PrepBatchBenchSheetVmValidator(IEnumerable<TableColumnBatchObjectVm> tableColumnBatchObjectVm)
    {
        var a = this;

        RuleForEach(x => x.SingleValuedBatchObjects)
            .Custom((obj, context) =>
            {
                var aObj = obj;
                switch (obj)
                {
                    case TextBatchObjectVm textBatchObjectVm:
                        {
                            var validator = new TextBatchObjectVm.TextBatchObjectVmValidator();
                            var validationResult = validator.Validate(textBatchObjectVm);
                            foreach (var error in validationResult.Errors)
                            {
                                context.AddFailure(error);
                            }

                            break;
                        }
                    case LabAssetBatchObjectVm labAssetBatchObjectVm:
                        {
                            var validator = new IdSelectionBatchObjectVm.IdSelectionBatchObjectVmValidator();
                            var validationResult = validator.Validate(labAssetBatchObjectVm);
                            foreach (var error in validationResult.Errors)
                            {
                                context.AddFailure(error);
                            }

                            break;
                        }
                    case SopEnumSelectionBatchObjectVm sopEnumSelectionBatchObjectVm:
                        {
                            var validator = new IdSelectionBatchObjectVm.IdSelectionBatchObjectVmValidator();
                            var validationResult = validator.Validate(sopEnumSelectionBatchObjectVm);
                            foreach (var error in validationResult.Errors)
                            {
                                context.AddFailure(error);
                            }

                            break;
                        }
                    case IdSelectionBatchObjectVm idSelectionBatchObjectVm:
                        {
                            var validator = new IdSelectionBatchObjectVm.IdSelectionBatchObjectVmValidator();
                            var validationResult = validator.Validate(idSelectionBatchObjectVm);
                            foreach (var error in validationResult.Errors)
                            {
                                context.AddFailure(error);
                            }

                            break;
                        }
                }
            });
        //RuleFor(x => x.NCTLId)
        //   .NotEmpty().WithMessage("NCTLId is required.")
        //   .Matches("^[a-zA-Z0-9]+$").WithMessage("NCTLId must be alphanumeric.");

        //RuleFor(x => x.ExpiresOn)
        //    .NotNull().WithMessage("Expiry date is required.")
        //    .GreaterThan(DateTime.Now).WithMessage("Expiry date must be in the future.");

        //RuleForEach(x => x.SingleValuedBatchObjects)
        //    .SetValidator(new TextBatchObjectVm.TextBatchObjectVmValidator())
        //    .SetValidator(new IdSelectionBatchObjectVm.IdSelectionBatchObjectVmValidator())
        //    .OverridePropertyName(x => x.SingleValuedBatchObjects);

        //RuleForEach(x => x.PrepBatchSamples)
        //    .SetValidator(new PrepBatchBenchSheetSampleVmValidator(tableColumnBatchObjectVm))
        //    .OverridePropertyName(x => x.PrepBatchSamples);
    }
}
