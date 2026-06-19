using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using NCLims.Business.Identity;
using NCLims.Data;
using NCLims.Models;

namespace NCLims.Business;

public interface IUserDetailService
{
    UserBrief User { get; set; }
    string UserFullName { get; }
    LabBrief Lab { get; }
    StateBrief USState { get; }
    USStateService StateService { get; }
    bool ManifestEditorTestCategoryRequired { get; }
    UserBrief GetUserDetails();
    Task<string> GetUserFullNameFromInitials(string initials);
    Task<List<ApplicationRole>> GetRolesForUser(int userId);
    Task<List<ApplicationRole>> GetRolesForUser(string initials);
    Task<List<ApplicationUser>> GetUsersInRole(int roleId);
    Task<List<ApplicationUser>> GetUsersInRole(string roleName);
    Task<bool> IsUserInRole(int userId, string role);
    Task<bool> IsUserInRole(string initials, string role);
    Task<List<ApplicationUser>> GetUsersWithRoleAndPermission(int labId, string role, string permission = null);
}

public class UserDetailService : IUserDetailService
{
    private readonly AuthenticationStateProvider _stateProvider;
    private readonly NCLimsContextFactory _ctxFactory;
    private readonly IIdentityService _identityService;

    private UserBrief _user;

    public UserBrief User
    {
        get => _user ??= GetUserDetails();
        set => _user = value;
    }
    public string UserFullName => $"{User?.FirstName} {User?.LastName}";
    public LabBrief Lab => User?.Lab;
    public StateBrief USState => User?.Lab?.USState;
    public USStateService StateService => USStateService.Create(USState.Abbreviation);
    public bool ManifestEditorTestCategoryRequired => User?.Lab?.USState.Abbreviation == "MI";

    public UserDetailService(AuthenticationStateProvider stateProvider, NCLimsContextFactory ctxFactory, IIdentityService identityService)
    {
        _stateProvider = stateProvider;
        _ctxFactory = ctxFactory;
        _identityService = identityService;
    }

    public UserBrief GetUserDetails()
    {
        return GetUserDetailsAsync().Result;
    }

    private async Task<UserBrief> GetUserDetailsAsync()
    {
        try
        {
            if (_stateProvider is null) return new UserBrief();

            var authState = await _stateProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            if (!user.Identity.IsAuthenticated) return null;

            var userName = user.Identity.Name;

            await using var ctx = _ctxFactory.CreateWithNoUserService;

            var userLabs = ctx.Users
                .Include(u => u.UserLabs)
                .ThenInclude(u => u.Lab)
                .ThenInclude(u => u.LabLicenses)
                .Where(u => u.UserName == userName)
                .Include(u => u.UserLabs)
                .ThenInclude(u => u.Lab)
                .ThenInclude(u => u.State)
                .Where(u => u.UserName == userName)
                .SelectMany(u => u.UserLabs).AsNoTracking().ToList();

            var selectedLab = _identityService.LabIdClaim == 0 ? (userLabs.Any(ul => ul.IsDefault) ? userLabs.First(ul => ul.IsDefault).Lab : userLabs.First().Lab) : userLabs.Single(ul => ul.LabId == _identityService.LabIdClaim).Lab;


            var appUser = ctx.Users.Where(u => u.UserName == userName)
                .Select(u => new UserBrief
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    MetrcUserKey = u.MetrcUserKey,
                    Initials = u.UserInitials,
                    Lab = new LabBrief
                    {
                        Id = selectedLab.Id,
                        Name = selectedLab.Name,
                        LabToken = selectedLab.LabToken,
                        CcApiKey = selectedLab.CcApiKey,
                        CcSecretKey = selectedLab.CcSecretKey,
                        MetrcVendorKey = selectedLab.MetrcVendorKey,
                        Slug = selectedLab.Slug,
                        USState = new StateBrief
                        {
                            Id = selectedLab.State.Id,
                            Abbreviation = selectedLab.State.Abbreviation,
                            IncludeCoaFile = selectedLab.State.IncludeCoaFile
                        },
                        LabLicenses = selectedLab.LabLicenses.Select(ll => new LabLicenseBrief
                        {
                            Id = ll.Id,
                            License = ll.LicenseNumber,
                            SandboxLicense = ll.SandBoxLicense,
                            ClientLicenseCategoryId = ll.ClientLicenseCategoryId,
                            StateId = ll.StateId
                        }).ToList()
                    }
                }).SingleOrDefault();

            return appUser;
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
    }

    public async Task<string> GetUserFullNameFromInitials(string initials)
    {
        var labId = Lab.Id;
        await using var userCtx = _ctxFactory.CreateWithNoUserService;
        var userName = await userCtx.Users
            .Where(u => u.UserLabs.Any(ul => ul.LabId == labId)
                        && u.UserInitials == initials)
            .Select(u => $"{u.FirstName} {u.LastName}")
            .SingleOrDefaultAsync();
        return userName;
    }

    public async Task<List<ApplicationRole>> GetRolesForUser(int userId)
    {
        await using var ctx = _ctxFactory.CreateWithNoUserService;
        var ret = await
            (from role in ctx.Roles.AsNoTracking()
             join userRole in ctx.UserRoles on role.Id equals userRole.RoleId
             where userRole.UserId == userId
             select role).ToListAsync();
        return ret;
    }

    public async Task<List<ApplicationRole>> GetRolesForUser(string initials)
    {
        await using var ctx = _ctxFactory.CreateWithNoUserService;
        var ret = await
            (from role in ctx.Roles.AsNoTracking()
             join userRole in ctx.UserRoles.AsNoTracking() on role.Id equals userRole.RoleId
             join user in ctx.Users.AsNoTracking() on userRole.UserId equals user.Id
             where User.Initials.Equals(initials, StringComparison.InvariantCultureIgnoreCase)
             select role).ToListAsync();
        return ret;
    }

    public async Task<List<ApplicationUser>> GetUsersInRole(int roleId)
    {
        var labId = Lab.Id;

        await using var ctx = _ctxFactory.CreateWithNoUserService;
        var ret = await
            (from user in ctx.Users.AsNoTracking()
             join userRole in ctx.UserRoles.AsNoTracking() on user.Id equals userRole.UserId
             join userLab in ctx.UserLabs.AsNoTracking() on user.Id equals userLab.AspNetUserId
             join role in ctx.Roles.AsNoTracking() on userRole.RoleId equals role.Id
             where role.Id == roleId
                    && userLab.LabId == labId
             select user).ToListAsync();
        return ret;
    }

    public async Task<List<ApplicationUser>> GetUsersInRole(string roleName)
    {
        var labId = Lab.Id;

        await using var ctx = _ctxFactory.CreateWithNoUserService;
        var ret = await
            (from user in ctx.Users.AsNoTracking()
             join userRole in ctx.UserRoles.AsNoTracking() on user.Id equals userRole.UserId
             join userLab in ctx.UserLabs.AsNoTracking() on user.Id equals userLab.AspNetUserId
             join role in ctx.Roles.AsNoTracking() on userRole.RoleId equals role.Id
             where role.Name == roleName
                   && userLab.LabId == labId
             select user).ToListAsync();
        return ret;
    }

    public async Task<bool> IsUserInRole(int userId, string role)
    {
        return (await GetRolesForUser(userId))
            .Any(r => r.Name.Equals(role, StringComparison.CurrentCultureIgnoreCase));
    }

    public async Task<bool> IsUserInRole(string initials, string role)
    {
        return (await GetRolesForUser(initials))
            .Any(r => r.Name.Equals(role, StringComparison.CurrentCultureIgnoreCase));
    }

    public async Task<List<ApplicationUser>> GetUsersWithRoleAndPermission(int labId, string role, string permission = null)
    {
        await using var ctx = _ctxFactory.Create;

        // Start with users who have access to the specified lab
        var usersWithLabAccess = ctx.Users.AsNoTracking()
            .Where(u => u.UserLabs.Any(ul => ul.LabId == labId))
            .AsQueryable();

        // Find users with the specified role (either global or lab-specific)
        var usersWithRole = usersWithLabAccess
            .Where(u =>
                // Global role (from ASP.NET Identity - join through UserRoles table)
                ctx.UserRoles.Any(ur =>
                    ur.UserId == u.Id &&
                    ctx.Roles.Any(r => r.Id == ur.RoleId && r.Name == role)) ||
                // Lab-specific role
                u.UserLabRoles.Any(ulr =>
                    ulr.LabId == labId &&
                    ulr.Role.Name == role &&
                    (ulr.ExpiresDate == null || ulr.ExpiresDate > DateTime.Now))
            );

        // If permission is specified, filter by permission as well
        if (!string.IsNullOrEmpty(permission))
        {
            usersWithRole = usersWithRole.Where(u =>
                // Permission through global role claims
                ctx.UserRoles.Any(ur =>
                    ur.UserId == u.Id &&
                    ctx.Roles.Any(r =>
                        r.Id == ur.RoleId &&
                        r.Name == role &&
                        ctx.RoleClaims.Any(rc =>
                            rc.RoleId == r.Id &&
                            rc.ClaimType == "Permission" &&
                            rc.ClaimValue == permission))) ||
                // Permission through lab-specific role claims
                u.UserLabRoles.Any(ulr =>
                    ulr.LabId == labId &&
                    ulr.Role.Name == role &&
                    ctx.RoleClaims.Any(rc =>
                        rc.RoleId == ulr.RoleId &&
                        rc.ClaimType == "Permission" &&
                        rc.ClaimValue == permission)) ||
                // Direct lab permission assignment
                u.UserLabPermissions.Any(ulp =>
                    ulp.LabId == labId &&
                    ulp.PermissionName == permission &&
                    (ulp.ExpiresDate == null || ulp.ExpiresDate > DateTime.Now))
            );
        }

        return await usersWithRole.ToListAsync();
    }

}