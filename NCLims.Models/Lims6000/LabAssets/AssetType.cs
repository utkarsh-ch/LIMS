using System.ComponentModel;

namespace NCLims.Models.Lims6000.LabAssets;

public enum AssetType
{
    [Description("Purchased Reagent")]
    PurchasedReagent,
    [Description("Prepared Reagent")]
    PreparedReagent,
    [Description("Durable Asset")]
    DurableAsset
 }