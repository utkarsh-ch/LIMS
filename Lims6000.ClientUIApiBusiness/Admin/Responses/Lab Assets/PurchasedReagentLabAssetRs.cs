using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models.Lims6000.LabAssets;
using NCLims.Models.Enums;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Lab_Assets;

public class PurchasedReagentLabAssetRs
{
    public int PurchasedReagentLabAssetId { get; set; }
    
    /// <summary>
    /// NCTL identifier - unique identifier for this lab asset
    /// @validation Required, max length 50, must be unique across all lab assets
    /// </summary>
    [StringLength(50)]
    public string NCTLId { get; set; }
    
    /// <summary>
    /// Foreign key to LabAssetType
    /// @validation Required
    /// @ui Dropdown control. Choices come from AdminSelectors.LabAssetTypes filtered by AssetType = PurchasedReagent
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
    /// Purchase order number
    /// @maxLength 250
    /// </summary>
    [StringLength(250)]
    public string PurchaseOrder { get; set; }
    
    /// <summary>
    /// Manufacturer name
    /// @maxLength 250
    /// </summary>
    [StringLength(250)]
    public string Manufacturer { get; set; }
    
    /// <summary>
    /// Manufacturer part number
    /// @maxLength 250
    /// </summary>
    [StringLength(250)]
    public string PartNumber { get; set; }
    
    /// <summary>
    /// Standard solvent used
    /// @maxLength 250
    /// </summary>
    [StringLength(250)]
    public string StandardSolvent { get; set; }
    
    /// <summary>
    /// Concentration value
    /// @ui Numeric input with decimal support
    /// </summary>
    public decimal? Concentration { get; set; }
    
    /// <summary>
    /// Concentration unit of measure
    /// @maxLength 50
    /// </summary>
    [StringLength(50)]
    public string ConcUoM { get; set; }
    
    /// <summary>
    /// Quantity value
    /// @ui Numeric input with decimal support
    /// </summary>
    public decimal? Quantity { get; set; }
    
    /// <summary>
    /// Quantity unit of measure
    /// @maxLength 50
    /// </summary>
    [StringLength(50)]
    public string QuantityUoM { get; set; }
    
    /// <summary>
    /// Unit size value
    /// @ui Numeric input with decimal support
    /// </summary>
    public decimal? UnitSize { get; set; }
    
    /// <summary>
    /// Unit size unit of measure
    /// @maxLength 50
    /// </summary>
    [StringLength(50)]
    public string UnitSizeUoM { get; set; }
    
    /// <summary>
    /// Date when the reagent was received
    /// @ui Date picker
    /// </summary>
    public DateTime? ReceivedOn { get; set; }
    
    /// <summary>
    /// User who received the reagent
    /// @ui Dropdown control. Choices come from AdminSelectors.UserLabs (users with access to current lab)
    /// </summary>
    public int? ReceivedById { get; set; }
    
    /// <summary>
    /// Display name of the user who received the reagent (for UI purposes)
    /// </summary>
    public string ReceivedByName { get; set; }
    
    /// <summary>
    /// Additional notes about the reagent
    /// @ui Textarea
    /// </summary>
    public string Notes { get; set; }
    
    /// <summary>
    /// Lot number from manufacturer
    /// @maxLength 250
    /// </summary>
    [StringLength(250)]
    public string LotNumber { get; set; }
    
    /// <summary>
    /// Storage location within the lab
    /// @maxLength 250
    /// </summary>
    [StringLength(250)]
    public string StorageLocation { get; set; }
    
    /// <summary>
    /// Storage conditions required
    /// @maxLength 250
    /// </summary>
    [StringLength(250)]
    public string StorageConditions { get; set; }
    
    /// <summary>
    /// Vendor who supplied this reagent
    /// @ui Dropdown control. Choices come from AdminSelectors.LabAssetVendors
    /// </summary>
    public int? LabAssetVendorId { get; set; }
    
    /// <summary>
    /// Display name of the vendor (for UI purposes)
    /// </summary>
    public string LabAssetVendorName { get; set; }
    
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

    /// <summary>
    /// Reference standard concentrations associated with this reagent
    /// </summary>
    [JsonPropertyOrder(100)]
    public List<ReferenceStandardConcentrationRs> ReferenceStandardConcentrationRss { get; set; } = new();

    public static async Task<List<PurchasedReagentLabAssetRs>> FetchPurchasedReagentLabAssets(IQueryable<PurchasedReagentLabAsset> query)
    {
        var ret = await query.Select(prl => new PurchasedReagentLabAssetRs
        {
            PurchasedReagentLabAssetId = prl.Id,
            NCTLId = prl.NCTLId,
            LabAssetTypeId = prl.LabAssetTypeId,
            LabAssetTypeName = prl.LabAssetType != null ? $"{prl.LabAssetType.Category}{(prl.LabAssetType.SubCategory != null ? " / " + prl.LabAssetType.SubCategory : "")}{(prl.LabAssetType.SubSubCategory != null ? " / " + prl.LabAssetType.SubSubCategory : "")}" : "",
            EffectiveOn = prl.EffectiveOn,
            Status = prl.Status.ToString(),
            ExpiresOn = prl.ExpiresOn,
            PurchaseOrder = prl.PurchaseOrder,
            Manufacturer = prl.Manufacturer,
            PartNumber = prl.PartNumber,
            StandardSolvent = prl.StandardSolvent,
            Concentration = prl.Concentration,
            ConcUoM = prl.ConcUoM,
            Quantity = prl.Quantity,
            QuantityUoM = prl.QuantityUoM,
            UnitSize = prl.UnitSize,
            UnitSizeUoM = prl.UnitSizeUoM,
            ReceivedOn = prl.ReceivedOn,
            ReceivedById = prl.ReceivedById,
            ReceivedByName = prl.ReceivedBy != null ? $"{prl.ReceivedBy.FirstName} {prl.ReceivedBy.LastName}" : null,
            Notes = prl.Notes,
            LotNumber = prl.LotNumber,
            StorageLocation = prl.StorageLocation,
            StorageConditions = prl.StorageConditions,
            LabAssetVendorId = prl.LabAssetVendorId,
            LabAssetVendorName = prl.LabAssetVendor != null ? prl.LabAssetVendor.Name : null,
            Active = prl.Active,
            LabId = prl.LabAssetType.LabId,
            ReferenceStandardConcentrationRss = prl.ReferenceStandardConcentrations.Select(rsc => new ReferenceStandardConcentrationRs
            {
                ReferenceStandardConcentrationId = rsc.Id,
                PurchasedReagentLabAssetId = rsc.PurchasedReagentLabAssetId,
                ReferenceStandardCompoundId = rsc.ReferenceStandardCompoundId,
                StandardCas = rsc.ReferenceStandardCompound.StandardCas,
                StandardCompound = rsc.ReferenceStandardCompound.StandardName,
                TargetCas = rsc.ReferenceStandardCompound.Analyte.Cas,
                TargetCompound = rsc.ReferenceStandardCompound.Analyte.Name,
                UnitsOfMeasure = rsc.ReferenceStandardCompound.LabAssetType.ConcentrationUoM,
                ChromatographicPurity = rsc.ChromatographicPurity,
                MeasuredConcentration = rsc.MeasuredConcentration,
                Active = rsc.Active
            }).ToList()
        }).ToListAsync();

        return ret;
    }

    public static async Task UpsertFromResponses(
        List<PurchasedReagentLabAssetRs> responses,
        List<PurchasedReagentLabAsset> existingAssets,
        NCLimsContext context)
    {
        foreach (var response in responses)
        {
            PurchasedReagentLabAsset asset;
            if (response.PurchasedReagentLabAssetId <= 0)
            {
                asset = new PurchasedReagentLabAsset();
                context.Add(asset);
            }
            else
            {
                asset = existingAssets
                           .SingleOrDefault(a => a.Id == response.PurchasedReagentLabAssetId)
                       ?? throw new InvalidOperationException($"Unknown purchased reagent lab asset with Id: {response.PurchasedReagentLabAssetId}");
            }

            asset.NCTLId = response.NCTLId;
            asset.LabAssetTypeId = response.LabAssetTypeId;
            asset.EffectiveOn = response.EffectiveOn;
            asset.Status = Enum.Parse<ReagentDisposition>(response.Status!);
            asset.ExpiresOn = response.ExpiresOn;
            asset.PurchaseOrder = response.PurchaseOrder;
            asset.Manufacturer = response.Manufacturer;
            asset.PartNumber = response.PartNumber;
            asset.StandardSolvent = response.StandardSolvent;
            asset.Concentration = response.Concentration;
            asset.ConcUoM = response.ConcUoM;
            asset.Quantity = response.Quantity;
            asset.QuantityUoM = response.QuantityUoM;
            asset.UnitSize = response.UnitSize;
            asset.UnitSizeUoM = response.UnitSizeUoM;
            asset.ReceivedOn = response.ReceivedOn;
            asset.ReceivedById = response.ReceivedById;
            asset.Notes = response.Notes;
            asset.LotNumber = response.LotNumber;
            asset.StorageLocation = response.StorageLocation;
            asset.StorageConditions = response.StorageConditions;
            asset.LabAssetVendorId = response.LabAssetVendorId;
            asset.Active = response.Active;

            // Handle concentrations using navigation properties
            if (response.ReferenceStandardConcentrationRss != null && response.ReferenceStandardConcentrationRss.Any())
            {
                asset.ReferenceStandardConcentrations ??= new List<ReferenceStandardConcentration>();
                
                await ReferenceStandardConcentrationRs.UpsertFromResponses(
                    response.ReferenceStandardConcentrationRss,
                    asset.ReferenceStandardConcentrations.ToList(),
                    asset,  // Pass the parent asset object
                    context);
            }
        }
        
        // NO SaveChanges here - let AdminService handle it in a single transaction
    }

    public static ValidationResult Validate(PurchasedReagentLabAssetRs assetRs, List<PurchasedReagentLabAssetRs> assetRss, int labId)
    {
        var validator = new PurchasedReagentLabAssetRsValidator(assetRss, labId);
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

public class PurchasedReagentLabAssetRsValidator : AbstractValidator<PurchasedReagentLabAssetRs>
{
    private readonly List<PurchasedReagentLabAssetRs> _assetRss;
    private readonly int _labId;

    public PurchasedReagentLabAssetRsValidator()
    {
    }

    public PurchasedReagentLabAssetRsValidator(List<PurchasedReagentLabAssetRs> assetRss, int labId)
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

        RuleFor(x => x.PurchaseOrder)
            .MaximumLength(250).WithMessage("Purchase Order cannot exceed 250 characters");

        RuleFor(x => x.Manufacturer)
            .MaximumLength(250).WithMessage("Manufacturer cannot exceed 250 characters");

        RuleFor(x => x.PartNumber)
            .MaximumLength(250).WithMessage("Part Number cannot exceed 250 characters");

        RuleFor(x => x.StandardSolvent)
            .MaximumLength(250).WithMessage("Standard Solvent cannot exceed 250 characters");

        RuleFor(x => x.ConcUoM)
            .MaximumLength(50).WithMessage("Concentration UoM cannot exceed 50 characters");

        RuleFor(x => x.QuantityUoM)
            .MaximumLength(50).WithMessage("Quantity UoM cannot exceed 50 characters");

        RuleFor(x => x.UnitSizeUoM)
            .MaximumLength(50).WithMessage("Unit Size UoM cannot exceed 50 characters");

        RuleFor(x => x.LotNumber)
            .MaximumLength(250).WithMessage("Lot Number cannot exceed 250 characters");

        RuleFor(x => x.StorageLocation)
            .MaximumLength(250).WithMessage("Storage Location cannot exceed 250 characters");

        RuleFor(x => x.StorageConditions)
            .MaximumLength(250).WithMessage("Storage Conditions cannot exceed 250 characters");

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

    private bool HasDuplicateNCTLId(PurchasedReagentLabAssetRs assetRs, IEnumerable<PurchasedReagentLabAssetRs> existingAssets)
    {
        return existingAssets.Any(x =>
            x.NCTLId == assetRs.NCTLId &&
            // Don't flag the item as a duplicate of itself when updating
            // For new items (ID <= 0) this comparison will always be false, which is correct
            x.PurchasedReagentLabAssetId != assetRs.PurchasedReagentLabAssetId);
    }
}