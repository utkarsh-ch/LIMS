using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Lims6000.ClientUIApiBusiness.Admin;
using FluentValidation;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Users;

public class RoleClaimRs
{
    // Primary Key, no display, no edit
    public int RoleClaimId { get; set; }
    // Foreign key to parent, no display, no edit.
    // Unique constraint(RoleId, ClaimType.ToUpper(), ClaimValue.ToUpper())
    public int RoleId { get; set;}
    [Required]
    [StringLength(125)]
    public string ClaimType { get; set; } = string.Empty;
    [Required]
    [StringLength(125)]
    public string ClaimValue { get; set; } = string.Empty;

    public static ValidationResult Validate(RoleClaimRs response, List<RoleClaimRs> existingClaims)
    {
        var validator = new RoleClaimRsValidator(existingClaims);
        var validationResult = validator.Validate(response);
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

public class RoleClaimRsValidator : AbstractValidator<RoleClaimRs>
{
    public RoleClaimRsValidator(List<RoleClaimRs> existingClaims)
    {
        RuleFor(x => x.ClaimType)
            .NotEmpty().WithMessage("Claim type is required")
            .MaximumLength(125).WithMessage("Claim type cannot exceed 125 characters");

        RuleFor(x => x.ClaimValue)
            .NotEmpty().WithMessage("Claim value is required")
            .MaximumLength(125).WithMessage("Claim value cannot exceed 125 characters");

        RuleFor(x => x)
            .Must(x => !existingClaims.Any(existing => 
                existing.RoleId == x.RoleId && 
                existing.ClaimType.Equals(x.ClaimType, StringComparison.OrdinalIgnoreCase) &&
                existing.ClaimValue.Equals(x.ClaimValue, StringComparison.OrdinalIgnoreCase)))
            .WithMessage("This claim already exists for this role");
    }
}