using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Basic_Tables;

// This is a deletable table.  Rows can be hard-deleted in the UI.
public partial class NavMenuItemRs
{
    // Primary key.  No display, no edit.
    [JsonPropertyName("navMenuItemId")]
    public int NavMenuItemId { get; set; }
    // Foreign Key to parent.  No display, no edit.
    [JsonPropertyName("parentNavMenuItemId")]
    public int? ParentNavMenuItemId { get; set; }

    // Combobox control.  Choices come from AdminSelectors.NavMenuKeys.
    [Required]
    [JsonPropertyName("menuKey")]
    public string? MenuKey { get; set; }

    // @validation:  Unique constraint(Name, LabId)
    [Required]
    [StringLength(50)]
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    // @validation:  Unique constraint(Slug, LabId)
    [Required]
    [StringLength(50)]
    [JsonPropertyName("slug")]
    public string? Slug { get; set; }
    [StringLength(250)]
    [JsonPropertyName("url")]
    public string? Url { get; set; }
    [StringLength(250)]
    [JsonPropertyName("urlArgs")]
    public string? UrlArgs { get; set; }


    [StringLength(500)]
    [JsonPropertyName("icon")]
    public string? Icon { get; set; }
    [Required]
    [JsonPropertyName("order")]
    public int? Order { get; set; }

    [StringLength(250)]
    [JsonPropertyName("specialProcessingMethod")]
    public string? SpecialProcessingMethod { get; set; }
    [StringLength(500)]
    [JsonPropertyName("specialProcessingArgs")]
    public string? SpecialProcessingArgs { get; set; }

    [Required]
    [StringLength(250)]
    [JsonPropertyName("pageTitle")]
    public string? PageTitle { get; set; }

    // @validation:  Unique constraint(Slug, LabId)
    // @validation:  Unique constraint(Name, LabId)
    // Set to lab contexts LabId on new()
    [Required]
    [JsonPropertyName("labId")]
    public int LabId { get; set; }

    [JsonPropertyName("childItems")]
    public List<NavMenuItemRs> ChildItems { get; set; } = [];
}