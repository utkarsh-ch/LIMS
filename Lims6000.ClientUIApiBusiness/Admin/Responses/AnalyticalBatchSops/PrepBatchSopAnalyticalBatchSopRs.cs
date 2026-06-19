using System.ComponentModel.DataAnnotations;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.AnalyticalBatchSops;

public partial class PrepBatchSopAnalyticalBatchSopRs
{
    // Primary key.  No display, no edit.
    public int PrepBatchSopAnalyticalBatchSopId { get; set; }

    // DropDown control.  Choices come from AdminSelectors.PrepBatchSops.
    [Required]
    public int? PrepBatchSopId { get; set; }

    // DropDown control.  Choices come from AdminSelectors.AnalyticalBatchSops.
    [Required] 
    public int? AnalyticalBatchSopId { get; set; }

    // Display Date only.
    [Required]
    public DateTime? EffectiveDate { get; set; } = DateTime.MaxValue;
}