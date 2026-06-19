using System.Text.Json.Serialization;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.AnalyticalBatchSops;

public partial class ComputedAnalyteConstituentRs
{
    // Primary Key.  No display, no edit.
    public int ComputedAnalyteConstituentId { get; set; }
    // Foreign key to parent.  No display, no edit.
    // @validation: unique-combination: AnalyticalBatchSopAnalyteId, AnalyteId
    public int AnalyticalBatchSopAnalyteId { get; set; }
    // Dropdown control.  Use AdminSelectors.Compounds.
    // @validation: unique-combination: AnalyticalBatchSopAnalyteId, AnalyteId
    public int AnalyteId { get; set; }
    [JsonIgnore]
    public string? Cas { get; set; }
}