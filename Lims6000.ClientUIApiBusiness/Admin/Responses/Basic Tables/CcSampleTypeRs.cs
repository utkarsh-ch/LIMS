using System.ComponentModel.DataAnnotations;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Basic_Tables;

public partial class CcSampleTypeRs
{
    // Primary Key.  No display, no edit.
    public int CcSampleTypeId { get; set; }
    // Foreign key.  No display, no edit.
    public int CategoryId { get; set; }
    [Required]
    [StringLength(150)]
    public string Name { get; set; }
}