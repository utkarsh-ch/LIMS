using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using NCLims.Models.Lims6000;

namespace NCLims.Models;

public class ApplicationUser : IdentityUser<int>
{
    public string EmployeeId { get; set; }
    public byte[] Signature { get; set; } 
    [StringLength(125)]
    public string FirstName { get; set; }
    [StringLength(125)]
    public string LastName { get; set; }
    [StringLength(10)]
    [Required]
    public string UserInitials { get; set; }
    public bool? Active { get; set; }
    public DateTime? LastActivateDeactivateOn { get; set; }
    public string MetrcUserKey { get; set; }
    public List<UserDoC> UserDoCs { get; set; }

    public virtual List<UserLab> UserLabs { get; set; }

    // Lab-specific roles and permissions
    public virtual ICollection<UserLabRole> UserLabRoles { get; set; }
    public virtual ICollection<UserLabPermission> UserLabPermissions { get; set; }

    [NotMapped]
    public virtual ICollection<ReplicateRequest> ReplicateRequests { get; set; }
}

public class ApplicationRole : IdentityRole<int>
{
    public virtual ICollection<UserSopField> RoleSopFields { get; set; }
    
    // Lab-specific role assignments
    public virtual ICollection<UserLabRole> UserLabRoles { get; set; }
}

public class ApplicationUserRole : IdentityUserRole<int>
{ 
}

public class ApplicationUserClaim : IdentityUserClaim<int>
{
}

public class ApplicationUserLogin : IdentityUserLogin<int>
{
}

public class ApplicationRoleClaim : IdentityRoleClaim<int>
{
}

public class ApplicationUserToken : IdentityUserToken<int>
{
}

public class UserLabRole : BaseModel
{
    // Unique constraint(UserId, LabId, RoleId)
    public int UserId { get; set; }
    public int LabId { get; set; }
    public int RoleId { get; set; }
    public DateTime GrantedDate { get; set; }
    public int? GrantedByUserId { get; set; }
    public DateTime? ExpiresDate { get; set; }
    [StringLength(250)]
    public string Notes { get; set; }

    // Navigation properties
    public virtual ApplicationUser User { get; set; }
    public virtual Lab Lab { get; set; }
    public virtual ApplicationRole Role { get; set; }
    public virtual ApplicationUser GrantedBy { get; set; }
}

public class UserLabPermission : BaseModel
{
    // Unique constraint(UserId, LabId, PermissionName)
    public int UserId { get; set; }
    public int LabId { get; set; }
    [Required]
    [StringLength(150)]
    public string PermissionName { get; set; }
    public DateTime GrantedDate { get; set; }
    public int? GrantedByUserId { get; set; }
    public DateTime? ExpiresDate { get; set; }

    // Navigation properties
    public virtual ApplicationUser User { get; set; }
    public virtual Lab Lab { get; set; }
    public virtual ApplicationUser GrantedBy { get; set; }
}