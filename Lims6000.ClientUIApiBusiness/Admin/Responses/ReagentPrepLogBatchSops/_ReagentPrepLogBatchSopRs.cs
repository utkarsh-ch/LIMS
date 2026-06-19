using FluentValidation;
using Lims6000.ClientUIApiBusiness.Admin.Responses.BatchSops;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.ReagentPrepLogBatchSops;

public partial class ReagentPrepLogBatchSopRs : BatchSopRs
{
    public static async Task<List<ReagentPrepLogBatchSopRs>> FetchPrepLogBatchSopRss(IQueryable<ReagentPrepLogBatchSop> query, int labId, NCLimsContext ctx)
    {
        var ret = await query.Select(q => new ReagentPrepLogBatchSopRs
        {
            ReagentPrepLogBatchSopId = q.Id,
            BatchSopId = q.Id,
            Name = q.Name,
            Sop = q.Sop,
            Version = q.Version,
            SopGroup = q.SopGroup,
            LabId = q.LabId,
            SignificantDigits = q.SignificantDigits,
            DecimalFormatType = q.DecimalFormatType.ToString(),
            LabAssetTypeId = q.LabAssetTypeId,
            ExpiryDays = q.ExpiryDays,
            EffectiveOn = q.EffectiveOn,
            Active = q.Active,
            SopProcedures = q.SopProcedures
                .Select(p => new SopProcedureRs()
                {
                    SopProcedureId = p.Id,
                    BatchSopId = q.Id,
                    ProcedureName = p.ProcedureName,
                    Section = p.Section,
                    ProcedureItems = p.SopProcedureItems
                        .Select(pi => new SopProcedureItemRs
                        {
                            SopProcedureId = p.Id,
                            SopProcedurItemId = pi.Id,
                            IndentLevel = pi.IndentLevel,
                            ItemNumber = pi.ItemNumber,
                            Order = pi.Order,
                            Text = pi.Text
                        }).ToList(),
                }).ToList()

        }).ToListAsync();

        // Fetch SopFields separately since they need special handling
        var sopIds = ret.Select(r => r.BatchSopId).ToList();
        var sopFields = await ctx.SopFields.AsNoTracking()
            .Where(f => sopIds.Contains(f.BatchSopId))
            .ToListAsync();

        foreach (var sop in ret)
        {
            sop.SopFields = sopFields
                .Where(f => f.BatchSopId == sop.BatchSopId)
                .Select(SopFieldRs.Create)
                .ToList();
        }

        return ret;
    }

    public static ValidationResult Validate(ReagentPrepLogBatchSopRs response, List<ReagentPrepLogBatchSopRs> allResponses, int labId)
    {
        var validator = new ReagentPrepLogBatchSopRsValidator(labId);
        var validationResult = validator.Validate(response);
        
        var result = new ValidationResult
        {
            IsValid = validationResult.IsValid,
            Errors = validationResult.Errors.Select(e => new ValidationError
            {
                PropertyName = e.PropertyName,
                ErrorMessage = e.ErrorMessage
            }).ToList()
        };
        
        // Validate SOP fields
        // ReagentLabAssetSopFieldRs is specifically allowed here for tracking reagent amounts and calculating concentrations
        foreach (var sopField in response.SopFields)
        {
            var sopFieldResult = SopFieldRs.Validate(sopField);
            if (sopFieldResult.IsValid) continue;
            result.IsValid = false;
            result.Errors.AddRange(sopFieldResult.Errors);
        }
        
        // Validate SOP procedures
        foreach (var sopProcedure in response.SopProcedures)
        {
            var sopProcedureResult = SopProcedureRs.Validate(sopProcedure);
            if (sopProcedureResult.IsValid) continue;
            result.IsValid = false;
            result.Errors.AddRange(sopProcedureResult.Errors);
        }
        
        return result;
    }

    public static async Task UpsertFromResponses(List<ReagentPrepLogBatchSopRs> responses, List<ReagentPrepLogBatchSop> existingModels, NCLimsContext ctx)
    {
        foreach (var response in responses)
        {
            await UpsertFromResponse(response, existingModels, ctx);
        }
    }

    public static async Task<ReagentPrepLogBatchSop> UpsertFromResponse(ReagentPrepLogBatchSopRs response, List<ReagentPrepLogBatchSop> existingModels, NCLimsContext ctx)
    {
        ReagentPrepLogBatchSop model;
        
        if (response.ReagentPrepLogBatchSopId <= 0)
        {
            // New record
            model = new ReagentPrepLogBatchSop();
            ctx.ReagentPrepLogBatchSops.Add(model);
        }
        else
        {
            // Existing record
            model = existingModels.SingleOrDefault(m => m.Id == response.ReagentPrepLogBatchSopId);
            if (model == null)
                throw new KeyNotFoundException($"ReagentPrepLogBatchSop with ID {response.ReagentPrepLogBatchSopId} not found");
        }

        // Update properties
        model.Name = response.Name;
        model.Sop = response.Sop;
        model.Version = response.Version;
        model.SopGroup = response.SopGroup;
        model.LabId = response.LabId;
        model.SignificantDigits = response.SignificantDigits ?? 2;
        model.DecimalFormatType = Enum.Parse<DecimalFormatType>(response.DecimalFormatType!);
        model.LabAssetTypeId = response.LabAssetTypeId ?? 0;
        model.ExpiryDays = response.ExpiryDays ?? 0;
        model.EffectiveOn = response.EffectiveOn ?? DateTime.Now;
        model.Active = response.Active;

        // Handle SopFields
        if (response.SopFields != null)
        {
            // This would require additional logic to handle SopField upserts
            // For now, we'll leave this for separate implementation
        }

        // Handle SopProcedures
        if (response.SopProcedures != null)
        {
            // This would require additional logic to handle SopProcedure upserts
            // For now, we'll leave this for separate implementation
        }

        return model;
    }
}

public class ReagentPrepLogBatchSopRsValidator : AbstractValidator<ReagentPrepLogBatchSopRs>
{
    public ReagentPrepLogBatchSopRsValidator()
    {
    }

    public ReagentPrepLogBatchSopRsValidator(int labId)
    {
        RuleFor(x => x.LabAssetTypeId)
            .NotNull().WithMessage($"LabAssetTypeId cannot be null.")
            .GreaterThan(0).WithMessage("LabAssetTypeId must be greater than zero.");

        RuleFor(x => x.ExpiryDays)
            .NotNull().WithMessage($"ExpiryDays cannot be null.")
            .GreaterThan(0).WithMessage("ExpiryDays must be greater than zero.");

        RuleFor(x => x.EffectiveOn)
            .NotNull().WithMessage($"EffectiveOn cannot be null.")
            .GreaterThan(DateTime.MinValue).WithMessage("EffectiveOn must be greater than the dawn of time.");
    }
}
