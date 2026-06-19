#nullable enable
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models.Lims6000;

public class SopAnalysisReviewComponent : EffectiveDateBaseModel
{
    public required int AnalyticalBatchSopId { get; set; }
    [StringLength(150)]
    public required string ComponentName { get; set; }
    [StringLength(150)]
    public required string DisplayName {get; set; }
    [StringLength(150)]
    public string? Parameter { get; set; }
    [StringLength(150)]
    public string? Collection { get; set; }
    
    public virtual AnalyticalBatchSop AnalyticalBatchSop { get; set; }
}
