using Lims6000.ClientUIApiBusiness.Admin.Responses.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models;
using System.Security.Claims;

namespace Lims6000.ClientUIApiBusiness.Admin;

public interface IUserAdminService
{
    Task<List<RoleRs>> FetchRoleRss();
    Task<List<RoleRs>> UpsertRoleRss(List<RoleRs> responses);
    Task<List<RoleRs>> DeleteRoleRss(int roleId);
    Task<List<UserRs>> FetchUserRss(int labId);
    Task<UserRs> UpsertUserRss(UserRs response); // Now saves user + claims + roles using Identity
    Task<UserRs> UpsertUserLabDetailsRss(UserRs response, int labId); // Saves lab-specific data
    Task<List<UserLabPermissionRs>> FetchUserLabPermissionRss(int labId);
    Task<List<UserLabPermissionRs>> UpsertUserLabPermissionRss(List<UserLabPermissionRs> responses, int labId);
    
}

public class UserAdminService : IUserAdminService
{
    private readonly INCLimsContextFactory _ctxFactory;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;

    public UserAdminService(
        INCLimsContextFactory ctxFactory,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager)
    {
        _ctxFactory = ctxFactory;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<List<RoleRs>> FetchRoleRss()
    {
        // Get all roles using RoleManager
        var roles = await _roleManager.Roles.ToListAsync();
        
        var roleRsList = new List<RoleRs>();
        
        foreach (var role in roles)
        {
            // Get claims for each role using RoleManager
            var claims = await _roleManager.GetClaimsAsync(role);
            
            var roleRs = new RoleRs
            {
                Id = role.Id,
                Name = role.Name,
                ConcurrencyStamp = role.ConcurrencyStamp,
                RoleClaimRss = claims.Select((claim, index) => new RoleClaimRs
                {
                    RoleClaimId = index + 1, // Identity doesn't expose claim IDs directly
                    RoleId = role.Id,
                    ClaimType = claim.Type,
                    ClaimValue = claim.Value
                }).ToList()
            };
            
            roleRsList.Add(roleRs);
        }
        
        return roleRsList;
    }

    public async Task<List<RoleRs>> UpsertRoleRss(List<RoleRs> responses)
    {
        if (responses == null) throw new ArgumentNullException(nameof(responses));

        // Validate all responses first
        var allResponsesForValidation = await FetchRoleRss();
        foreach (var response in responses)
        {
            var validationResult = RoleRs.Validate(response, allResponsesForValidation);
            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new InvalidOperationException($"Validation failed for Role: {errors}");
            }
        }


        // Process role operations using Identity service (add and update only)
        foreach (var response in responses)
        {
            ApplicationRole role;
            if (response.Id == 0)
            {
                // New role - use Identity service to create
                role = new ApplicationRole { Name = response.Name };
                var result = await _roleManager.CreateAsync(role);
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException($"Failed to create role: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
            else
            {
                // Existing role - update if needed
                role = await _roleManager.FindByIdAsync(response.Id.ToString());
                if (role == null)
                {
                    throw new InvalidOperationException($"Role with ID {response.Id} not found");
                }
                
                if (role.Name != response.Name)
                {
                    role.Name = response.Name;
                    role.NormalizedName = response.Name.ToUpperInvariant();
                    var result = await _roleManager.UpdateAsync(role);
                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException($"Failed to update role: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                    }
                }
            }

            // Process role claims - add new, update existing, delete missing
            if (response.RoleClaimRss != null)
            {
                // Get current claims for this role
                var currentClaims = await _roleManager.GetClaimsAsync(role);
                var submittedClaims = response.RoleClaimRss;
                
                // Remove claims that are not in the submitted list
                foreach (var currentClaim in currentClaims)
                {
                    var existsInSubmitted = submittedClaims.Any(sc => 
                        sc.ClaimType == currentClaim.Type && sc.ClaimValue == currentClaim.Value);
                        
                    if (!existsInSubmitted)
                    {
                        var removeResult = await _roleManager.RemoveClaimAsync(role, currentClaim);
                        if (!removeResult.Succeeded)
                        {
                            throw new InvalidOperationException($"Failed to remove claim: {string.Join(", ", removeResult.Errors.Select(e => e.Description))}");
                        }
                    }
                }
                
                // Add new claims that don't exist
                foreach (var submittedClaim in submittedClaims)
                {
                    var existsInCurrent = currentClaims.Any(cc => 
                        cc.Type == submittedClaim.ClaimType && cc.Value == submittedClaim.ClaimValue);
                        
                    if (!existsInCurrent && !string.IsNullOrEmpty(submittedClaim.ClaimType) && !string.IsNullOrEmpty(submittedClaim.ClaimValue))
                    {
                        var claim = new Claim(submittedClaim.ClaimType, submittedClaim.ClaimValue);
                        var addResult = await _roleManager.AddClaimAsync(role, claim);
                        if (!addResult.Succeeded)
                        {
                            throw new InvalidOperationException($"Failed to add claim: {string.Join(", ", addResult.Errors.Select(e => e.Description))}");
                        }
                    }
                }
            }
        }

        // Return updated roles with claims
        return await FetchRoleRss();
    }

    public async Task<List<RoleRs>> DeleteRoleRss(int roleId)
    {
        // Find the role to delete
        var role = await _roleManager.FindByIdAsync(roleId.ToString());
        if (role == null)
        {
            throw new InvalidOperationException($"Role with ID {roleId} not found");
        }

        // Remove all claims first
        var roleClaims = await _roleManager.GetClaimsAsync(role);
        foreach (var claim in roleClaims)
        {
            var removeClaimResult = await _roleManager.RemoveClaimAsync(role, claim);
            if (!removeClaimResult.Succeeded)
            {
                throw new InvalidOperationException($"Failed to remove claim before role deletion: {string.Join(", ", removeClaimResult.Errors.Select(e => e.Description))}");
            }
        }
        
        // Delete the role
        var deleteResult = await _roleManager.DeleteAsync(role);
        if (!deleteResult.Succeeded)
        {
            throw new InvalidOperationException($"Failed to delete role: {string.Join(", ", deleteResult.Errors.Select(e => e.Description))}");
        }

        // Return updated roles list
        return await FetchRoleRss();
    }

    public async Task<List<UserRs>> FetchUserRss(int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.Users
            .Where(u => u.UserLabs.Any(ul => ul.LabId == labId))
            .Include(u => u.UserLabs)
                .ThenInclude(ul => ul.Lab)
            .Include(u => u.UserLabRoles)
                .ThenInclude(ulr => ulr.Role)
            .Include(u => u.UserLabPermissions)
                .ThenInclude(ulp => ulp.Lab);

        var ret = await UserRs.FetchUserRs(query);
        
        // Populate UserClaims and UserRoles from Identity system
        await PopulateIdentityDataAsync(ret);
        
        return ret;
    }

    private async Task PopulateIdentityDataAsync(List<UserRs> users)
    {
        foreach (var userRs in users)
        {
            var user = await _userManager.FindByIdAsync(userRs.UserId.ToString());
            if (user != null)
            {
                // Populate UserClaims
                var claims = await _userManager.GetClaimsAsync(user);
                userRs.UserClaims = claims.Select((claim, index) => new UserClaimRs
                {
                    Id = index + 1, // Identity doesn't expose claim IDs
                    UserId = userRs.UserId,
                    ClaimType = claim.Type,
                    ClaimValue = claim.Value
                }).ToList();

                // Populate UserRoles
                var roles = await _userManager.GetRolesAsync(user);
                var roleList = new List<UserRoleRs>();
                foreach (var roleName in roles)
                {
                    var role = await _roleManager.FindByNameAsync(roleName);
                    if (role != null)
                    {
                        roleList.Add(new UserRoleRs
                        {
                            UserId = userRs.UserId,
                            RoleId = role.Id,
                            RoleName = role.Name
                        });
                    }
                }
                userRs.UserRoles = roleList;
            }
        }
    }

    public async Task<UserRs> UpsertUserRss(UserRs response)
    {
        if (response == null) throw new ArgumentNullException(nameof(response));

        // Validate for duplicates before proceeding - get all users across all labs for validation
        await using var validationCtx = _ctxFactory.Create;
        var allUsersQuery = validationCtx.Users
            .Include(u => u.UserLabs)
                .ThenInclude(ul => ul.Lab)
            .Include(u => u.UserLabRoles)
                .ThenInclude(ulr => ulr.Role)
            .Include(u => u.UserLabPermissions)
                .ThenInclude(ulp => ulp.Lab);
        
        var allUsersForValidation = await UserRs.FetchUserRs(allUsersQuery);
        await PopulateIdentityDataAsync(allUsersForValidation);
        
        var validationResult = UserRs.Validate(response, allUsersForValidation, 1);
        if (!validationResult.IsValid)
        {
            var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new InvalidOperationException($"Validation failed for User: {errors}");
        }

        ApplicationUser user;
        
        if (response.UserId == 0)
        {
            // New user - use Identity service to create
            user = new ApplicationUser
            {
                UserName = response.UserName,
                Email = response.Email,
                PhoneNumber = response.PhoneNumber,
                EmployeeId = response.EmployeeId,
                FirstName = response.FirstName,
                LastName = response.LastName,
                UserInitials = response.UserInitials,
                Active = response.Active,
                MetrcUserKey = response.MetrcUserKey
            };

            var password = "TempPassword123!"; // Default temporary password
            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Failed to create user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
        else
        {
            // Existing user - get from database and update
            user = await _userManager.FindByIdAsync(response.UserId.ToString());
            if (user == null)
            {
                throw new InvalidOperationException($"User with ID {response.UserId} not found");
            }

            // Update user properties  
            user.UserName = response.UserName;
            user.Email = response.Email;
            user.PhoneNumber = response.PhoneNumber;
            user.EmployeeId = response.EmployeeId;
            user.FirstName = response.FirstName;
            user.LastName = response.LastName;
            user.UserInitials = response.UserInitials;
            
            // Update active status and timestamp if it changed
            if (user.Active != response.Active)
            {
                user.Active = response.Active;
                user.LastActivateDeactivateOn = DateTime.UtcNow;
            }
            
            user.MetrcUserKey = response.MetrcUserKey;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Failed to update user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }

        // Handle user claims using Identity service
        if (response.UserClaims != null && response.UserClaims.Any())
        {
            // Get current claims
            var currentClaims = await _userManager.GetClaimsAsync(user);

            // Remove all existing claims
            foreach (var existingClaim in currentClaims)
            {
                var result = await _userManager.RemoveClaimAsync(user, existingClaim);
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException($"Failed to remove claim: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }

            // Add new claims from response
            foreach (var responseClaim in response.UserClaims)
            {
                if (!string.IsNullOrEmpty(responseClaim.ClaimType) && !string.IsNullOrEmpty(responseClaim.ClaimValue))
                {
                    var claim = new Claim(responseClaim.ClaimType, responseClaim.ClaimValue);
                    var result = await _userManager.AddClaimAsync(user, claim);
                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException($"Failed to add claim: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                    }
                }
            }
        }

        // Handle user roles using Identity service (global roles, not lab-specific)
        if (response.UserRoles != null && response.UserRoles.Any())
        {
            // Get current roles for the user
            var currentRoles = await _userManager.GetRolesAsync(user);

            // Remove all existing roles
            if (currentRoles.Any())
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                if (!removeResult.Succeeded)
                {
                    throw new InvalidOperationException($"Failed to remove existing roles: {string.Join(", ", removeResult.Errors.Select(e => e.Description))}");
                }
            }

            // Add new roles from response
            var newRoleNames = response.UserRoles.Where(r => !string.IsNullOrEmpty(r.RoleName)).Select(r => r.RoleName).ToList();
            if (newRoleNames.Any())
            {
                var addResult = await _userManager.AddToRolesAsync(user, newRoleNames);
                if (!addResult.Succeeded)
                {
                    throw new InvalidOperationException($"Failed to add roles: {string.Join(", ", addResult.Errors.Select(e => e.Description))}");
                }
            }
        }

        // Return updated user
        await using var ctx = _ctxFactory.Create;
        var query = ctx.Users
            .Where(u => u.Id == user.Id)
            .Include(u => u.UserLabs)
                .ThenInclude(ul => ul.Lab)
            .Include(u => u.UserLabRoles)
                .ThenInclude(ulr => ulr.Role)
            .Include(u => u.UserLabPermissions)
                .ThenInclude(ulp => ulp.Lab);

        var userRsList = await UserRs.FetchUserRs(query);
        
        // Populate UserClaims and UserRoles from Identity system
        await PopulateIdentityDataAsync(userRsList);
        
        return userRsList.FirstOrDefault() ?? throw new InvalidOperationException("Failed to retrieve saved user");
    }

    public async Task<UserRs> UpsertUserLabDetailsRss(UserRs response, int labId)
    {
        if (response == null) throw new ArgumentNullException(nameof(response));

        // Validate lab-specific data (lab permissions, roles, etc.)
        var allUsersForValidation = await FetchUserRss(labId);
        var validationResult = UserRs.Validate(response, allUsersForValidation, labId);
        if (!validationResult.IsValid)
        {
            var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new InvalidOperationException($"Validation failed for User Lab Details: {errors}");
        }

        await using var ctx = _ctxFactory.Create;
        
        // Get the user from database
        var user = await ctx.Users
            .Where(u => u.Id == response.UserId)
            .Include(u => u.UserLabs)
            .Include(u => u.UserLabRoles)
            .Include(u => u.UserLabPermissions)
            .FirstOrDefaultAsync();

        if (user == null)
        {
            throw new InvalidOperationException($"User with ID {response.UserId} not found");
        }

        // Handle lab-specific data using existing EF logic
        var existingUsers = new List<ApplicationUser> { user };
        await UserRs.UpsertFromResponses(new List<UserRs> { response }, existingUsers, ctx, labId);
        await ctx.SaveChangesAsync();

        // Return updated user
        var query = ctx.Users
            .Where(u => u.Id == response.UserId)
            .Include(u => u.UserLabs)
                .ThenInclude(ul => ul.Lab)
            .Include(u => u.UserLabRoles)
                .ThenInclude(ulr => ulr.Role)
            .Include(u => u.UserLabPermissions)
                .ThenInclude(ulp => ulp.Lab);

        var userRsList = await UserRs.FetchUserRs(query);
        
        // Populate UserClaims and UserRoles from Identity system
        await PopulateIdentityDataAsync(userRsList);
        
        return userRsList.FirstOrDefault() ?? throw new InvalidOperationException("Failed to retrieve updated user");
    }

    public async Task<List<UserLabPermissionRs>> FetchUserLabPermissionRss(int labId)
    {
        await using var ctx = _ctxFactory.Create;
        var query = ctx.UserLabPermissions
            .Where(ulp => ulp.LabId == labId)
            .Include(ulp => ulp.User)
            .Include(ulp => ulp.Lab);

        var ret = await UserLabPermissionRs.FetchUserLabPermissionRs(query);
        return ret;
    }

    public async Task<List<UserLabPermissionRs>> UpsertUserLabPermissionRss(List<UserLabPermissionRs> responses, int labId)
    {
        if (responses == null) throw new ArgumentNullException(nameof(responses));

        // Validate all responses first
        var allResponsesForValidation = await FetchUserLabPermissionRss(labId);
        foreach (var response in responses)
        {
            var validationResult = UserLabPermissionRs.Validate(response, allResponsesForValidation, labId);
            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                throw new InvalidOperationException($"Validation failed for UserLabPermission: {errors}");
            }
        }

        await using var ctx = _ctxFactory.Create;
        var models = await ctx.UserLabPermissions
            .Where(ulp => ulp.LabId == labId)
            .Include(ulp => ulp.User)
            .Include(ulp => ulp.Lab)
            .ToListAsync();

        await UserLabPermissionRs.UpsertFromResponses(responses, models, ctx, labId);

        await ctx.SaveChangesAsync();

        var query = ctx.UserLabPermissions
            .Where(ulp => ulp.LabId == labId)
            .Include(ulp => ulp.User)
            .Include(ulp => ulp.Lab);

        var updatedResponses = await UserLabPermissionRs.FetchUserLabPermissionRs(query);
        return updatedResponses;
    }


}