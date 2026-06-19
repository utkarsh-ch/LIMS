using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models.Lims6000.LabAssets;
using NCLims.Models.Enums;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Lab_Assets;

public class PreparedReagentLabAssetRs
{
    public int PreparedReagentLabAssetId { get; set; }
    
    /// <summary>
    /// NCTL identifier - unique identifier for this lab asset
    /// @validation Required, max length 50, must be unique across all lab assets
    /// </summary>
    [StringLength(50)]
    public string NCTLId { get; set; }
    
    /// <summary>
    /// Foreign key to LabAssetType
    /// @validation Required
    /// @ui Dropdown control. Choices come from AdminSelectors.LabAssetTypes filtered by AssetType = PreparedReagent
    /// </summary>
    public int LabAssetTypeId { get; set; }
    
    /// <summary>
    /// Display name of the lab asset type (for UI purposes)
    /// </summary>
    public string LabAssetTypeName { get; set; }
    
    /// <summary>
    /// Date when this asset becomes effective
    /// @validation Required
    /// @ui Date picker
    /// </summary>
    public DateTime EffectiveOn { get; set; } = DateTime.MinValue;
    
    /// <summary>
    /// Current status of the reagent
    /// @validation Required
    /// @ui Dropdown control. Choices come from AdminSelectors.ReagentDispositions
    /// </summary>
    [Column(TypeName = "nvarchar(50)")]
    public string Status { get; set; }
    
    /// <summary>
    /// Expiration date of the reagent
    /// @ui Date picker
    /// </summary>
    public DateTime? ExpiresOn { get; set; }
    
    /// <summary>
    /// Reagent Prep Log Batch ID that created this prepared reagent
    /// Links to the batch preparation process
    /// </summary>
    public int? ReagentPrepLogBatchId { get; set; }
    
    /// <summary>
    /// Display name of the reagent prep log batch (for UI purposes)
    /// </summary>
    public string ReagentPrepLogBatchName { get; set; }
    
    /// <summary>
    /// Whether the asset is active
    /// @default true (for new records)
    /// </summary>
    public bool Active { get; set; } = true;
    
    /// <summary>
    /// Laboratory context
    /// @validation Required for API calls
    /// </summary>
    public int LabId { get; set; }

    public static async Task<List<PreparedReagentLabAssetRs>> FetchPreparedReagentLabAssets(IQueryable<PreparedReagentLabAsset> query)
    {
        var ret = await query.Select(prl => new PreparedReagentLabAssetRs
        {
            PreparedReagentLabAssetId = prl.Id,
            NCTLId = prl.NCTLId,
            LabAssetTypeId = prl.LabAssetTypeId,
            LabAssetTypeName = prl.LabAssetType != null ? $"{prl.LabAssetType.Category}{(prl.LabAssetType.SubCategory != null ? " / " + prl.LabAssetType.SubCategory : "")}{(prl.LabAssetType.SubSubCategory != null ? " / " + prl.LabAssetType.SubSubCategory : "")}" : "",
            EffectiveOn = prl.EffectiveOn,
            Status = prl.Status.ToString(),
            ExpiresOn = prl.ExpiresOn,
            ReagentPrepLogBatchId = prl.ReagentPrepLogBatch != null ? prl.ReagentPrepLogBatch.Id : null,
            ReagentPrepLogBatchName = prl.ReagentPrepLogBatch != null ? $"Batch {prl.ReagentPrepLogBatch.Id}" : null,
            Active = prl.Active,
            LabId = prl.LabAssetType.LabId
        }).ToListAsync();

        return ret;
    }

    public static async Task UpsertFromResponses(
        List<PreparedReagentLabAssetRs> responses,
        List<PreparedReagentLabAsset> existingAssets,
        NCLimsContext context)
    {
        foreach (var response in responses)
        {
            PreparedReagentLabAsset asset;
            if (response.PreparedReagentLabAssetId <= 0)
            {
                asset = new PreparedReagentLabAsset();
                context.Add(asset);
            }
            else
            {
                asset = existingAssets
                           .SingleOrDefault(a => a.Id == response.PreparedReagentLabAssetId)
                       ?? throw new InvalidOperationException($"Unknown prepared reagent lab asset with Id: {response.PreparedReagentLabAssetId}");
            }

            asset.NCTLId = response.NCTLId;
            asset.LabAssetTypeId = response.LabAssetTypeId;
            asset.EffectiveOn = response.EffectiveOn;
            asset.Status = Enum.Parse<ReagentDisposition>(response.Status!);
            asset.ExpiresOn = response.ExpiresOn;
            asset.Active = response.Active;
            
            // Note: ReagentPrepLogBatch relationship is typically set during batch creation process
            // We don't update it here as it's managed by the preparation workflow
        }
    }

    public static ValidationResult Validate(PreparedReagentLabAssetRs assetRs, List<PreparedReagentLabAssetRs> assetRss, int labId)
    {
        var validator = new PreparedReagentLabAssetRsValidator(assetRss, labId);
        var validationResult = validator.Validate(assetRs);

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

public class PreparedReagentLabAssetRsValidator : AbstractValidator<PreparedReagentLabAssetRs>
{
    private readonly List<PreparedReagentLabAssetRs> _assetRss;
    private readonly int _labId;

    public PreparedReagentLabAssetRsValidator()
    {
    }

    public PreparedReagentLabAssetRsValidator(List<PreparedReagentLabAssetRs> assetRss, int labId)
    {
        _assetRss = assetRss;
        _labId = labId;

        RuleFor(x => x.NCTLId)
            .NotEmpty().WithMessage("NCTL ID is required")
            .MaximumLength(50).WithMessage("NCTL ID cannot exceed 50 characters");

        RuleFor(x => x.LabAssetTypeId)
            .GreaterThan(0).WithMessage("Lab Asset Type is required");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status is required")
            .Must(BeValidReagentDisposition).WithMessage("Please enter a valid reagent status");

        RuleFor(x => x.EffectiveOn)
            .NotEmpty().WithMessage("Effective On date is required");

        RuleFor(x => x.LabId)
            .Equal(_labId).WithMessage($"Lab ID must equal {_labId}");

        RuleFor(x => x)
            .Must((assetRs, _) => !HasDuplicateNCTLId(assetRs, _assetRss))
            .WithMessage("An asset with this NCTL ID already exists. NCTL IDs must be unique.");
    }

    private bool BeValidReagentDisposition(string status)
    {
        if (string.IsNullOrEmpty(status)) return false;
        return Enum.TryParse<ReagentDisposition>(status, out _);
    }

    private bool HasDuplicateNCTLId(PreparedReagentLabAssetRs assetRs, IEnumerable<PreparedReagentLabAssetRs> existingAssets)
    {
        return existingAssets.Any(x =>
            x.NCTLId == assetRs.NCTLId &&
            // Don't flag the item as a duplicate of itself when updating
            // For new items (ID <= 0) this comparison will always be false, which is correct
            x.PreparedReagentLabAssetId != assetRs.PreparedReagentLabAssetId);
    }
}