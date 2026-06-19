namespace NCLims.Models.Lims6000.LabAssets;

// disc = "prep"
public class PreparedReagentLabAsset : ReagentLabAsset
{
    public ReagentPrepLogBatch ReagentPrepLogBatch { get; set; }
}