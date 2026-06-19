using System;

namespace NCLims.Business.Lims6000.LabAssets;

public class ReagentPrepLogBatchSopVm
{
    public int PrepLogBatchSopId { get; set; }
    public string PrepLogBatchSopName { get; set; }
    public string Sop { get; set; }
    public string SopVersion { get; set; }
    public DateTime SopEffectiveDate { get; set; }
    public int PreparedReagentLabAssetTypeId { get; set; }
    public string PreparedReagentLabAssetCategory { get; set; }
    public string PreparedReagentLabAssetSubCategory { get; set; }
    public string PreparedReagentLabAssetSubSubCategory { get; set; }

    public int PrepLogBatchId { get; set; }
    public int PregaredReagentLabAssetId { get; set; }
    public string PreparedReagentLabAssetNCTLId { get; set; }
    public int ApplicationUserId { get; set; }
}

