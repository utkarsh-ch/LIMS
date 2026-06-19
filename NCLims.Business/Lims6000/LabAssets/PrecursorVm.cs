namespace NCLims.Business.Lims6000.LabAssets;

public class PrecursorVm
{
    public int PurchasedReagentId { get; set; }
    public string NCTLId { get; set; }
    public int LabAssetTypeId { get; set; }
    public string LabAssetTypeName { get; set; }
    public string LabAssetTypeSpecification { get; set; }
}