using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Users;

public partial class RoleRs
{
    public static async Task<List<RoleRs>> FetchRoleRs(IQueryable<ApplicationRole> query)
    {
        var ret = await query.Select(role => new RoleRs
        {
            Id = role.Id,
            Name = role.Name,
            ConcurrencyStamp = role.ConcurrencyStamp,
            RoleClaimRss = new List<RoleClaimRs>() // Claims are populated separately in the service
        }).ToListAsync();

        return ret;
    }

    public static void UpsertFromResponses(
        List<RoleRs> responses,
        List<ApplicationRole> existingRoles,
        NCLimsContext context)
    {
        foreach (var response in responses)
        {
            ApplicationRole role;
            if (response.Id == 0)
            {
                role = new ApplicationRole();
                context.Add(role);
            }
            else
            {
                role = existingRoles
                           .SingleOrDefault(r => r.Id == response.Id)
                       ?? throw new InvalidOperationException($"Unknown role with Id: {response.Id}");
            }

            role.Name = response.Name;
            role.NormalizedName = response.Name?.ToUpperInvariant();
            role.ConcurrencyStamp = response.ConcurrencyStamp;

            // NOTE: Role claims are now managed through separate Identity-based endpoints
            // in UserAdminController (AddRoleClaim/RemoveRoleClaim) since ApplicationRole
            // doesn't have RoleClaims navigation property available without migrations
            
            // Handle role claims - COMMENTED OUT - using Identity methods instead
            // if (response.RoleClaimRss != null)
            // {
            //     Role claims processing moved to Identity-based endpoints
            // }
        }
    }

    public static ValidationResult Validate(RoleRs roleRs, List<RoleRs> roleRss)
    {
        var validator = new RoleRsValidator(roleRss);
        var validationResult = validator.Validate(roleRs);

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

public class RoleRsValidator : AbstractValidator<RoleRs>
{
    private readonly List<RoleRs> _roleRss;

    public RoleRsValidator()
    {
    }

    public RoleRsValidator(List<RoleRs> roleRss)
    {
        _roleRss = roleRss;
        
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Role name is required")
            .MaximumLength(256).WithMessage("Role name cannot exceed 256 characters");

        RuleFor(x => x)
            .Must((roleRs, _) => !HasDuplicateName(roleRs, roleRss))
            .WithMessage("Role name must be unique. A role with this name already exists.");
    }

    private bool HasDuplicateName(RoleRs roleRs, IEnumerable<RoleRs> existingRoles)
    {
        return existingRoles.Any(x =>
            string.Equals(x.Name, roleRs.Name, StringComparison.OrdinalIgnoreCase) &&
            // Don't flag the item as a duplicate of itself when updating
            // Compare by ID instead of reference equality
            x.Id != roleRs.Id);
    }
}