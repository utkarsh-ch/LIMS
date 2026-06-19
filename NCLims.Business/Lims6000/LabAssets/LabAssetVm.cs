using NCLims.Models.Lims6000.LabAssets;

namespace NCLims.Business.Lims6000.LabAssets;

public abstract class LabAssetVm
{
    public int Id { get; set; }
    public string NCTLId { get; set; }
    public bool Active { get; set; } = true;
    public bool UseInBatch { get; set; }

    protected void UpdateLabAsset(LabAsset model)
    {
        model.NCTLId = NCTLId;
        model.Active = Active;
    }
}