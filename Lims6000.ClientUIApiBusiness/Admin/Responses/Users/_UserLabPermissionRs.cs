using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models;
using System.ComponentModel.DataAnnotations;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Users;

public partial class UserLabPermissionRs
{
    public static async Task<List<UserLabPermissionRs>> FetchUserLabPermissionRs(IQueryable<UserLabPermission> query)
    {
        var ret = await query
            .Where(ulp => !ulp.Deleted) // Filter out soft-deleted records
            .Select(ulp => new UserLabPermissionRs
            {
                Id = ulp.Id,
                UserId = ulp.UserId,
                LabId = ulp.LabId,
                PermissionName = ulp.PermissionName,
                GrantedDate = ulp.GrantedDate,
                ExpiresDate = ulp.ExpiresDate
            }).ToListAsync();

        return ret;
    }

    public static async Task UpsertFromResponses(
        List<UserLabPermissionRs> responses,
        List<UserLabPermission> existingPermissions,
        NCLimsContext context,
        int labId)
    {
        foreach (var response in responses)
        {
            if (string.IsNullOrEmpty(response.PermissionName))
            {
                // Handle deletion - empty permission name means soft delete all permissions for this user+lab
                var userId = response.UserId ?? 0;
                var responseLabId = response.LabId ?? labId;

                var permissionsToDelete = existingPermissions
                    .Where(p => p.UserId == userId && p.LabId == responseLabId && !p.Deleted)
                    .ToList();

                foreach (var permissionToDelete in permissionsToDelete)
                {
                    permissionToDelete.Deleted = true; // Soft delete instead of hard delete
                }
            }
            else if (!string.IsNullOrEmpty(response.PermissionName) && response.PermissionName.Contains(','))
            {
                // Handle comma-separated permissions for both new and existing records
                var permissionNames = response.PermissionName.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(p => p.Trim())
                    .Where(p => !string.IsNullOrEmpty(p))
                    .ToList();

                var userId = response.UserId ?? 0;
                var responseLabId = response.LabId ?? labId;

                // Get existing permissions for this user and lab (excluding soft-deleted ones)
                var existingUserPermissions = existingPermissions
                    .Where(p => p.UserId == userId && p.LabId == responseLabId && !p.Deleted)
                    .ToList();

                // Create new permissions for each permission name
                foreach (var permissionName in permissionNames)
                {
                    // Check if this permission already exists
                    var existingPermission = existingUserPermissions
                        .FirstOrDefault(p => string.Equals(p.PermissionName, permissionName, StringComparison.OrdinalIgnoreCase));

                    if (existingPermission == null)
                    {
                        // Create new permission
                        var newPermission = new UserLabPermission
                        {
                            UserId = userId,
                            LabId = responseLabId,
                            PermissionName = permissionName,
                            GrantedDate = response.GrantedDate ?? DateTime.UtcNow,
                            ExpiresDate = response.ExpiresDate
                        };
                        context.Add(newPermission);
                    }
                    else
                    {
                        // Update existing permission
                        existingPermission.GrantedDate = response.GrantedDate ?? existingPermission.GrantedDate;
                        existingPermission.ExpiresDate = response.ExpiresDate;
                    }
                }

                // Soft delete permissions that are no longer in the list
                var permissionsToDelete = existingUserPermissions
                    .Where(existing => !permissionNames.Contains(existing.PermissionName, StringComparer.OrdinalIgnoreCase) && !existing.Deleted)
                    .ToList();

                foreach (var permissionToDelete in permissionsToDelete)
                {
                    permissionToDelete.Deleted = true; // Soft delete instead of hard delete
                }
            }
            else
            {
                // Handle single permission (existing behavior)
                UserLabPermission permission;
                if (response.Id <= 0)
                {
                    permission = new UserLabPermission();
                    context.Add(permission);
                }
                else
                {
                    permission = existingPermissions
                                   .SingleOrDefault(p => p.Id == response.Id)
                               ?? throw new InvalidOperationException($"Unknown permission with Id: {response.Id}");
                }

                permission.UserId = response.UserId ?? 0;
                permission.LabId = response.LabId ?? labId;
                permission.PermissionName = response.PermissionName;
                permission.GrantedDate = response.GrantedDate ?? DateTime.UtcNow;
                permission.ExpiresDate = response.ExpiresDate;
            }
        }
    }

    public static ValidationResult Validate(UserLabPermissionRs permissionRs, List<UserLabPermissionRs> permissionRss, int labId)
    {
        var validator = new UserLabPermissionRsValidator(permissionRss, labId);
        var validationResult = validator.Validate(permissionRs);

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

public class UserLabPermissionRsValidator : AbstractValidator<UserLabPermissionRs>
{
    private readonly List<UserLabPermissionRs> _permissionRss;
    private readonly int _labId;

    public UserLabPermissionRsValidator(List<UserLabPermissionRs> permissionRss, int labId)
    {
        _permissionRss = permissionRss;
        _labId = labId;
        
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.LabId)
            .NotEmpty().WithMessage("Lab ID is required");

        RuleFor(x => x.PermissionName)
            .MaximumLength(150).WithMessage("Permission name cannot exceed 150 characters");
            
        // Only require permission name if it's not a deletion marker (empty string is allowed for deletion)
        When(x => !string.IsNullOrEmpty(x.PermissionName), () => {
            RuleFor(x => x.PermissionName)
                .NotEmpty().WithMessage("Permission name is required");
        });

        RuleFor(x => x.GrantedDate)
            .NotEmpty().WithMessage("Granted date is required");

        RuleFor(x => x)
            .Must((permissionRs, _) => !HasDuplicatePermission(permissionRs, permissionRss))
            .WithMessage("This permission has already been granted to this user for this lab.");
    }

    private bool HasDuplicatePermission(UserLabPermissionRs permissionRs, IEnumerable<UserLabPermissionRs> existingPermissions)
    {
        return existingPermissions.Any(x =>
            x.UserId == permissionRs.UserId &&
            x.LabId == permissionRs.LabId &&
            string.Equals(x.PermissionName, permissionRs.PermissionName, StringComparison.OrdinalIgnoreCase) &&
            x.Id != permissionRs.Id);
    }
}