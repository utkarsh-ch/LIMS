using System;
using NCLims.Models.DTOs;
using NCLims.Models.Lims6000.LabAssets;
using NCLims.Utilities.EnumOps;

namespace NCLims.Business.Lims6000.LabAssets;

public abstract class ReagentLabAssetVm : LabAssetVm
{
    public string Status { get; set; }
    public DateTime? ExpiresOn { get; set; }
    public SelectorVm ReagentDispositionSelector { get; set; }

    protected void UpdateLabAsset(ReagentLabAsset model)
    {
        // model.Status = Status.ToEnum<ReagentDisposition>(ReagentDisposition.Depleted);
        model.Status = string.IsNullOrEmpty(Status) ? ReagentDisposition.Depleted : Status.FromDescription<ReagentDisposition>();
        model.ExpiresOn = ExpiresOn;
        base.UpdateLabAsset(model);
    }
}