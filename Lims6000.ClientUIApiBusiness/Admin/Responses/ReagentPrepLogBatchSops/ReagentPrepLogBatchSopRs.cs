using System.ComponentModel.DataAnnotations;
using Lims6000.ClientUIApiBusiness.Admin.Responses.BatchSops;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.ReagentPrepLogBatchSops;

public partial class ReagentPrepLogBatchSopRs : BatchSopRs
{
    public int ReagentPrepLogBatchSopId { get; set; }
    [Required] public int? LabAssetTypeId { get; set; }
    [Required] public int? ExpiryDays { get; set; }
    [Required] public DateTime? EffectiveOn { get; set; }
}
    
