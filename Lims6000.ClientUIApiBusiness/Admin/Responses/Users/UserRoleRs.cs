using System.ComponentModel.DataAnnotations;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Users;

/// <summary>
/// User role definition for global roles from AspNetUserRoles
/// 
/// Represents a global role assigned to a user from the Identity system.
/// </summary>
public class UserRoleRs
{
    /// <summary>
    /// User ID (foreign key)
    /// </summary>
    [Required]
    public int UserId { get; set; }

    /// <summary>
    /// Role ID (foreign key to AspNetRoles)
    /// </summary>
    [Required]
    public int RoleId { get; set; }

    /// <summary>
    /// Role name
    /// </summary>
    [Required]
    [StringLength(256)]
    public string RoleName { get; set; }
}