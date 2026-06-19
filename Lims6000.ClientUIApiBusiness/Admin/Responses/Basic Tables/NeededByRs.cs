using System.ComponentModel.DataAnnotations;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Basic_Tables;

public partial class NeededByRs
{
    // Primary Key. No display, no edit.
    public int NeededById { get; set; }

    // Dropdown control. Choices come from AdminSelectors.TestCategoryTypes.
    [Required]
    public int? TestCategoryId { get; set; }

    public bool? MicroSelected { get; set; }

    // DropDown control. Choices come from AdminSelectors.DayOfWeeks
    [Required]
    [StringLength(10)]
    public string? ReceivedDow { get; set; }

    // DropDown control. Choices come from AdminSelectors.DayOfWeeks
    [Required]
    [StringLength(10)]
    public string? NeededByDow { get; set; }

    // Format must be H:mm or HH:mm.
    [Required]
    [StringLength(5)]
    public string? NeededByTime { get; set; }

    // Lab Context. Set to Lab Context LabId on new()
    public int LabId { get; set; }

}