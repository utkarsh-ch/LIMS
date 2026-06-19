using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models.Lims6000.Analytical;

public class AnalyticalBatchSopAnalyte : BaseModel
{
    public int AnalyteId { get; set; }
    public Analyte Analyte { get; set; }
    public bool Computed { get; set; }
    [StringLength(4096)]
    public bool ComputeAggregateAnalyte { get; set; }
    public bool IsInternalStandard { get; set; }
    public int WarningStd { get; set; }
    public int ConfidenceStd { get; set; }
    public int TestStd { get; set; }
    public int? AnalystDisplayOrder { get; set; }
    public int AnalyticalBatchSopId { get; set; }
    public AnalyticalBatchSop AnalyticalBatchSop { get; set; }

    public ICollection<AnalyticalBatchSampleAnalyteResult> AnalyticalBatchSampleAnalyteResults { get; set; } =
        new List<AnalyticalBatchSampleAnalyteResult>();

    public ICollection<ComputedAnalyteConstituent> ComputedAnalyteConstituents { get; set; } =
        new List<ComputedAnalyteConstituent>();
}