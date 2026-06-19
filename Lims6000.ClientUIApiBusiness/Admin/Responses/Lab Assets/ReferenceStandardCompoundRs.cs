using System.ComponentModel.DataAnnotations;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models.Lims6000.LabAssets;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Lab_Assets;

public class ReferenceStandardCompoundRs
{
    // Primary Key.  No edit, no display.
    public int ReferenceStandardCompoundRsId { get; set; }
    // Foreign Key.  No edit, no display.
    public int LabAssetTypeId { get; set; }
    [Required]
    [StringLength(150)]
    public string StandardCas { get; set; }
    [Required]
    [StringLength(150)]
    public string StandardName { get; set; }
    [Required]
    public double? NominalConcentration { get; set; }
    public int? MixturePercent { get; set; }
    // Unique constraint (LabAssetTypeId, AnalyteId)
    // Dropdown Control.   Choices from AdminSelector.Compounds
    public int? AnalyteId { get; set; }

    // Set to true on new().
    public bool Active { get; set; } = true;

    public static async Task UpsertFromResponses(
        List<ReferenceStandardCompoundRs> responses,
        List<ReferenceStandardCompound> existingCompounds,
        LabAssetType labAssetType,
        NCLimsContext context)
    {
        if (responses == null) return;

        // Process each response
        foreach (var response in responses)
        {
            ReferenceStandardCompound compound;

            // Find or create the compound
            if (response.ReferenceStandardCompoundRsId <= 0)
            {
                // New compound
                compound = new ReferenceStandardCompound();
                compound.LabAssetType = labAssetType;
                context.ReferenceStandardCompounds.Add(compound);
            }
            else
            {
                // Existing compound
                compound = existingCompounds.SingleOrDefault(c => c.Id == response.ReferenceStandardCompoundRsId)
                    ?? throw new KeyNotFoundException($"ReferenceStandardCompound with ID {response.ReferenceStandardCompoundRsId} not found");
            }

            // Update properties
            compound.StandardCas = response.StandardCas;
            compound.StandardName = response.StandardName;
            compound.NominalConcentration = response.NominalConcentration ?? 0;
            compound.MixturePercent = response.MixturePercent;
            compound.AnalyteId = response.AnalyteId ?? 0;
            compound.Active = response.Active;
        }
    }

    public static ValidationResult Validate(ReferenceStandardCompoundRs compoundRs, List<ReferenceStandardCompoundRs> allCompoundsForLabAssetType)
    {
        var validator = new ReferenceStandardCompoundRsValidator(allCompoundsForLabAssetType);
        var validationResult = validator.Validate(compoundRs);

        var result = new ValidationResult
        {
            IsValid = validationResult.IsValid,
            Errors = validationResult.Errors.Select(e => new ValidationError
            {
                PropertyName = e.PropertyName,
                ErrorMessage = e.ErrorMessage
            }).ToList()
        };

        return result;
    }
}

public class ReferenceStandardCompoundRsValidator : AbstractValidator<ReferenceStandardCompoundRs>
{
    private readonly List<ReferenceStandardCompoundRs> _allCompoundsForLabAssetType;

    public ReferenceStandardCompoundRsValidator()
    {
    }

    public ReferenceStandardCompoundRsValidator(List<ReferenceStandardCompoundRs> allCompoundsForLabAssetType)
    {
        _allCompoundsForLabAssetType = allCompoundsForLabAssetType;

        RuleFor(x => x.StandardCas)
            .NotEmpty().WithMessage("Standard CAS is required")
            .MaximumLength(150).WithMessage("Standard CAS cannot exceed 150 characters");

        RuleFor(x => x.StandardName)
            .NotEmpty().WithMessage("Standard Name is required")
            .MaximumLength(150).WithMessage("Standard Name cannot exceed 150 characters");

        RuleFor(x => x.NominalConcentration)
            .NotNull().WithMessage("Nominal Concentration is required")
            .GreaterThan(0).WithMessage("Nominal Concentration must be greater than 0");

        RuleFor(x => x.MixturePercent)
            .InclusiveBetween(0, 100).When(x => x.MixturePercent.HasValue)
            .WithMessage("Mixture Percent must be between 0 and 100");

        RuleFor(x => x.AnalyteId)
            .GreaterThan(0).When(x => x.AnalyteId.HasValue)
            .WithMessage("Please select a valid Analyte");

        // Validate unique constraint (LabAssetTypeId, AnalyteId)
        RuleFor(x => x)
            .Must((compound, _) => !HasDuplicateAnalyte(compound, _allCompoundsForLabAssetType))
            .WithMessage("An analyte can only be associated once with this Lab Asset Type")
            .When(x => x.AnalyteId.HasValue);
    }

    private bool HasDuplicateAnalyte(ReferenceStandardCompoundRs compound, IEnumerable<ReferenceStandardCompoundRs> existingCompounds)
    {
        if (!compound.AnalyteId.HasValue) return false;

        return existingCompounds.Any(x =>
            x.AnalyteId == compound.AnalyteId &&
            x.Active &&
            // Don't flag the item as a duplicate of itself when updating
            !ReferenceEquals(x, compound));
    }
}