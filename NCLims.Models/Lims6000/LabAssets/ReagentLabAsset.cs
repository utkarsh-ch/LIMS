using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace NCLims.Models.Lims6000.LabAssets;

public abstract class ReagentLabAsset : LabAsset
{
    [Column(TypeName = "nvarchar(50)")]
    public ReagentDisposition Status { get; set; }
    public DateTime? ExpiresOn { get; set; }
}

public enum ReagentDisposition
{
    [Description("In Use")]
    InUse,
    [Description("Depleted")]
    Depleted,
    [Description("Expired")]
    Expired,
    [Description("Discarded")]
    Discarded,
    [Description("Quarantined")]
    Quarantined,
    [Description("Pending")]
    Pending
}