using FluentValidation;
using Lims6000.ClientUIApiBusiness.Admin.Responses.BatchSops;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.PrepBatchSops;

public partial class PrepBatchSopControlSampleRs
{

    public void Map(PrepBatchSopControlSample pbsop)
    {
        PrepBatchSopControlSampleId = pbsop.Id;
        SopBatchPositionType = pbsop.SopBatchPositionType.ToString();
        ControlSampleOrder = pbsop.ControlSampleOrder;
        HistoricalDays = pbsop.HistoricalDays;
        QCFactor1 = pbsop.QCFactor1;
        QCFactor2 = pbsop.QCFactor2;
        QCTargetRangeHigh = pbsop.QCTargetRangeHigh;
        QCTargetRangeLow = pbsop.QCTargetRangeLow;
        ControlSampleSpecification = pbsop.ControlSampleSpecificationId;
        
        // Map the control sample analyte specifications
        ControlSampleAnalyteSpecificationRss = pbsop.ControlSampleAnalyteSopSpecifications
            .Select(spec => new PrepBatchControlSampleAnalyteSopSpecificationRs
            {
                ControlSampleAnalyteSopSpecificationId = spec.Id,
                PrepBatchSopControlSampleId = spec.PrepBatchSopControlSampleId,
                AnalyteId = spec.AnalyteId,
                ExpectedRecovery = spec.ExpectedRecovery,
                QCType = spec.QCType
            }).ToList();
    }

    public static async Task<List<PrepBatchSopControlSampleRs>> FetchPrepBatchSopControlSampleRss(
        IQueryable<PrepBatchSopControlSample> query)
    {
        var models = await query.ToListAsync();

        List<PrepBatchSopControlSampleRs> responses = [];
        foreach (var model in models)
        {
            if (model is PrepBatchSopDupControlSample dupSample)
            {
                var dupe = new PrepBatchSopDupControlSampleRs();
                dupe.Map(dupSample);
                responses.Add(dupe);
            }
            else
            {
                var response = new PrepBatchSopControlSampleRs();
                response.Map(model);
                responses.Add(response);
            }
        }
        return responses;
    }

    public static ValidationResult Validate(PrepBatchSopControlSampleRs prepBatchSopControlSampleRs)
    {
        var validator = new PrepBatchSopControlSampleRsValidator();
        var validationResult = validator.Validate(prepBatchSopControlSampleRs);

        return new ValidationResult
        {
            IsValid = validationResult.IsValid,
            Errors = validationResult.Errors.Select(e => new ValidationError
            {
                PropertyName = e.PropertyName,
                ErrorMessage = e.ErrorMessage
            }).ToList()
        };
    }

    public static async Task UpsertFromResponses(
        List<PrepBatchSopControlSampleRs> responses,
        List<PrepBatchSopControlSample> existingItems,
        PrepBatchSop prepBatchSop,
        NCLimsContext context)
    {
        if (responses == null) throw new ArgumentNullException(nameof(responses));
        if (existingItems == null) throw new ArgumentNullException(nameof(existingItems));
        if (prepBatchSop == null) throw new ArgumentNullException(nameof(prepBatchSop));
        if (context == null) throw new ArgumentNullException(nameof(context));

        // Remove items that are no longer in the response
        foreach (var existingItem in existingItems)
        {
            if (!responses.Any(r => r.PrepBatchSopControlSampleId == existingItem.Id))
            {
                prepBatchSop.PrepBatchSopControlSamples.Remove(existingItem);
                context.Remove(existingItem);
            }
        }

        // Update or add items from the response
        foreach (var response in responses)
        {
            PrepBatchSopControlSample model;

            if (response.PrepBatchSopControlSampleId <= 0)
            {
                // Determine if it's a regular or duplicate control sample
                model = response is PrepBatchSopDupControlSampleRs ? new PrepBatchSopDupControlSample() : new PrepBatchSopControlSample();
                prepBatchSop.PrepBatchSopControlSamples.Add(model);
                context.Add(model);
            }
            else
            {
                // Existing item
                model = existingItems.SingleOrDefault(e => e.Id == response.PrepBatchSopControlSampleId)
                    ?? throw new KeyNotFoundException($"PrepBatchSopControlSample with ID {response.PrepBatchSopControlSampleId} not found");
            }

            // Update properties
            model.PrepBatchSopId = prepBatchSop.Id;
            model.PrepBatchSop = prepBatchSop;
            model.SopBatchPositionType = Enum.Parse<SopBatchPositionType>(response.SopBatchPositionType!);
            model.ControlSampleOrder = response.ControlSampleOrder ?? throw new InvalidOperationException("ControlSampleOrder cannot be null");
            model.QCFactor1 = response.QCFactor1;
            model.QCFactor2 = response.QCFactor2;
            model.QCTargetRangeLow = response.QCTargetRangeLow;
            model.QCTargetRangeHigh = response.QCTargetRangeHigh;
            model.HistoricalDays = response.HistoricalDays;
            model.ControlSampleSpecificationId = response.ControlSampleSpecification ?? throw new InvalidOperationException("ControlSampleSpecification cannot be null");

            // Handle partner control sample for duplicate samples
            if (model is PrepBatchSopDupControlSample dupControlSample)
            {
                dupControlSample.PartnerSopControlSampleId =
                    ((PrepBatchSopDupControlSampleRs)response).PrepBatchSopControlSampleId;
            }
        }
    }
}

public class PrepBatchSopControlSampleRsValidator : AbstractValidator<PrepBatchSopControlSampleRs>
{
    public PrepBatchSopControlSampleRsValidator()
    {
        RuleFor(x => x.SopBatchPositionType)
            .NotNull().WithMessage("SOP batch position type is required");

        RuleFor(x => x.ControlSampleOrder)
            .NotNull().WithMessage("Control sample order is required")
            .GreaterThanOrEqualTo(0).WithMessage("Control sample order must be a non-negative number");

        RuleFor(x => x.ControlSampleSpecification)
            .NotNull().WithMessage("Control sample specification is required");

        RuleFor(x => x.QCTargetRangeLow)
            .LessThanOrEqualTo(x => x.QCTargetRangeHigh)
            .When(x => x.QCTargetRangeLow.HasValue && x.QCTargetRangeHigh.HasValue)
            .WithMessage("QC target range low must be less than or equal to QC target range high");
    }
}

public partial class PrepBatchSopDupControlSampleRs : PrepBatchSopControlSampleRs
{
    public  void Map(PrepBatchSopDupControlSample pbsop)
    {
        base.Map(pbsop);
    }
}
