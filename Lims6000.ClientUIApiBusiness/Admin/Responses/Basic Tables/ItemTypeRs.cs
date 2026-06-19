using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Basic_Tables;

public partial class ItemTypeRs
{
    // Primary Key.  No display, no edit.
    public int ItemTypeId { get; set; }
    [Required]
    [StringLength(250)]
    public string Name { get; set; }
    // Part of Lab Context. No display, no edit. Set to default of 2 on new()
    [Required]
    public int? StateId { get; set; } = 2;
    [Required]
    public bool? ReportPercent { get; set; }
    // Set to true on new().
    public bool Active { get; set; } = true;

    [JsonPropertyOrder(100)]
    public List<ItemCategoryRs> ItemCategories { get; set; } = [];

}