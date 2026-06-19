using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models.Lims6000.LabAssets;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Lab_Assets;

public class DurableLabAssetRs
{
    public int DurableLabAssetId { get; set; }
    
    /// <summary>
    /// NCTL identifier - unique identifier for this lab asset
    /// @validation Required, max length 50, must be unique across all lab assets
    /// </summary>
    [StringLength(50)]
    public string NCTLId { get; set; }
    
    /// <summary>
    /// Foreign key to LabAssetType
    /// @validation Required
    /// @ui Dropdown control. Choices come from AdminSelectors.LabAssetTypes filtered by AssetType = DurableAsset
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
    /// Whether the asset is out of service
    /// @ui Checkbox control
    /// </summary>
    public bool OutOfService { get; set; }
    
    /// <summary>
    /// Date when this asset was last calibrated
    /// @ui Date picker
    /// </summary>
    public DateTime? LastCalibratedOn { get; set; }
    
    /// <summary>
    /// Date when this asset needs next calibration
    /// @ui Date picker
    /// </summary>
    public DateTime? NextCalibrationOn { get; set; }
    
    /// <summary>
    /// Date when this asset was purchased
    /// @ui Date picker
    /// </summary>
    public DateTime? PurchasedOn { get; set; }
    
    /// <summary>
    /// Date when this asset should be retired
    /// @ui Date picker
    /// </summary>
    public DateTime? RetireOn { get; set; }
    
    /// <summary>
    /// Physical location of the asset
    /// @maxLength 250
    /// </summary>
    [StringLength(250)]
    public string Location { get; set; }
    
    /// <summary>
    /// Manufacturer name
    /// @maxLength 250
    /// </summary>
    [StringLength(250)]
    public string Manufacturer { get; set; }
    
    /// <summary>
    /// Model information
    /// @maxLength 250
    /// </summary>
    [StringLength(250)]
    public string Model { get; set; }
    
    /// <summary>
    /// Serial number
    /// @maxLength 250
    /// </summary>
    [StringLength(250)]
    public string SerialNr { get; set; }
    
    /// <summary>
    /// User responsible for calibration coordination
    /// @ui Dropdown control. Choices come from AdminSelectors.UserLabs (users with NBCalibrationCoordinator role)
    /// </summary>
    public int? CalibrationCoordinatorId { get; set; }
    
    /// <summary>
    /// Display name of the calibration coordinator (for UI purposes)
    /// </summary>
    public string CalibrationCoordinatorName { get; set; }
    
    /// <summary>
    /// User who owns this asset
    /// @ui Dropdown control. Choices come from AdminSelectors.UserLabs (users with NBAssetOwner role)
    /// </summary>
    public int? AssetOwnerId { get; set; }
    
    /// <summary>
    /// Display name of the asset owner (for UI purposes)
    /// </summary>
    public string AssetOwnerName { get; set; }
    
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

    public static async Task<List<DurableLabAssetRs>> FetchDurableLabAssets(IQueryable<DurableLabAsset> query)
    {
        var ret = await query.Select(dla => new DurableLabAssetRs
        {
            DurableLabAssetId = dla.Id,
            NCTLId = dla.NCTLId,
            LabAssetTypeId = dla.LabAssetTypeId,
            LabAssetTypeName = dla.LabAssetType != null ? $"{dla.LabAssetType.Category}{(dla.LabAssetType.SubCategory != null ? " / " + dla.LabAssetType.SubCategory : "")}{(dla.LabAssetType.SubSubCategory != null ? " / " + dla.LabAssetType.SubSubCategory : "")}" : "",
            EffectiveOn = dla.EffectiveOn,
            OutOfService = dla.OutOfService,
            LastCalibratedOn = dla.LastCalibratedOn,
            NextCalibrationOn = dla.NextCalibrationOn,
            PurchasedOn = dla.PurchasedOn,
            RetireOn = dla.RetireOn,
            Location = dla.Location,
            Manufacturer = dla.Manufacturer,
            Model = dla.Model,
            SerialNr = dla.SerialNr,
            CalibrationCoordinatorId = dla.CalibrationCoordinatorId,
            CalibrationCoordinatorName = dla.CalibrationCoordinator != null ? $"{dla.CalibrationCoordinator.FirstName} {dla.CalibrationCoordinator.LastName}" : null,
            AssetOwnerId = dla.AssetOwnerId,
            AssetOwnerName = dla.AssetOwner != null ? $"{dla.AssetOwner.FirstName} {dla.AssetOwner.LastName}" : null,
            Active = dla.Active,
            LabId = dla.LabAssetType.LabId,
        }).ToListAsync();

        return ret;
    }

    public static async Task UpsertFromResponses(
        List<DurableLabAssetRs> responses,
        List<DurableLabAsset> existingAssets,
        NCLimsContext context)
    {
        foreach (var response in responses)
        {
            DurableLabAsset asset;
            if (response.DurableLabAssetId <= 0)
            {
                asset = new DurableLabAsset();
                context.Add(asset);
            }
            else
            {
                asset = existingAssets
                           .SingleOrDefault(a => a.Id == response.DurableLabAssetId)
                       ?? throw new InvalidOperationException($"Unknown durable lab asset with Id: {response.DurableLabAssetId}");
            }

            asset.NCTLId = response.NCTLId;
            asset.LabAssetTypeId = response.LabAssetTypeId;
            asset.EffectiveOn = response.EffectiveOn;
            asset.OutOfService = response.OutOfService;
            asset.LastCalibratedOn = response.LastCalibratedOn;
            asset.NextCalibrationOn = response.NextCalibrationOn;
            asset.PurchasedOn = response.PurchasedOn;
            asset.RetireOn = response.RetireOn;
            asset.Location = response.Location;
            asset.Manufacturer = response.Manufacturer;
            asset.Model = response.Model;
            asset.SerialNr = response.SerialNr;
            asset.CalibrationCoordinatorId = response.CalibrationCoordinatorId;
            asset.AssetOwnerId = response.AssetOwnerId;
            asset.Active = response.Active;
        }
        
        await context.SaveChangesAsync();
    }

    public static ValidationResult Validate(DurableLabAssetRs assetRs, List<DurableLabAssetRs> assetRss, int labId)
    {
        var validator = new DurableLabAssetRsValidator(assetRss, labId);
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

public class DurableLabAssetRsValidator : AbstractValidator<DurableLabAssetRs>
{
    private readonly List<DurableLabAssetRs> _assetRss;
    private readonly int _labId;

    public DurableLabAssetRsValidator()
    {
    }

    public DurableLabAssetRsValidator(List<DurableLabAssetRs> assetRss, int labId)
    {
        _assetRss = assetRss;
        _labId = labId;

        RuleFor(x => x.NCTLId)
            .NotEmpty().WithMessage("NCTL ID is required")
            .MaximumLength(50).WithMessage("NCTL ID cannot exceed 50 characters");

        RuleFor(x => x.LabAssetTypeId)
            .GreaterThan(0).WithMessage("Lab Asset Type is required");

        RuleFor(x => x.EffectiveOn)
            .NotEmpty().WithMessage("Effective On date is required");

        RuleFor(x => x.Location)
            .MaximumLength(250).WithMessage("Location cannot exceed 250 characters");

        RuleFor(x => x.Manufacturer)
            .MaximumLength(250).WithMessage("Manufacturer cannot exceed 250 characters");

        RuleFor(x => x.Model)
            .MaximumLength(250).WithMessage("Model cannot exceed 250 characters");

        RuleFor(x => x.SerialNr)
            .MaximumLength(250).WithMessage("Serial Number cannot exceed 250 characters");

        RuleFor(x => x.LabId)
            .Equal(_labId).WithMessage($"Lab ID must equal {_labId}");

        RuleFor(x => x)
            .Must((assetRs, _) => !HasDuplicateNCTLId(assetRs, _assetRss))
            .WithMessage("An asset with this NCTL ID already exists. NCTL IDs must be unique.");
    }

    private bool HasDuplicateNCTLId(DurableLabAssetRs assetRs, IEnumerable<DurableLabAssetRs> existingAssets)
    {
        return existingAssets.Any(x =>
            x.NCTLId == assetRs.NCTLId &&
            // Don't flag the item as a duplicate of itself when updating
            // For new items (ID <= 0) this comparison will always be false, which is correct
            x.DurableLabAssetId != assetRs.DurableLabAssetId);
    }
}