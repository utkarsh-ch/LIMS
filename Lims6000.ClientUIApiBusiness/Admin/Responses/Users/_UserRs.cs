using FluentValidation;
using Lims6000.ClientUIApiBusiness.Admin.Responses.Auth;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models;
using System.ComponentModel.DataAnnotations;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Users;

public partial class UserRs
{
    public static async Task<List<UserRs>> FetchUserRs(IQueryable<ApplicationUser> query)
    {
        var ret = await query.Select(user => new UserRs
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
            FirstName = user.FirstName,
            LastName = user.LastName,
            UserInitials = user.UserInitials,
            Active = user.Active ?? true,
            LastActivateDeactivateOn = user.LastActivateDeactivateOn,
            MetrcUserKey = user.MetrcUserKey,
            UserLabRss = user.UserLabs.Where(ul => !ul.Deleted).Select(ul => new UserLabRs
            {
                UserLabId = ul.Id,
                UserId = ul.AspNetUserId,
                LabId = ul.LabId,
                LabName = ul.Lab.Name,
                StateId = ul.Lab.StateId,
                StateAbbreviation = ul.Lab.State.Abbreviation,
                IsDefaultLab = ul.IsDefault
            }).ToList(),
            UserLabRoleRss = user.UserLabRoles.Where(ulr => !ulr.Deleted).Select(ulr => new UserLabRoleRs
            {
                Id = ulr.Id,
                UserId = ulr.UserId,
                LabId = ulr.LabId,
                RoleId = ulr.RoleId,
                Name = ulr.Role.Name
            }).ToList(),
            UserLabPermissionRss = user.UserLabPermissions.Where(ulp => !ulp.Deleted).Select(ulp => new UserLabPermissionRs
            {
                Id = ulp.Id,
                UserId = ulp.UserId,
                LabId = ulp.LabId,
                PermissionName = ulp.PermissionName,
                GrantedDate = ulp.GrantedDate,
                ExpiresDate = ulp.ExpiresDate
            }).ToList(),
            // UserClaims and UserRoles are populated separately using Identity UserManager
            UserClaims = new List<UserClaimRs>(),
            UserRoles = new List<UserRoleRs>()
        }).ToListAsync();

        return ret;
    }

    public static async Task UpsertFromResponses(
        List<UserRs> responses,
        List<ApplicationUser> existingUsers,
        NCLimsContext context,
        int labId)
    {
        foreach (var response in responses)
        {
            ApplicationUser user;
            if (response.UserId == 0)
            {
                user = new ApplicationUser();
                context.Add(user);
            }
            else
            {
                user = existingUsers
                           .SingleOrDefault(u => u.Id == response.UserId)
                       ?? throw new InvalidOperationException($"Unknown user with Id: {response.UserId}");
            }

            // Update basic user properties
            user.UserName = response.UserName;
            user.Email = response.Email;
            user.PhoneNumber = response.PhoneNumber;
            user.TwoFactorEnabled = response.TwoFactorEnabled;
            user.LockoutEnd = response.LockoutEnd;
            user.AccessFailedCount = response.AccessFailedCount ?? 0;
            user.EmployeeId = response.EmployeeId;
            user.FirstName = response.FirstName;
            user.LastName = response.LastName;
            user.UserInitials = response.UserInitials;
            user.Active = response.Active;
            user.LastActivateDeactivateOn = response.LastActivateDeactivateOn;
            user.MetrcUserKey = response.MetrcUserKey;

            // Ensure normalized username and email
            user.NormalizedUserName = response.UserName?.ToUpperInvariant();
            user.NormalizedEmail = response.Email?.ToUpperInvariant();

            // Handle UserLabs
            if (response.UserLabRss != null)
            {
                user.UserLabs ??= new List<UserLab>();
                
                // Soft delete labs not in the response
                var labsToRemove = user.UserLabs
                    .Where(ul => !response.UserLabRss.Any(ulr => ulr.UserLabId == ul.Id) && !ul.Deleted)
                    .ToList();
                
                foreach (var labToRemove in labsToRemove)
                {
                    labToRemove.Deleted = true; // Soft delete instead of hard delete
                }

                // Add or update labs from response
                foreach (var userLabRs in response.UserLabRss)
                {
                    UserLab userLab;
                    if (userLabRs.UserLabId == 0)
                    {
                        // Check if there's already a deleted record for this User+Lab combination
                        userLab = user.UserLabs.SingleOrDefault(ul => ul.LabId == userLabRs.LabId && ul.Deleted);
                        if (userLab == null)
                        {
                            // No deleted record found, create new one
                            userLab = new UserLab();
                            user.UserLabs.Add(userLab);
                        }
                        // If deleted record found, we'll reactivate it below
                    }
                    else
                    {
                        userLab = user.UserLabs.SingleOrDefault(ul => ul.Id == userLabRs.UserLabId);
                        if (userLab == null)
                        {
                            userLab = new UserLab();
                            user.UserLabs.Add(userLab);
                        }
                    }

                    userLab.AspNetUserId = user.Id;
                    userLab.LabId = userLabRs.LabId;
                    userLab.IsDefault = userLabRs.IsDefaultLab;
                    userLab.Deleted = false; // Ensure the record is not marked as deleted (reactivate if previously deleted)
                }
            }

            // Handle UserLabRoles
            if (response.UserLabRoleRss != null)
            {
                user.UserLabRoles ??= new List<UserLabRole>();
                
                // Soft delete roles not in the response
                var rolesToRemove = user.UserLabRoles
                    .Where(ulr => !response.UserLabRoleRss.Any(ulrr => ulrr.Id == ulr.Id) && !ulr.Deleted)
                    .ToList();
                
                foreach (var roleToRemove in rolesToRemove)
                {
                    roleToRemove.Deleted = true; // Soft delete instead of hard delete
                }

                // Add or update roles from response
                foreach (var userLabRoleRs in response.UserLabRoleRss)
                {
                    UserLabRole userLabRole;
                    if (userLabRoleRs.Id == 0)
                    {
                        // Determine the target RoleId for checking deleted records
                        var targetRoleId = 0;
                        if (userLabRoleRs.RoleId.HasValue && userLabRoleRs.RoleId.Value > 0)
                        {
                            targetRoleId = userLabRoleRs.RoleId.Value;
                        }
                        else if (!string.IsNullOrEmpty(userLabRoleRs.Name))
                        {
                            // Look up role ID by name for checking deleted records
                            var role = await context.Roles.FirstOrDefaultAsync(r => r.Name == userLabRoleRs.Name);
                            if (role != null)
                            {
                                targetRoleId = role.Id;
                            }
                        }
                        
                        var targetLabId = userLabRoleRs.LabId ?? labId;
                        
                        // Check if there's already a deleted record for this User+Lab+Role combination
                        userLabRole = user.UserLabRoles.SingleOrDefault(ulr => 
                            ulr.LabId == targetLabId && 
                            ulr.RoleId == targetRoleId && 
                            ulr.Deleted && 
                            targetRoleId > 0); // Only check if we have a valid roleId
                            
                        if (userLabRole == null)
                        {
                            // No deleted record found, create new one
                            userLabRole = new UserLabRole();
                            user.UserLabRoles.Add(userLabRole);
                        }
                        // If deleted record found, we'll reactivate it below
                    }
                    else
                    {
                        userLabRole = user.UserLabRoles.SingleOrDefault(ulr => ulr.Id == userLabRoleRs.Id);
                        if (userLabRole == null)
                        {
                            userLabRole = new UserLabRole();
                            user.UserLabRoles.Add(userLabRole);
                        }
                    }

                    userLabRole.UserId = user.Id;
                    userLabRole.LabId = userLabRoleRs.LabId ?? labId;
                    
                    // Convert role name to role ID if roleId is not provided
                    if (userLabRoleRs.RoleId.HasValue && userLabRoleRs.RoleId.Value > 0)
                    {
                        userLabRole.RoleId = userLabRoleRs.RoleId.Value;
                    }
                    else if (!string.IsNullOrEmpty(userLabRoleRs.Name))
                    {
                        // Look up role by name
                        var role = await context.Roles.FirstOrDefaultAsync(r => r.Name == userLabRoleRs.Name);
                        if (role == null)
                        {
                            throw new InvalidOperationException($"Role '{userLabRoleRs.Name}' not found");
                        }
                        userLabRole.RoleId = role.Id;
                    }
                    else
                    {
                        throw new InvalidOperationException("Either RoleId or Role Name must be provided");
                    }
                    
                    userLabRole.GrantedDate = DateTime.UtcNow;
                    userLabRole.Deleted = false; // Ensure the record is not marked as deleted
                }
            }

            // Handle UserLabPermissions
            if (response.UserLabPermissionRss != null)
            {
                user.UserLabPermissions ??= new List<UserLabPermission>();
                
                // Soft delete permissions not in the response
                var permissionsToRemove = user.UserLabPermissions
                    .Where(ulp => !response.UserLabPermissionRss.Any(ulpr => ulpr.Id == ulp.Id) && !ulp.Deleted)
                    .ToList();
                
                foreach (var permissionToRemove in permissionsToRemove)
                {
                    permissionToRemove.Deleted = true; // Soft delete instead of hard delete
                }

                // Add or update permissions from response
                foreach (var userLabPermissionRs in response.UserLabPermissionRss)
                {
                    UserLabPermission userLabPermission;
                    if (userLabPermissionRs.Id == 0)
                    {
                        // Check if there's already a deleted record for this User+Lab+Permission combination
                        var targetLabId = userLabPermissionRs.LabId ?? labId;
                        
                        userLabPermission = user.UserLabPermissions.SingleOrDefault(ulp => 
                            ulp.LabId == targetLabId && 
                            ulp.PermissionName == userLabPermissionRs.PermissionName && 
                            ulp.Deleted);
                            
                        if (userLabPermission == null)
                        {
                            // No deleted record found, create new one
                            userLabPermission = new UserLabPermission();
                            user.UserLabPermissions.Add(userLabPermission);
                        }
                        // If deleted record found, we'll reactivate it below
                    }
                    else
                    {
                        userLabPermission = user.UserLabPermissions.SingleOrDefault(ulp => ulp.Id == userLabPermissionRs.Id);
                        if (userLabPermission == null)
                        {
                            userLabPermission = new UserLabPermission();
                            user.UserLabPermissions.Add(userLabPermission);
                        }
                    }

                    userLabPermission.UserId = user.Id;
                    userLabPermission.LabId = userLabPermissionRs.LabId ?? labId;
                    userLabPermission.PermissionName = userLabPermissionRs.PermissionName;
                    userLabPermission.GrantedDate = userLabPermissionRs.GrantedDate ?? DateTime.UtcNow;
                    userLabPermission.ExpiresDate = userLabPermissionRs.ExpiresDate;
                    userLabPermission.Deleted = false; // Ensure the record is not marked as deleted
                }
            }
        }
    }

    public static ValidationResult Validate(UserRs userRs, List<UserRs> userRss, int labId)
    {
        var validator = new UserRsValidator(userRss, labId);
        var validationResult = validator.Validate(userRs);

        var result = new ValidationResult
        {
            IsValid = validationResult.IsValid,
            Errors = validationResult.Errors.Select(e => new ValidationError
            {
                PropertyName = e.PropertyName,
                ErrorMessage = e.ErrorMessage
            }).ToList()
        };

        return result;
    }
}

public class UserRsValidator : AbstractValidator<UserRs>
{
    private readonly List<UserRs> _userRss;
    private readonly int _labId;

    public UserRsValidator(List<UserRs> userRss, int labId)
    {
        _userRss = userRss;
        _labId = labId;
        
        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("Username is required")
            .MaximumLength(125).WithMessage("Username cannot exceed 125 characters");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Please enter a valid email address")
            .MaximumLength(125).WithMessage("Email cannot exceed 125 characters");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MaximumLength(125).WithMessage("First name cannot exceed 125 characters");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MaximumLength(125).WithMessage("Last name cannot exceed 125 characters");

        RuleFor(x => x.UserInitials)
            .NotEmpty().WithMessage("User initials are required")
            .MaximumLength(10).WithMessage("User initials cannot exceed 10 characters");

        RuleFor(x => x)
            .Must((userRs, _) => !HasDuplicateUserName(userRs, userRss))
            .WithMessage("Username must be unique. A user with this username already exists.");

        RuleFor(x => x)
            .Must((userRs, _) => !HasDuplicateEmail(userRs, userRss))
            .WithMessage("Email must be unique. A user with this email already exists.");

        RuleFor(x => x)
            .Must((userRs, _) => !HasDuplicateUserInitials(userRs, userRss))
            .WithMessage("User initials must be unique. A user with these initials already exists.");
    }

    private bool HasDuplicateUserName(UserRs userRs, IEnumerable<UserRs> existingUsers)
    {
        return existingUsers.Any(x =>
            string.Equals(x.UserName, userRs.UserName, StringComparison.OrdinalIgnoreCase) &&
            x.UserId != userRs.UserId);
    }

    private bool HasDuplicateEmail(UserRs userRs, IEnumerable<UserRs> existingUsers)
    {
        return existingUsers.Any(x =>
            string.Equals(x.Email, userRs.Email, StringComparison.OrdinalIgnoreCase) &&
            x.UserId != userRs.UserId);
    }

    private bool HasDuplicateUserInitials(UserRs userRs, IEnumerable<UserRs> existingUsers)
    {
        return existingUsers.Any(x =>
            string.Equals(x.UserInitials, userRs.UserInitials, StringComparison.OrdinalIgnoreCase) &&
            x.UserId != userRs.UserId);
    }
}