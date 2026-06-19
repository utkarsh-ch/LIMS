using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NCLims.Models.Lims6000.LabAssets;

public class LabAssetVendor : BaseModel
{
    [StringLength(250)]
    public string Name { get; set; }
    [StringLength(250)]
    public string Address1 { get; set; }
    [StringLength(250)]
    public string Address2 { get; set; }
    [StringLength(250)]
    public string City { get; set; }
    [StringLength(250)]
    public string State { get; set; }
    [StringLength(250)]
    public string PostalCode { get; set; }
    [StringLength(250)]
    public string Country { get; set; }
    [StringLength(250)]
    public string Phone { get; set; }
    [StringLength(250)]
    public string Fax { get; set; }
    [StringLength(250)]
    public string ContactName { get; set; }
    [StringLength(250)]
    public string Email { get; set; }
    [StringLength(250)]
    public string Website { get; set; }
    [Column(TypeName = "nvarchar(50)")]
    public LabAssetVendorStatus Status { get; set; }

    public int LabId { get; set; }
    public Lab Lab { get; set; }
}

public enum LabAssetVendorStatus
{
    [Description("Approved")]
    Approved,
    [Description("Pending Approval")]
    PendingApproval,
    [Description("Marked Inactive")]
    MarkedInactive,
    [Description("Probationary")]
    Probationary,
    [Description("Unapproved")]
    Unapproved,
    [Description("Indeterminate")]
    Indeterminate
}