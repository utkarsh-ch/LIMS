using System.ComponentModel.DataAnnotations;

namespace NCLims.Models.Lims6000.Analytical;

public class ComputedAnalyteConstituent : BaseModel
{
    [Required]
    [StringLength(150)]
    public string Cas { get; set; }
    public double Weight { get; set; }
    public int AnalyticalBatchSopAnalyteId { get; set; }
    public AnalyticalBatchSopAnalyte AnalyticalBatchSopAnalyte { get; set; }
}