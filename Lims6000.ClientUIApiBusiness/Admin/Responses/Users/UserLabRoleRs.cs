using System.ComponentModel.DataAnnotations;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Users;

public class UserLabRoleRs : RoleRs
{
    // Display using AdminSelectors.Labs
    [Required]
    public int? LabId { get; set; }
    [Required]
    public int? UserId { get; set; }
    
    /// <summary>
    /// Foreign key to AspNetRoles table
    /// </summary>
    public int? RoleId { get; set; }
}