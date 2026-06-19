using System.ComponentModel.DataAnnotations;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.PrepBatchSops;

public partial class ManifestSamplePrepBatchSopRs
{
    // Primary Key, no display, not editable.
    [Required]
    public int ManifestSamplePrepBatchSopId { get; set; }
    // No display, not editable.
    [Required]
    public int BatchSopId { get; set; }
    // Dropdown populated with AdminSelectors.ManifestSampleTypeItems.
    [Required]
    public int? ManifestSampleTypeId { get; set; }
    // Dropdown populated with AdminSelectors.PanelGroupItems.
    [Required]
    public int? AssayId { get; set; }
    // Display only. Not editable.
    public string AssayNames { get; set; }

    // ISO 8601 format is the default for System.Text.Json
    [Required]
    public DateTime? EffectiveDate { get; set; } = DateTime.MaxValue;

}