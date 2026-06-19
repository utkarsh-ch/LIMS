using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using NCLims.Models.Lims6000.Analytical;
using FluentValidation;
using NCLims.Data;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.BatchSops;

public class ControlSampleSpecificationRs
{
    // Primary key, no display, no edit.
    public int ControlSampleSpecificationId { get; set; }
    // Dropdown Control.  Choices come from AdminSelector.ControlSampleTypes
    // @validation: uniqueness constraint(ControlSampleType)
    public string ControlSampleType { get; set; }
    [StringLength(250)]
    public string Description { get; set; }
    [Column(TypeName = "nvarchar(50)")]
    // Dropdown Control.  Choices come from AdminSelector.ControlSampleCategories
    public string Category { get; set; }
    [Column(TypeName = "nvarchar(50)")]
    // Dropdown Control.  Choices come from AdminSelector.ControlSampleAnalyses
    public string AnalysisType { get; set; }
    [Column(TypeName = "nvarchar(50)")]
    // Dropdown Control.  Choices come from AdminSelector.ControlSampleQCSources
    public string QCSource { get; set; }
    [Column(TypeName = "nvarchar(50)")]
    // Dropdown Control.  Choices come from AdminSelector.ControlSamplePassCriteria
    public string PassCriteria { get; set; }
    [Column(TypeName = "nvarchar(50)")]
    // Dropdown Control.  Choices come from AdminSelector.QCConditions
    public string QCCondition { get; set; }
    public int LabId { get; set; }
    // Default to true on new().
    public bool Active { get; set; } = true;

    public static async Task<List<ControlSampleSpecificationRs>> FetchControlSampleSpecificationRss(
        IQueryable<ControlSampleSpecification> query)
    {
        var ret = await query.Select(q => new ControlSampleSpecificationRs
        {
            ControlSampleSpecificationId = q.Id,
            QCCondition = q.QCCondition.ToString(),
            LabId = q.LabId,
            Description = q.Description,
            ControlSampleType = q.ControlSampleType.ToString(),
            AnalysisType = q.AnalysisType.ToString(),
            Category = q.Category.ToString(),
            QCSource = q.QCSource.ToString(),
            PassCriteria = q.PassCriteria.ToString(),
            Active = q.Active,

        }).ToListAsync();

        return ret;
    }

    public static ValidationResult Validate(ControlSampleSpecificationRs response, List<ControlSampleSpecificationRs> existingSpecs, int labId)
    {
        var validator = new ControlSampleSpecificationRsValidator(existingSpecs, labId);
        var validationResult = validator.Validate(response);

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

    public static async Task UpsertFromResponse(
        ControlSampleSpecificationRs response,
        List<ControlSampleSpecification> existingSpecs,
        NCLimsContext context)
    {
        ControlSampleSpecification spec;

        if (response.ControlSampleSpecificationId <= 0)
        {
            // New specification
            spec = new ControlSampleSpecification();
            context.Add(spec);
        }
        else
        {
            // Existing specification
            spec = existingSpecs.SingleOrDefault(s => s.Id == response.ControlSampleSpecificationId)
                ?? throw new KeyNotFoundException($"ControlSampleSpecification with ID {response.ControlSampleSpecificationId} not found");
        }

        // Update properties
        spec.ControlSampleType = Enum.Parse<ControlSampleType>(response.ControlSampleType!);
        spec.Description = response.Description;
        spec.Category = Enum.Parse<ControlSampleCategory>(response.Category!);
        spec.AnalysisType = Enum.Parse<ControlSampleAnalysis>(response.AnalysisType!);
        spec.QCSource = Enum.Parse<ControlSampleQCSource>(response.QCSource!);
        spec.PassCriteria = Enum.Parse<ControlSamplePassCriteria>(response.PassCriteria!);
        spec.QCCondition = Enum.Parse<QCCondition>(response.QCCondition!);
        spec.LabId = response.LabId;
        spec.Active = response.Active;
    }
}

public class ControlSampleSpecificationRsValidator : AbstractValidator<ControlSampleSpecificationRs>
{
    private readonly List<ControlSampleSpecificationRs> _existingSpecs;
    private readonly int _labId;

    public ControlSampleSpecificationRsValidator(List<ControlSampleSpecificationRs> existingSpecs, int labId)
    {
        _existingSpecs = existingSpecs;
        _labId = labId;

        RuleFor(x => x.ControlSampleType)
            .NotEmpty().WithMessage("Control Sample Type is required")
            .Must(BeValidControlSampleType).WithMessage("Please enter a valid Control Sample Type");

        RuleFor(x => x)
            .Must((item, _) => !HasDuplicateControlSampleType(item, _existingSpecs))
            .WithMessage("The Control Sample Type must be unique within a lab");

        RuleFor(x => x.Description)
            .MaximumLength(250).WithMessage("Description cannot exceed 250 characters");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Category is required")
            .Must(BeValidControlSampleCategory).WithMessage("Please enter a valid Category");

        RuleFor(x => x.AnalysisType)
            .NotEmpty().WithMessage("Analysis Type is required")
            .Must(BeValidControlSampleAnalysis).WithMessage("Please enter a valid Analysis Type");

        RuleFor(x => x.QCSource)
            .NotEmpty().WithMessage("QC Source is required")
            .Must(BeValidControlSampleQCSource).WithMessage("Please enter a valid QC Source");

        RuleFor(x => x.PassCriteria)
            .NotEmpty().WithMessage("Pass Criteria is required")
            .Must(BeValidControlSamplePassCriteria).WithMessage("Please enter a valid Pass Criteria");

        RuleFor(x => x.QCCondition)
            .NotEmpty().WithMessage("QC Condition is required")
            .Must(BeValidQCCondition).WithMessage("Please enter a valid QC Condition");

        RuleFor(x => x.LabId)
            .Equal(_labId).WithMessage($"Lab ID must equal {_labId}");
    }

    private bool BeValidControlSampleType(string controlSampleType)
    {
        if (string.IsNullOrEmpty(controlSampleType)) return false;
        return Enum.TryParse<ControlSampleType>(controlSampleType, out _);
    }

    private bool BeValidControlSampleCategory(string category)
    {
        if (string.IsNullOrEmpty(category)) return false;
        return Enum.TryParse<ControlSampleCategory>(category, out _);
    }

    private bool BeValidControlSampleAnalysis(string analysisType)
    {
        if (string.IsNullOrEmpty(analysisType)) return false;
        return Enum.TryParse<ControlSampleAnalysis>(analysisType, out _);
    }

    private bool BeValidControlSampleQCSource(string qcSource)
    {
        if (string.IsNullOrEmpty(qcSource)) return false;
        return Enum.TryParse<ControlSampleQCSource>(qcSource, out _);
    }

    private bool BeValidControlSamplePassCriteria(string passCriteria)
    {
        if (string.IsNullOrEmpty(passCriteria)) return false;
        return Enum.TryParse<ControlSamplePassCriteria>(passCriteria, out _);
    }

    private bool BeValidQCCondition(string qcCondition)
    {
        if (string.IsNullOrEmpty(qcCondition)) return false;
        return Enum.TryParse<QCCondition>(qcCondition, out _);
    }

    private bool HasDuplicateControlSampleType(ControlSampleSpecificationRs item, IEnumerable<ControlSampleSpecificationRs> existingItems)
    {
        return existingItems.Any(x =>
            x.ControlSampleType == item.ControlSampleType &&
            x.LabId == item.LabId &&
            !ReferenceEquals(x, item));
    }
}