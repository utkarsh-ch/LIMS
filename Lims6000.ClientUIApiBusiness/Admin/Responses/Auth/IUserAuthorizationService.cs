using Lims6000.ClientUIApiBusiness.Admin.Responses.Users;
using NCLims.Models;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Auth;

public interface IUserAuthorizationService
{
    // For JWT Login - get user info with global roles
    Task<UserAuthenticationRs> GetUserAuthenticationInfoAsync(ApplicationUser user);
    
    // For getting lab-specific roles and permissions
    Task<UserLabAuthorizationRs> GetUserLabAuthorizationAsync(int userId, int labId);
    
    // Permission checking methods
    Task<bool> UserHasPermissionInLabAsync(int userId, int labId, string permissionName);
    Task<bool> UserHasRoleInLabAsync(int userId, int labId, string roleName);
    Task<bool> UserHasAccessToLabAsync(int userId, int labId);
    
    // Get all permissions for a user in a specific lab (combines global roles and lab-specific)
    Task<List<string>> GetUserPermissionsInLabAsync(int userId, int labId);
}

// Response class for login
public class UserAuthenticationRs
{
    public UserRs User { get; set; }
    public List<RoleRs> GlobalRoles { get; set; }
    public List<UserClaimRs> UserClaims { get; set; }
    public List<UserLabRs> AvailableLabs { get; set; }
}

// Response class for lab-specific authorization
public class UserLabAuthorizationRs
{
    public int UserId { get; set; }
    public int LabId { get; set; }
    public List<RoleRs> GlobalRoles { get; set; }
    public List<UserLabRoleRs> LabRoles { get; set; }
    public List<UserLabPermissionRs> LabPermissions { get; set; }
    public List<string> EffectivePermissions { get; set; } // Combined list of all permissions
}