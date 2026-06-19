using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using NCLims.Models.Lims6000.LabAssets;

namespace NCLims.Models.Lims6000;

public class ReagentPrepLogBatchSop : BatchSop
{
    public int LabAssetTypeId { get; set; }
    public LabAssetType LabAssetType { get; set; }
    public int ExpiryDays { get; set; }
    public DateTime EffectiveOn { get; set; }
    public ICollection<ReagentPrepLogBatch> ReagentPrepLogBatches { get; set; } = [];
    
    [NotMapped]
    public IEnumerable<ReagentLabAssetSopField> ReagentLabAssetSopFields => 
        SopFields?.OfType<ReagentLabAssetSopField>() ?? [];
}