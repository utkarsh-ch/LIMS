using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Lims6000.ClientUIApiBusiness.Admin.Responses.Auth;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Users;

public partial class UserRs
{
    // User Primary Key
    public int UserId { get; set; }
    // Unique constraint(UserName.ToUpper())
    [Required]
    [StringLength(125)]
    public  string? UserName { get; set; }
    // Unique constraint(Email.ToUpper)
    [Required]
    [StringLength(125)]
    public string? Email { get; set; }
    [StringLength(125)]
    public string? PhoneNumber { get; set; }
    // Set to false on new().
    [Required] 
    public bool TwoFactorEnabled { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }
    // Set to 0 on new()
    [Required]
    public int? AccessFailedCount { get; set; }
    // For concurrency checking on the backend. No display, no edit.
    public string? ConcurrencyStamp { get; set; }

    public string EmployeeId { get; set; }
    public byte[] Signature { get; set; }

    [Required]
    [StringLength(125)]
    public string FirstName { get; set; }
    [Required]
    [StringLength(125)]
    public string LastName { get; set; }
    [StringLength(10)]
    [Required]
    public string UserInitials { get; set; }
    // Set to true on new()
    public bool Active { get; set; }
    public DateTime? LastActivateDeactivateOn { get; set; }
    [StringLength(125)]
    public string MetrcUserKey { get; set; }

    [JsonPropertyOrder(100)]
    public virtual List<UserLabRs> UserLabRss { get; set; }

    [JsonPropertyOrder(110)]
    // Lab-specific roles and permissions
    public virtual List<UserLabRoleRs> UserLabRoleRss { get; set; }

    [JsonPropertyOrder(120)]
    public virtual ICollection<UserLabPermissionRs> UserLabPermissionRss { get; set; }
    
    [JsonPropertyOrder(130)]
    // Global user claims
    public virtual List<UserClaimRs> UserClaims { get; set; }

    [JsonPropertyOrder(140)]
    // Global user roles (from AspNetUserRoles)
    public virtual List<UserRoleRs> UserRoles { get; set; }

}