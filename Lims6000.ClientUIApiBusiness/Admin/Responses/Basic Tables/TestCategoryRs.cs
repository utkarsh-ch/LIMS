using System.ComponentModel.DataAnnotations;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Basic_Tables;

public partial class TestCategoryRs
{
    // Primary Key.  No display, no edit.
    public int TestCategoryId { get; set; }

    // @validation unique constraint(Name, StateId)
    [Required]
    [StringLength(50)]
    public string? Name { get; set; }
    [StringLength(250)]
    public string? Description { get; set; }

    // @validation unique constraint(Name, StateId)
    // No display, no edit.
    public int StateId { get; set; }
    public int? CcTestPackageId { get; set; }

    // Default to true on new()
    public bool Active { get; set; } = true;
}