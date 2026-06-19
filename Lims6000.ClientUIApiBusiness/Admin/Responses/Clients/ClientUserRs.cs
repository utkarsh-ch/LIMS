using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Clients
{
    /// <summary>
    /// Represents a client user who can log into the Customer Portal
    /// </summary>
    public class ClientUserRs
    {
        /// <summary>
        /// Primary key (no display, not editable)
        /// </summary>
        public int ClientUserId { get; set; }
        
        /// <summary>
        /// User email address (unique within client)
        /// @validation Required, email format, max 256 chars, unique within client
        /// @ui Standard email input
        /// </summary>
        public string? Email { get; set; }
        
        /// <summary>
        /// User's first name
        /// @validation Required, max 100 chars
        /// </summary>
        public string? FirstName { get; set; }
        
        /// <summary>
        /// User's last name  
        /// @validation Required, max 100 chars
        /// </summary>
        public string? LastName { get; set; }
        
        /// <summary>
        /// Foreign key to Client (no display, not editable)
        /// </summary>
        public int ClientId { get; set; }
        
        /// <summary>
        /// Whether user account is active
        /// @default true
        /// </summary>
        public bool IsActive { get; set; } = true;
        
        /// <summary>
        /// Whether email has been confirmed
        /// @default false for new users
        /// </summary>
        public bool EmailConfirmed { get; set; }
        
        /// <summary>
        /// Last successful login timestamp
        /// @ui Read-only display
        /// </summary>
        public DateTime? LastLoginDate { get; set; }
        
        /// <summary>
        /// List of role IDs assigned to user
        /// @validation At least one role required
        /// </summary>
        public List<int> RoleIds { get; set; } = new List<int>();
        
        /// <summary>
        /// Temporary password for new users (not persisted, only returned after creation)
        /// @ui Display only after creation
        /// </summary>
        [NotMapped]
        public string? TemporaryPassword { get; set; }
    }
}