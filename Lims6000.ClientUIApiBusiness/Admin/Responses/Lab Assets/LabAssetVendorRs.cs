using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models.Lims6000.LabAssets;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Lab_Assets;

public class LabAssetVendorRs
{
    public int LabAssetVendorId { get; set; }
    // @validation: uniqueness constraint(Name)
    [StringLength(250)]
    public string Name { get; set; }
    [StringLength(250)]
    public string Address1 { get; set; }
    [StringLength(250)]
    public string Address2 { get; set; }
    [StringLength(250)]
    public string City { get; set; }
    [StringLength(250)]
    public string State { get; set; }
    // Zipcode format.
    [StringLength(250)]
    public string PostalCode { get; set; }
    [StringLength(250)]
    public string Country { get; set; }
    [StringLength(250)]
    public string Phone { get; set; }
    [StringLength(250)]
    public string Fax { get; set; }
    [StringLength(250)]
    public string ContactName { get; set; }
    [StringLength(250)]
    public string Email { get; set; }
    [StringLength(250)]
    public string Website { get; set; }
    [Column(TypeName = "nvarchar(50)")]
    // Dropdown control.  Get choices from AdminSelectors.LabAssetVendorStatus
    public string Status { get; set; }
    
    // Defaults to true on new.
    public bool Active { get; set; } = true;
    
    public int LabId { get; set; }

    public static async Task<List<LabAssetVendorRs>> FetchLabAssetVendors(IQueryable<LabAssetVendor> query)
    {
        var ret = await query.Select(lav => new LabAssetVendorRs
        {
            LabAssetVendorId = lav.Id,
            Name = lav.Name,
            Address1 = lav.Address1,
            Address2 = lav.Address2,
            City = lav.City,
            State = lav.State,
            PostalCode = lav.PostalCode,
            Country = lav.Country,
            Phone = lav.Phone,
            Fax = lav.Fax,
            ContactName = lav.ContactName,
            Email = lav.Email,
            Website = lav.Website,
            Status = lav.Status.ToString(),
            Active = lav.Active,
            LabId = lav.LabId
        }).ToListAsync();

        return ret;
    }

    public static async Task UpsertFromResponses(
        List<LabAssetVendorRs> responses,
        List<LabAssetVendor> existingVendors,
        NCLimsContext context)
    {
        foreach (var response in responses)
        {
            LabAssetVendor vendor;
            if (response.LabAssetVendorId <= 0)
            {
                vendor = new LabAssetVendor();
                context.Add(vendor);
            }
            else
            {
                vendor = existingVendors
                             .SingleOrDefault(v => v.Id == response.LabAssetVendorId)
                         ?? throw new InvalidOperationException($"Unknown lab asset vendor with Id: {response.LabAssetVendorId}");
            }

            vendor.Name = response.Name;
            vendor.Address1 = response.Address1;
            vendor.Address2 = response.Address2;
            vendor.City = response.City;
            vendor.State = response.State;
            vendor.PostalCode = response.PostalCode;
            vendor.Country = response.Country;
            vendor.Phone = response.Phone;
            vendor.Fax = response.Fax;
            vendor.ContactName = response.ContactName;
            vendor.Email = response.Email;
            vendor.Website = response.Website;
            vendor.Status = Enum.Parse<LabAssetVendorStatus>(response.Status!);
            vendor.Active = response.Active;
            vendor.LabId = response.LabId;
        }
    }

    public static ValidationResult Validate(LabAssetVendorRs vendorRs, List<LabAssetVendorRs> vendorRss, int labId)
    {
        var validator = new LabAssetVendorRsValidator(vendorRss, labId);
        var validationResult = validator.Validate(vendorRs);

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

public class LabAssetVendorRsValidator : AbstractValidator<LabAssetVendorRs>
{
    private readonly List<LabAssetVendorRs> _vendorRss;
    private readonly int _labId;

    public LabAssetVendorRsValidator()
    {
    }

    public LabAssetVendorRsValidator(List<LabAssetVendorRs> vendorRss, int labId)
    {
        _vendorRss = vendorRss;
        _labId = labId;

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(250).WithMessage("Name cannot exceed 250 characters");

        RuleFor(x => x.Address1)
            .MaximumLength(250).WithMessage("Address1 cannot exceed 250 characters");

        RuleFor(x => x.Address2)
            .MaximumLength(250).WithMessage("Address2 cannot exceed 250 characters");

        RuleFor(x => x.City)
            .MaximumLength(250).WithMessage("City cannot exceed 250 characters");

        RuleFor(x => x.State)
            .MaximumLength(250).WithMessage("State cannot exceed 250 characters");

        RuleFor(x => x.PostalCode)
            .MaximumLength(250).WithMessage("Postal Code cannot exceed 250 characters");

        RuleFor(x => x.Country)
            .MaximumLength(250).WithMessage("Country cannot exceed 250 characters");

        RuleFor(x => x.Phone)
            .MaximumLength(250).WithMessage("Phone cannot exceed 250 characters");

        RuleFor(x => x.Fax)
            .MaximumLength(250).WithMessage("Fax cannot exceed 250 characters");

        RuleFor(x => x.ContactName)
            .MaximumLength(250).WithMessage("Contact Name cannot exceed 250 characters");

        RuleFor(x => x.Email)
            .MaximumLength(250).WithMessage("Email cannot exceed 250 characters")
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email)).WithMessage("Please enter a valid email address");

        RuleFor(x => x.Website)
            .MaximumLength(250).WithMessage("Website cannot exceed 250 characters");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status is required")
            .Must(BeValidLabAssetVendorStatus).WithMessage("Please enter a valid Lab Asset Vendor Status");

        RuleFor(x => x.LabId)
            .Equal(_labId).WithMessage($"Lab ID must equal {_labId}");

        RuleFor(x => x)
            .Must((vendorRs, _) => !HasDuplicateName(vendorRs, vendorRss))
            .WithMessage("A vendor with this name already exists. Vendor names must be unique.");
    }

    private bool BeValidLabAssetVendorStatus(string status)
    {
        if (string.IsNullOrEmpty(status)) return false;
        return Enum.TryParse<LabAssetVendorStatus>(status, out _);
    }

    private bool HasDuplicateName(LabAssetVendorRs vendorRs, IEnumerable<LabAssetVendorRs> existingVendors)
    {
        return existingVendors.Any(x =>
            x.Name == vendorRs.Name &&
            // Don't flag the item as a duplicate of itself when updating
            // For new items (ID <= 0) this comparison won't match existing items
            x.LabAssetVendorId != vendorRs.LabAssetVendorId);
    }
}