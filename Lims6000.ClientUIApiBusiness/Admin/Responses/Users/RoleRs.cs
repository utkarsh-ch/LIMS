using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Users;

public partial class RoleRs
{
    /// <summary>
    /// Primary key identifier (no display, not editable)
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Name of the role
    /// @validation Required, max length 256, must be unique under case insensitive.
    /// @ui Standard text input
    /// 
    /// </summary>
    [Required]
    [StringLength(256)]
    public string Name { get; set; }

    // Used by backend for concurrency check.  No display, no edit.
    // Default to null on new()
    public string? ConcurrencyStamp { get; set; }

    [JsonPropertyOrder(100)]
    public List<RoleClaimRs> RoleClaimRss { get; set; } = [];
}