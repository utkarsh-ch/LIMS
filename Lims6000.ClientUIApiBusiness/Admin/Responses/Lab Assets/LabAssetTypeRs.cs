using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models.Lims6000.LabAssets;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Lab_Assets;

public class LabAssetTypeRs
{
    public int LabAssetTypeId { get; set; }
    
    // @validation: uniqueness constraint (Category, SubCategory, SubSubCategory, AssetType, LabId)
    [StringLength(250)]
    public string Category { get; set; }
    
    [StringLength(250)]
    public string SubCategory { get; set; }
    
    [StringLength(250)]
    public string SubSubCategory { get; set; }
    
    [StringLength(250)]
    public string Specification { get; set; }
    
    [StringLength(250)]
    public string StorageConditions { get; set; }

    // Dropdown control. Get choices from AdminSelectors.AssetTypes
    [Required]
    public string AssetType { get; set; }
    
    public bool? ReferenceStandard { get; set; }
    
    [StringLength(250)]
    public string ConcentrationUoM { get; set; }
    
    public DateTime EffectiveOn { get; set; } = DateTime.MinValue;
    
    // Defaults to true on new.
    public bool Active { get; set; } = true;
    
    // Should only have items if ReferenceStandard is true and AssetType is "PurchasedReagent".
    public List<ReferenceStandardCompoundRs> ReferenceStandardCompoundRss { get; set; } = [];

    public static async Task<List<LabAssetTypeRs>> FetchLabAssetTypes(IQueryable<LabAssetType> query)
    {
        var ret = await query.Select(lat => new LabAssetTypeRs
        {
            LabAssetTypeId = lat.Id,
            Category = lat.Category,
            SubCategory = lat.SubCategory,
            SubSubCategory = lat.SubSubCategory,
            Specification = lat.Specification,
            StorageConditions = lat.StorageConditions,
            AssetType = lat.AssetType.ToString(),
            ReferenceStandard = lat.ReferenceStandard,
            ConcentrationUoM = lat.ConcentrationUoM,
            EffectiveOn = lat.EffectiveOn,
            Active = lat.Active,
            ReferenceStandardCompoundRss = lat.ReferenceStandardCompounds
                .Where(rsc => rsc.Active)
                .Select(rsc => new ReferenceStandardCompoundRs
                {
                    ReferenceStandardCompoundRsId = rsc.Id,
                    LabAssetTypeId = rsc.LabAssetTypeId,
                    StandardCas = rsc.StandardCas,
                    StandardName = rsc.StandardName,
                    NominalConcentration = rsc.NominalConcentration,
                    MixturePercent = rsc.MixturePercent,
                    AnalyteId = rsc.AnalyteId,
                    Active = rsc.Active
                }).ToList()
        }).ToListAsync();

        return ret;
    }

    public static async Task UpsertFromResponses(
        List<LabAssetTypeRs> responses,
        List<LabAssetType> existingTypes,
        NCLimsContext context)
    {
        foreach (var response in responses)
        {
            LabAssetType labAssetType;
            if (response.LabAssetTypeId <= 0)
            {
                labAssetType = new LabAssetType();
                context.Add(labAssetType);
            }
            else
            {
                labAssetType = existingTypes
                                   .SingleOrDefault(lat => lat.Id == response.LabAssetTypeId)
                               ?? throw new InvalidOperationException($"Unknown lab asset type with Id: {response.LabAssetTypeId}");
            }

            labAssetType.Category = response.Category;
            labAssetType.SubCategory = response.SubCategory;
            labAssetType.SubSubCategory = response.SubSubCategory;
            labAssetType.Specification = response.Specification;
            labAssetType.StorageConditions = response.StorageConditions;
            labAssetType.AssetType = Enum.Parse<AssetType>(response.AssetType!);
            labAssetType.ReferenceStandard = response.ReferenceStandard ?? false;
            labAssetType.ConcentrationUoM = response.ConcentrationUoM;
            labAssetType.EffectiveOn = response.EffectiveOn;
            labAssetType.Active = response.Active;

            // Initialize collection if needed
            labAssetType.ReferenceStandardCompounds ??= new List<ReferenceStandardCompound>();

            // Handle ReferenceStandardCompounds
            await ReferenceStandardCompoundRs.UpsertFromResponses(
                response.ReferenceStandardCompoundRss,
                labAssetType.ReferenceStandardCompounds.ToList(),
                labAssetType,
                context);
        }
    }

    public static ValidationResult Validate(LabAssetTypeRs labAssetTypeRs, List<LabAssetTypeRs> labAssetTypeRss, int labId)
    {
        var validator = new LabAssetTypeRsValidator(labAssetTypeRss, labId);
        var validationResult = validator.Validate(labAssetTypeRs);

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

public class LabAssetTypeRsValidator : AbstractValidator<LabAssetTypeRs>
{
    private readonly List<LabAssetTypeRs> _labAssetTypeRss;
    private readonly int _labId;

    public LabAssetTypeRsValidator()
    {
    }

    public LabAssetTypeRsValidator(List<LabAssetTypeRs> labAssetTypeRss, int labId)
    {
        _labAssetTypeRss = labAssetTypeRss;
        _labId = labId;

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Category is required")
            .MaximumLength(250).WithMessage("Category cannot exceed 250 characters");

        RuleFor(x => x.SubCategory)
            .MaximumLength(250).WithMessage("SubCategory cannot exceed 250 characters");

        RuleFor(x => x.SubSubCategory)
            .MaximumLength(250).WithMessage("SubSubCategory cannot exceed 250 characters");

        RuleFor(x => x.Specification)
            .MaximumLength(250).WithMessage("Specification cannot exceed 250 characters");

        RuleFor(x => x.StorageConditions)
            .MaximumLength(250).WithMessage("Storage Conditions cannot exceed 250 characters");

        RuleFor(x => x.AssetType)
            .NotEmpty().WithMessage("Asset Type is required")
            .Must(BeValidAssetType).WithMessage("Please enter a valid Asset Type");

        RuleFor(x => x.ConcentrationUoM)
            .MaximumLength(250).WithMessage("Concentration UoM cannot exceed 250 characters");

        RuleFor(x => x.EffectiveOn)
            .NotEmpty().WithMessage("Effective On date is required");

        RuleFor(x => x)
            .Must((labAssetTypeRs, _) => !HasDuplicateKey(labAssetTypeRs, _labAssetTypeRss))
            .WithMessage("A lab asset type with this Category, SubCategory, SubSubCategory, and Asset Type combination already exists. This combination must be unique.");

        // Validate that ReferenceStandardCompounds are only added to PurchasedReagent types with ReferenceStandard = true
        RuleFor(x => x)
            .Must(HaveValidReferenceStandardCompounds)
            .WithMessage("Reference Standard Compounds can only be added to Lab Asset Types with Asset Type 'PurchasedReagent' and Reference Standard set to true");

        // Validate each ReferenceStandardCompound in the collection
        RuleForEach(x => x.ReferenceStandardCompoundRss)
            .ChildRules(compound =>
            {
                compound.RuleFor(c => c.StandardCas)
                    .NotEmpty().WithMessage("Standard CAS is required")
                    .MaximumLength(150).WithMessage("Standard CAS cannot exceed 150 characters");

                compound.RuleFor(c => c.StandardName)
                    .NotEmpty().WithMessage("Standard Name is required")
                    .MaximumLength(150).WithMessage("Standard Name cannot exceed 150 characters");

                compound.RuleFor(c => c.NominalConcentration)
                    .NotNull().WithMessage("Nominal Concentration is required")
                    .GreaterThan(0).WithMessage("Nominal Concentration must be greater than 0");

                compound.RuleFor(c => c.MixturePercent)
                    .InclusiveBetween(0, 100).When(c => c.MixturePercent.HasValue)
                    .WithMessage("Mixture Percent must be between 0 and 100");

                compound.RuleFor(c => c.AnalyteId)
                    .GreaterThan(0).When(c => c.AnalyteId.HasValue)
                    .WithMessage("Please select a valid Analyte");
            });

        // Validate unique analytes within the collection
        RuleFor(x => x.ReferenceStandardCompoundRss)
            .Must(HaveUniqueAnalytes)
            .WithMessage("Each analyte can only be associated once with this Lab Asset Type");
    }

    private bool BeValidAssetType(string assetType)
    {
        if (string.IsNullOrEmpty(assetType)) return false;
        return Enum.TryParse<AssetType>(assetType, out _);
    }

    private bool HasDuplicateKey(LabAssetTypeRs labAssetTypeRs, IEnumerable<LabAssetTypeRs> existingTypes)
    {
        return existingTypes.Any(x =>
            x.Category == labAssetTypeRs.Category &&
            x.SubCategory == labAssetTypeRs.SubCategory &&
            x.SubSubCategory == labAssetTypeRs.SubSubCategory &&
            x.AssetType == labAssetTypeRs.AssetType &&
            // Don't flag the item as a duplicate of itself when updating
            // For new items without IDs this won't matter
            !ReferenceEquals(x, labAssetTypeRs));
    }

    private bool HaveValidReferenceStandardCompounds(LabAssetTypeRs labAssetTypeRs)
    {
        // If no compounds, that's valid
        if (labAssetTypeRs.ReferenceStandardCompoundRss == null || !labAssetTypeRs.ReferenceStandardCompoundRss.Any())
            return true;

        // Compounds are only valid if AssetType is PurchasedReagent and ReferenceStandard is true
        return labAssetTypeRs.AssetType == "PurchasedReagent" && (labAssetTypeRs.ReferenceStandard ?? false);
    }

    private bool HaveUniqueAnalytes(List<ReferenceStandardCompoundRs> compounds)
    {
        if (compounds == null || !compounds.Any())
            return true;

        // Check for duplicate analyte IDs among active compounds
        var activeCompounds = compounds.Where(c => c.Active);
        var analyteIds = activeCompounds
            .Where(c => c.AnalyteId.HasValue)
            .Select(c => c.AnalyteId.Value)
            .ToList();

        return analyteIds.Count == analyteIds.Distinct().Count();
    }
}