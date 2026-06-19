using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Users;

public class UserClaimRs
{
    // Primary Key.  No display, no edit.
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the primary key of the user associated with this claim.
    /// Foreign key to User.  Control can use AdminSelector.AllUsers
    /// Unique constraint(UserId, ClaimType, ClaimValue)
    /// </summary>
    [Required]
    public int? UserId { get; set; }

    /// <summary>
    /// Gets or sets the claim type for this claim.
    /// </summary>
    [Required]
    [StringLength(125)]
    public string? ClaimType { get; set; }

    /// <summary>
    /// Gets or sets the claim value for this claim.
    /// </summary>
    [Required]
    [StringLength(125)]
    public string? ClaimValue { get; set; }

}