using System.ComponentModel.DataAnnotations;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Users;

public partial class UserLabPermissionRs
{
    // Primary key.  No edit, no display
    public int Id { get; set; }
    // Foreign key to User.  Control can use AdminSelectors.AllUsers
    [Required]
    public int? UserId { get; set; }
    // Foreign key to Lab.  Control can use AdminSelectors.Labs
    [Required]
    public int? LabId { get; set; }
    [Required]
    [StringLength(150)]
    public string? PermissionName { get; set; }
    // Format MM/dd/yyyy
    public DateTime? GrantedDate { get; set; }
    // Format MM/dd/yyyy
    public DateTime? ExpiresDate { get; set; }
    
}