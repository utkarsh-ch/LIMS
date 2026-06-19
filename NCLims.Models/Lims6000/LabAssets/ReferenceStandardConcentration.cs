namespace NCLims.Models.Lims6000.LabAssets;

public class ReferenceStandardConcentration : BaseModel
{
    public int PurchasedReagentLabAssetId { get; set; }
    public PurchasedReagentLabAsset PurchasedReagentLabAsset { get; set; }
    public int ReferenceStandardCompoundId { get; set; }
    public ReferenceStandardCompound ReferenceStandardCompound { get; set; }
    public double? ChromatographicPurity { get; set; }
    public double? MeasuredConcentration { get; set; }
}