using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using NCLims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Threading.Tasks;
using NCLims.Utilities.Constants;
using NCLims.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;

namespace NCLims.Business.Identity;

public interface IIdentityService
{
    bool AnyDuplicateRole(ApplicationRole role);
    Task<string[]> ActivateDeactivateUser(int userId, bool isActive);
    bool AnyDuplicateInitials(ApplicationUser user);
    Task<string[]> ChangeUsername(int userId, string username);
    Task<string[]> CreateUpdateUser(ApplicationUser appUser, string password, List<string> role);
    Task<string[]> CreateUpdateRole(ApplicationRole appRole, List<Claim> claims);
    Task<int> CountRecoveryCodesAsync(ApplicationUser user);
    Task ForgetTwoFactorClientAsync();
    Task<ApplicationUser> FindByUsernameAsync(string username);
    Task<ApplicationUser> GetUser(int Id);
    Task<ApplicationUser> GetUser(ClaimsPrincipal user);
    Task<string[]> GetUserRole(ApplicationUser user);
    List<ApplicationRole> GetRolesForMultiSelect();
    Task<ApplicationRole> GetRoleById(int id);
    Task<string> GeneratePasswordResetToken(ApplicationUser user);
    List<string> GetPermissionConstants();
    Task<List<Claim>> GetRoleClaims(ApplicationRole role);
    Task<string> GetAuthenticatorKeyAsync(ApplicationUser user);
    Task<bool> GetTwoFactorEnabledAsync(ApplicationUser user);
    Task<IEnumerable<string>> GenerateNewTwoFactorRecoveryCodesAsync(ApplicationUser user);
    Task<bool> IsTwoFactorClientRememberedAsync(ApplicationUser user);
    Task<SignInResult> PasswordSignInAsync(string username, string password, bool rememberMe, bool lockoutOnFailure);
    Task<string[]> ResetPassword(int userId, string newPassword);
    Task ResetAuthenticatorKeyAsync(ApplicationUser user);
    Task<IdentityResult> ResetPasswordAsync(ApplicationUser user, string code, string password);
    Task<bool> SetTwoFactorEnabledAsync(ApplicationUser user, bool enabled = true);
    Task SignOutAsync();
    Task UpdateClaims(int userId, int labId);
    Task<SignInResult> SignInWithClaims(string userName, string password);
    Task<ApplicationUser> VerifyUserByEmail(string email);
    Task<bool> VerifyTwoFactorTokenAsync(string verificationCode, ApplicationUser user);
    Task<ApplicationUser> AuthenticateUser(string username, string password);
    int LabIdClaim { get; }
    Task SignInAsync(ApplicationUser appUser, int? selectedLabId = null);
}
public class IdentityService : IIdentityService
{
    private readonly IDataProtectionProvider _dataProtectionProvider;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly NCLimsContextFactory _ctxFactory;
    private readonly AuthenticationStateProvider _stateProvider;

    public IdentityService(IDataProtectionProvider dataProtectionProvider, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, SignInManager<ApplicationUser> signInManager, NCLimsContextFactory ctxFactory, AuthenticationStateProvider stateProvider)
    {
        _dataProtectionProvider = dataProtectionProvider;
        _roleManager = roleManager;
        _userManager = userManager;
        _signInManager = signInManager;
        _ctxFactory = ctxFactory;
        _stateProvider = stateProvider;
    }

    private List<Claim> _claims;
    public List<Claim> Claims
    {
        get => _claims ??= GetAuthUser().Result.Claims.ToList();
        set => _claims = value;
    }

    public int LabIdClaim => Convert.ToInt32(Claims.FirstOrDefault(c => c.Type == "LabId")?.Value);

    public bool AnyDuplicateInitials(ApplicationUser user)
    {
        return _userManager.Users.Any(x => x.UserInitials == user.UserInitials && x.Id != user.Id);
    }

    public async Task<string[]> ActivateDeactivateUser(int userId, bool isActive)
    {
        var user = await GetUser(userId);
        DateTime? lockoutEndDate = null;
        if (!isActive) lockoutEndDate = DateTime.Now.AddYears(50);
        user.LastActivateDeactivateOn = DateTime.UtcNow;
        user.Active = isActive;
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded) return GetErrors(result);
        result = await _userManager.SetLockoutEndDateAsync(user, lockoutEndDate);
        return GetErrors(result);
    }

    public async Task<string[]> ChangeUsername(int userId, string username)
    {
        var appUser = await GetUser(userId);
        var result = await _userManager.SetUserNameAsync(appUser, username);
        return GetErrors(result);
    }

    public async Task<string[]> CreateUpdateUser(ApplicationUser appUser, string password, List<string> roles)
    {
        var result = new IdentityResult();

        if (AnyDuplicateInitials(appUser)) return GetErrors(result);

        if (appUser.Id == 0)
        {
            result = await _userManager.CreateAsync(appUser);
            if (!result.Succeeded) return GetErrors(result);

            result = await _userManager.AddToRolesAsync(appUser, roles);
            if (!result.Succeeded) return GetErrors(result);

            result = await _userManager.AddPasswordAsync(appUser, password);
        }
        else
        {
            //if (!await _userManager.IsInRoleAsync(appUser, role))
            //{
            //    var userRoles = await _userManager.GetRolesAsync(appUser);
            //    if (userRoles.Count > 0)
            //    {
            //        await _userManager.RemoveFromRolesAsync(appUser, userRoles);
            //    }
            //    result = await _userManager.AddToRoleAsync(appUser, role);
            //}

            //if (!result.Succeeded) return GetErrors(result);
            var existingRoles = await _userManager.GetRolesAsync(appUser);
            if (existingRoles.Count > 0)
            {
                var removeRoles = existingRoles.Where(x => !roles.ToList().Contains(x));
                await _userManager.RemoveFromRolesAsync(appUser, removeRoles);
            }
            var addRoles = roles.Where(x => !existingRoles.ToList().Contains(x));
            result = await _userManager.AddToRolesAsync(appUser, addRoles);
            if (!result.Succeeded) return GetErrors(result);

            result = await _userManager.UpdateAsync(appUser);
            if (!result.Succeeded) return GetErrors(result);

            var existingUser = await GetUser(appUser.Id);
            if (appUser.Email != existingUser.Email)
            {
                var code = await _userManager.GenerateChangeEmailTokenAsync(existingUser, appUser.Email);
                result = await _userManager.ChangeEmailAsync(existingUser, appUser.Email, code);
            }
        }

        return GetErrors(result);
    }

    public async Task<ApplicationUser> GetUser(int Id)
    {
        return await _userManager.FindByIdAsync(Id.ToString());

    }

    public async Task<ApplicationUser> GetUser(ClaimsPrincipal user)
    {
        return await _userManager.GetUserAsync(user);

    }

    public async Task<ApplicationRole> GetRoleById(int id)
    {
        return await _roleManager.FindByIdAsync(id.ToString());
    }

    private string[] GetErrors(IdentityResult result)
    {
        return result.Errors.Select(ier => ier.Description).ToArray();
    }
    public async Task<string[]> GetUserRole(ApplicationUser user)
    {
        return (await _userManager.GetRolesAsync(user)).ToArray();

    }

    public List<ApplicationRole> GetRolesForMultiSelect()
    {
        return _roleManager.Roles.ToList();
    }


    public async Task<string[]> ResetPassword(int userId, string newPassword)
    {
        var user = await GetUser(userId);
        var code = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, code, newPassword);
        return GetErrors(result);
    }

    public async Task<ApplicationUser> VerifyUserByEmail(string email)
    {
        return await _userManager.FindByNameAsync(email);
    }

    public async Task<string> GeneratePasswordResetToken(ApplicationUser user)
    {
        return await _userManager.GeneratePasswordResetTokenAsync(user);
    }

    public async Task<string[]> ResetPasswordByEmail(string email, string newPassword)
    {
        var user = await _userManager.FindByEmailAsync(email);
        var code = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, code, newPassword);
        return GetErrors(result);
    }

    public bool AnyDuplicateRole(ApplicationRole role)
    {
        return _roleManager.Roles.Any(x => x.Name == role.Name && x.Id != role.Id);
    }

    public async Task<string[]> CreateUpdateRole(ApplicationRole appRole, List<Claim> claims)
    {
        var result = new IdentityResult();

        if (AnyDuplicateRole(appRole)) return GetErrors(result);

        if (appRole.Id == 0)
        {
            result = await _roleManager.CreateAsync(appRole);
            if (!result.Succeeded) return GetErrors(result);

            foreach (Claim claim in claims)
            {
                result = await _roleManager.AddClaimAsync(appRole, claim);
            }
        }
        else
        {
            var existingClaims = await _roleManager.GetClaimsAsync(appRole);

            var addClaims = claims.Where(x => !existingClaims.ToList().Select(x => x.Value).Contains(x.Value)); //claims.Except(existingClaims.ToList()).ToList();
            var removeClaims = existingClaims.Where(x => !claims.ToList().Select(x => x.Value).Contains(x.Value)); //existingClaims.ToList().Except(claims).ToList();

            foreach (Claim claim in addClaims)
            {
                result = await _roleManager.AddClaimAsync(appRole, claim);
            }

            foreach (Claim claim in removeClaims)
            {
                result = await _roleManager.RemoveClaimAsync(appRole, claim);
            }

            result = await _roleManager.UpdateAsync(appRole);
            if (!result.Succeeded) return GetErrors(result);

        }

        return GetErrors(result);
    }

    public List<string> GetPermissionConstants()
    {
        Type type = typeof(PermissionsConstant);
        FieldInfo[] fieldInfos = type.GetFields(BindingFlags.Public |
                                                BindingFlags.Static | BindingFlags.FlattenHierarchy);

        return fieldInfos.Where(fi => fi.IsLiteral && !fi.IsInitOnly).Select(x => x.GetValue(x).ToString()).ToList();
    }

    public async Task<List<Claim>> GetRoleClaims(ApplicationRole role)
    {
        var claims = await _roleManager.GetClaimsAsync(role);
        return claims.ToList();
    }


    public async Task<string> GetAuthenticatorKeyAsync(ApplicationUser user)
    {
        return await _userManager.GetAuthenticatorKeyAsync(user);
    }

    public async Task<bool> GetTwoFactorEnabledAsync(ApplicationUser user)
    {
        return await _userManager.GetTwoFactorEnabledAsync(user);
    }

    public async Task<bool> IsTwoFactorClientRememberedAsync(ApplicationUser user)
    {
        return await _signInManager.IsTwoFactorClientRememberedAsync(user);
    }

    public async Task<int> CountRecoveryCodesAsync(ApplicationUser user)
    {
        return await _userManager.CountRecoveryCodesAsync(user);
    }

    public async Task ForgetTwoFactorClientAsync()
    {
        await _signInManager.ForgetTwoFactorClientAsync();
    }

    public async Task<bool> VerifyTwoFactorTokenAsync(string verificationCode, ApplicationUser user)
    {
        return await _userManager.VerifyTwoFactorTokenAsync(
            user, _userManager.Options.Tokens.AuthenticatorTokenProvider, verificationCode);
    }

    public async Task<bool> SetTwoFactorEnabledAsync(ApplicationUser user, bool enabled = true)
    {
        var result = await _userManager.SetTwoFactorEnabledAsync(user, enabled);
        return result.Succeeded;
    }

    public async Task<IEnumerable<string>> GenerateNewTwoFactorRecoveryCodesAsync(ApplicationUser user)
    {
        return await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);
    }

    public async Task ResetAuthenticatorKeyAsync(ApplicationUser user)
    {
        await _userManager.ResetAuthenticatorKeyAsync(user);
    }
    public async Task<SignInResult> PasswordSignInAsync(string username, string password, bool rememberMe, bool lockoutOnFailure)
    {
        return await _signInManager.PasswordSignInAsync(username, password, rememberMe, lockoutOnFailure: lockoutOnFailure);
    }

    public async Task<IdentityResult> ResetPasswordAsync(ApplicationUser user, string code, string password)
    {
        return await _userManager.ResetPasswordAsync(user, code, password);
    }

    public async Task<ApplicationUser> FindByUsernameAsync(string username)
    {
        return await _userManager.FindByNameAsync(username);
    }

    public async Task SignInAsync(ApplicationUser appUser, int? selectedLabId = null)
    {
        await using var ctx = _ctxFactory.Create;

        if (selectedLabId == null)
        {
            var userLabs = ctx.UserLabs.Where(ul => ul.AspNetUserId == appUser.Id).ToList();
            selectedLabId = userLabs.Any(ul => ul.IsDefault) ? userLabs.First(ul => ul.IsDefault).LabId : userLabs.First().LabId;
        }

        var customClaims = new[] { new Claim("LabId", Convert.ToString(selectedLabId)) };

        await _signInManager.SignInWithClaimsAsync(appUser, new AuthenticationProperties() { IsPersistent = true, ExpiresUtc = DateTime.UtcNow.AddDays(7) }, customClaims);
    }

    public async Task<SignInResult> SignInWithClaims(string userName, string password)
    {
        var appUser = await _signInManager.UserManager.FindByNameAsync(userName);

        if (appUser == null)
            return new SignInResult();

        var result = await _signInManager.CheckPasswordSignInAsync(appUser, password, lockoutOnFailure: false);

        if (result.Succeeded && !result.RequiresTwoFactor && !result.IsLockedOut)
        {
            await SignInAsync(appUser);
        }

        return result;
    }
    public async Task UpdateClaims(int userId, int labId)
    {
        var appUser = await GetUser(userId);

        if (appUser == null)
            return;


        await SignOutAsync();

        await SignInAsync(appUser, labId);
    }
    public async Task<ApplicationUser> AuthenticateUser(string username, string password)
    {
        var user = await _userManager.Users
            //.Include(u => u.Lab)
            .FirstOrDefaultAsync(u => u.UserName == username || u.Email == username);

        if (user == null)
        {
            return null;
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            bool isInRole = await _userManager.IsInRoleAsync(user, "LimsApi");

            if (!isInRole)
            {
                return null;
            }

            return user;
        }

        return null;
    }

    public async Task SignOutAsync()
    {
        await _signInManager.SignOutAsync().ConfigureAwait(false);
    }

    public async Task<ClaimsPrincipal> GetAuthUser()
    {
        var state = await _stateProvider.GetAuthenticationStateAsync();

        return state.User;
    }
}