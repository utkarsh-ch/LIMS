using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

public class ClientUser : BaseModel
{
    [Required]
    [StringLength(150)]
    public string Email { get; set; }
    
    [Required]
    [StringLength(150)]
    public string FirstName { get; set; }
    
    [Required]
    [StringLength(150)]
    public string LastName { get; set; }
    
    [Required]
    public string PasswordHash { get; set; }
    
    // Refresh token for JWT authentication
    public string RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }
    
    // Client association
    [Required]
    public int ClientId { get; set; }
    public Client Client { get; set; }
    
    // Account status
    public bool IsActive { get; set; } = true;
    public bool EmailConfirmed { get; set; } = false;
    public DateTime? LastLoginDate { get; set; }
    
    // Password reset functionality
    public string PasswordResetToken { get; set; }
    public DateTime? PasswordResetTokenExpiry { get; set; }
    
    // Email verification
    public string EmailVerificationToken { get; set; }
    public DateTime? EmailVerificationTokenExpiry { get; set; }
    
    // Account lockout
    public int FailedLoginAttempts { get; set; } = 0;
    public DateTime? LockoutEndDate { get; set; }
    
    // Audit fields
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedOn { get; set; }
    
    // User roles
    public virtual ICollection<ClientUserRole> UserRoles { get; set; } = new List<ClientUserRole>();
}