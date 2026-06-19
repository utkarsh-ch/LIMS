using System.ComponentModel.DataAnnotations;

namespace Lims6000.ClientUIApiBusiness.Requests;

// Note: CannabinoidResultsRequest removed - using simple GET endpoint for read-only display

public class CannabinoidAnalyteUpdateRequest
{
    [Required]
    public int SampleAssayId { get; set; }
    
    [Required]
    public int AnalyteId { get; set; }
    
    public decimal? ManualResult { get; set; }
    
    public string? Notes { get; set; }
}