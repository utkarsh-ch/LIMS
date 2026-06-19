using Microsoft.EntityFrameworkCore;
using NCLims.Models.Lims6000.LabAssets;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Lab_Assets;

/// <summary>
/// Response model for reference standard concentrations
/// </summary>
public class ReferenceStandardConcentrationRs
{
    /// <summary>
    /// Primary key identifier, no display, no edit
    /// </summary>
    public int ReferenceStandardConcentrationId { get; set; }
    /// <summary>
    /// Foreign key to parent.  No display, no edit.
    /// </summary>
    public int PurchasedReagentLabAssetId { get; set; }

    /// <summary>
    /// Foreign key to compound.  No display, no edit.
    /// </summary>
    public int ReferenceStandardCompoundId { get; set; }

    /// <summary>
    /// For display only, no edit.
    /// </summary>
    public string StandardCas { get; set; }

    /// <summary>
    /// Compound name for display purposes, no edit.
    /// </summary>
    public string StandardCompound { get; set; } = string.Empty;
    /// <summary>
    /// For display only, no edit.
    /// </summary>
    public string TargetCas { get; set; }
    /// <summary>
    /// For display only, no edit.
    /// </summary>
    public string TargetCompound { get; set; }

    /// <summary>
    /// For display only, no edit.
    /// </summary>
    public string? UnitsOfMeasure { get; set; }

    /// <summary>
    /// Chromatographic purity percentage
    /// </summary>
    public double? ChromatographicPurity { get; set; }

    /// <summary>
    /// Measured concentration value
    /// </summary>
    public double? MeasuredConcentration { get; set; }

    // For soft delete.  Set to true on new().
    public bool Active { get; set; }

    /// <summary>
    /// Upserts reference standard concentrations from response data
    /// </summary>
    public static async Task UpsertFromResponses(
        List<ReferenceStandardConcentrationRs> responses,
        List<ReferenceStandardConcentration> existingConcentrations,
        PurchasedReagentLabAsset parentAsset,
        NCLims.Data.NCLimsContext context)
    {
        var existingIds = existingConcentrations.Select(ec => ec.Id).ToHashSet();
        var incomingIds = responses.Where(r => r.ReferenceStandardConcentrationId > 0)
            .Select(r => r.ReferenceStandardConcentrationId).ToHashSet();

        // Process each response
        foreach (var response in responses)
        {
            ReferenceStandardConcentration concentration;
            
            if (response.ReferenceStandardConcentrationId <= 0)  // Fixed: check correct ID
            {
                // New concentration
                concentration = new ReferenceStandardConcentration();
                parentAsset.ReferenceStandardConcentrations.Add(concentration);
                context.ReferenceStandardConcentrations.Add(concentration);
            }
            else
            {
                // Existing concentration
                concentration = existingConcentrations
                    .SingleOrDefault(ec => ec.Id == response.ReferenceStandardConcentrationId);
                if (concentration == null)
                {
                    throw new KeyNotFoundException($"ReferenceStandardConcentration {response.ReferenceStandardConcentrationId} not found");
                }
            }

            // Update properties
            concentration.ChromatographicPurity = response.ChromatographicPurity;
            concentration.MeasuredConcentration = response.MeasuredConcentration;
            concentration.ReferenceStandardCompoundId = response.ReferenceStandardCompoundId;
            concentration.Active = response.Active;
            
        }

        // Remove concentrations that were not included in the response
        var idsToRemove = existingIds.Except(incomingIds);
        foreach (var idToRemove in idsToRemove)
        {
            var concentrationToRemove = existingConcentrations.Single(ec => ec.Id == idToRemove);
            context.ReferenceStandardConcentrations.Remove(concentrationToRemove);
        }
    }
}