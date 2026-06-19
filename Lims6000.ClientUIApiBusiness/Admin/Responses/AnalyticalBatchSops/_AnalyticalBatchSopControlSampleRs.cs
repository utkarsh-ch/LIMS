using FluentValidation;
using Lims6000.ClientUIApiBusiness.Admin.Responses.BatchSops;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.AnalyticalBatchSops;

public partial class AnalyticalBatchSopControlSampleRs
{
    public static ValidationResult Validate(AnalyticalBatchSopControlSampleRs analyticalBatchSopControlSampleRs)
    {
        var validator = new AnalyticalBatchSopControlSampleRsValidator();
        var validationResult = validator.Validate(analyticalBatchSopControlSampleRs);

        var result = new ValidationResult
        {
            IsValid = validationResult.IsValid,
            Errors = validationResult.Errors.Select(e => new ValidationError
            {
                PropertyName = e.PropertyName,
                ErrorMessage = e.ErrorMessage
            }).ToList()
        };

        // Validate control sample analyte specifications
        foreach (var analyteSpec in analyticalBatchSopControlSampleRs.ControlSampleAnalyteSopSpecificationRss)
        {
            // Add any specific validation for analyte specifications if needed
        }

        return result;
    }
}

public class AnalyticalBatchSopControlSampleRsValidator : AbstractValidator<AnalyticalBatchSopControlSampleRs>
{
    public AnalyticalBatchSopControlSampleRsValidator()
    {
        RuleFor(x => x.SopBatchPositionType)
            .NotEmpty().WithMessage("SOP Batch Position Type is required")
            .Must(BeValidSopBatchPositionType).WithMessage("Please select a valid SOP Batch Position Type");

        RuleFor(x => x.EveryNSamples)
            .NotNull().WithMessage("Every N Samples is required")
            .GreaterThan(0).WithMessage("Every N Samples must be greater than 0");

        RuleFor(x => x.ControlSampleOrder)
            .NotNull().WithMessage("Control Sample Order is required")
            .GreaterThanOrEqualTo(0).WithMessage("Control Sample Order must be 0 or greater");
    }

    private bool BeValidSopBatchPositionType(string sopBatchPositionType)
    {
        if (string.IsNullOrEmpty(sopBatchPositionType)) return false;
        return Enum.TryParse<SopBatchPositionType>(sopBatchPositionType, out _);
    }
}