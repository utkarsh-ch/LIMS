using Lims6000.ClientUIApiBusiness.Admin.Responses.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Auth;

public class UserAuthorizationService : IUserAuthorizationService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly INCLimsContextFactory _ctxFactory;

    public UserAuthorizationService(
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        INCLimsContextFactory ctxFactory)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _ctxFactory = ctxFactory;
    }

    public async Task<UserAuthenticationRs> GetUserAuthenticationInfoAsync(ApplicationUser user)
    {
        if (user == null) throw new ArgumentNullException(nameof(user));

        await using var ctx = _ctxFactory.Create;

        // Get user response
        var userRs = new UserRs
        {
            UserId = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            TwoFactorEnabled = user.TwoFactorEnabled,
            LockoutEnd = user.LockoutEnd,
            AccessFailedCount = user.AccessFailedCount,
            ConcurrencyStamp = user.ConcurrencyStamp,
            EmployeeId = user.EmployeeId,
            Signature = user.Signature,
            FirstName = user.FirstName,
            LastName = user.LastName,
            UserInitials = user.UserInitials,
            Active = user.Active ?? true,
            LastActivateDeactivateOn = user.LastActivateDeactivateOn,
            MetrcUserKey = user.MetrcUserKey
        };

        // Get global roles from Identity
        var roleNames = await _userManager.GetRolesAsync(user);
        var globalRoles = new List<RoleRs>();

        foreach (var roleName in roleNames)
        {
            var role = await _roleManager.FindByNameAsync(roleName);
            if (role != null)
            {
                var roleClaims = await _roleManager.GetClaimsAsync(role);
                globalRoles.Add(new RoleRs
                {
                    Id = role.Id,
                    Name = role.Name,
                    RoleClaimRss = roleClaims.Select(c => new RoleClaimRs
                    {
                        ClaimType = c.Type,
                        ClaimValue = c.Value
                    }).ToList()
                });
            }
        }

        // Get user claims
        var userClaims = new List<UserClaimRs>();
        try
        {
            var claims = await _userManager.GetClaimsAsync(user);
            userClaims = claims.Select((c, index) => new UserClaimRs
            {
                Id = 0, // Since these come from Identity, we don't have the actual ID
                UserId = user.Id,
                ClaimType = c.Type,
                ClaimValue = c.Value
            }).ToList();
        }
        catch (Exception ex)
        {
            // Log the exception if needed - likely due to null claim values in database
            userClaims = new List<UserClaimRs>();
        }

        // Add user claims to the UserRs object
        userRs.UserClaims = userClaims;

        // Get available labs
        var userLabQuery = ctx.UserLabs
            .Where(ul => ul.AspNetUserId == user.Id);
        var availableLabs = await UserLabRs.FetchUeUserLabRss(userLabQuery);

        return new UserAuthenticationRs
        {
            User = userRs,
            GlobalRoles = globalRoles,
            UserClaims = userClaims,
            AvailableLabs = availableLabs
        };
    }

    public async Task<UserLabAuthorizationRs> GetUserLabAuthorizationAsync(int userId, int labId)
    {
        await using var ctx = _ctxFactory.Create;

        // Verify user has access to the lab
        var hasAccess = await UserHasAccessToLabAsync(userId, labId);
        if (!hasAccess)
        {
            throw new UnauthorizedAccessException($"User {userId} does not have access to lab {labId}");
        }

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            throw new ArgumentException($"User {userId} not found");
        }

        // Get global roles from Identity
        var roleNames = await _userManager.GetRolesAsync(user);
        var globalRoles = new List<RoleRs>();

        foreach (var roleName in roleNames)
        {
            var role = await _roleManager.FindByNameAsync(roleName);
            if (role != null)
            {
                var roleClaims = await _roleManager.GetClaimsAsync(role);
                globalRoles.Add(new RoleRs
                {
                    Id = role.Id,
                    Name = role.Name,
                    RoleClaimRss = roleClaims.Select(c => new RoleClaimRs
                    {
                        ClaimType = c.Type,
                        ClaimValue = c.Value
                    }).ToList()
                });
            }
        }

        // Get lab-specific roles
        var userLabRoles = await ctx.UserLabRoles
            .Include(ulr => ulr.Role)
            .Where(ulr => ulr.UserId == userId && ulr.LabId == labId)
            .Where(ulr => ulr.ExpiresDate == null || ulr.ExpiresDate > DateTime.UtcNow)
            .ToListAsync();

        var labRoles = new List<UserLabRoleRs>();
        foreach (var userLabRole in userLabRoles)
        {
            // Get role claims using RoleManager
            var roleClaims = await _roleManager.GetClaimsAsync(userLabRole.Role);
            
            labRoles.Add(new UserLabRoleRs
            {
                Id = userLabRole.RoleId,
                Name = userLabRole.Role.Name,
                LabId = userLabRole.LabId,
                UserId = userLabRole.UserId,
                RoleClaimRss = roleClaims.Select(c => new RoleClaimRs
                {
                    ClaimType = c.Type,
                    ClaimValue = c.Value
                }).ToList()
            });
        }

        // Get lab-specific permissions
        var labPermissions = await ctx.UserLabPermissions
            .Where(ulp => ulp.UserId == userId && ulp.LabId == labId)
            .Where(ulp => ulp.ExpiresDate == null || ulp.ExpiresDate > DateTime.UtcNow)
            .Select(ulp => new UserLabPermissionRs
            {
                Id = ulp.Id,
                UserId = ulp.UserId,
                LabId = ulp.LabId,
                PermissionName = ulp.PermissionName,
                GrantedDate = ulp.GrantedDate,
                ExpiresDate = ulp.ExpiresDate
            })
            .ToListAsync();

        // Calculate effective permissions
        var effectivePermissions = await GetUserPermissionsInLabAsync(userId, labId);

        return new UserLabAuthorizationRs
        {
            UserId = userId,
            LabId = labId,
            GlobalRoles = globalRoles,
            LabRoles = labRoles,
            LabPermissions = labPermissions,
            EffectivePermissions = effectivePermissions
        };
    }

    public async Task<bool> UserHasPermissionInLabAsync(int userId, int labId, string permissionName)
    {
        var permissions = await GetUserPermissionsInLabAsync(userId, labId);
        return permissions.Contains(permissionName, StringComparer.OrdinalIgnoreCase);
    }

    public async Task<bool> UserHasRoleInLabAsync(int userId, int labId, string roleName)
    {
        await using var ctx = _ctxFactory.Create;

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return false;

        // Check global roles first
        var globalRoles = await _userManager.GetRolesAsync(user);
        if (globalRoles.Contains(roleName, StringComparer.OrdinalIgnoreCase))
            return true;

        // Check lab-specific roles
        var hasLabRole = await ctx.UserLabRoles
            .AnyAsync(ulr => ulr.UserId == userId && 
                           ulr.LabId == labId && 
                           ulr.Role.Name == roleName &&
                           (ulr.ExpiresDate == null || ulr.ExpiresDate > DateTime.UtcNow));

        return hasLabRole;
    }

    public async Task<bool> UserHasAccessToLabAsync(int userId, int labId)
    {
        await using var ctx = _ctxFactory.Create;
        return await ctx.UserLabs.AnyAsync(ul => ul.AspNetUserId == userId && ul.LabId == labId);
    }

    public async Task<List<string>> GetUserPermissionsInLabAsync(int userId, int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var permissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return permissions.ToList();

        // 1. Get permissions from global roles
        var globalRoleNames = await _userManager.GetRolesAsync(user);
        foreach (var roleName in globalRoleNames)
        {
            var role = await _roleManager.FindByNameAsync(roleName);
            if (role != null)
            {
                var roleClaims = await _roleManager.GetClaimsAsync(role);
                foreach (var claim in roleClaims)
                {
                    permissions.Add(claim.Value);
                }
            }
        }

        // 2. Get permissions from lab-specific roles
        var userLabRoles = await ctx.UserLabRoles
            .Include(ulr => ulr.Role)
            .Where(ulr => ulr.UserId == userId && ulr.LabId == labId)
            .Where(ulr => ulr.ExpiresDate == null || ulr.ExpiresDate > DateTime.UtcNow)
            .ToListAsync();

        foreach (var userLabRole in userLabRoles)
        {
            var roleClaims = await _roleManager.GetClaimsAsync(userLabRole.Role);
            foreach (var claim in roleClaims)
            {
                permissions.Add(claim.Value);
            }
        }

        // 3. Get direct lab permissions
        var directPermissions = await ctx.UserLabPermissions
            .Where(ulp => ulp.UserId == userId && ulp.LabId == labId)
            .Where(ulp => ulp.ExpiresDate == null || ulp.ExpiresDate > DateTime.UtcNow)
            .Select(ulp => ulp.PermissionName)
            .ToListAsync();

        foreach (var permission in directPermissions)
        {
            permissions.Add(permission);
        }

        return permissions.ToList();
    }
}