using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

public class ClientRole : BaseModel
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; }
    
    [StringLength(250)]
    public string Description { get; set; }
    
    // Predefined role names as constants for consistency
    public const string Admin = "ClientAdmin";
    public const string User = "ClientUser";
    public const string Viewer = "ClientViewer";
    
    // Navigation property
    public virtual ICollection<ClientUserRole> UserRoles { get; set; } = new List<ClientUserRole>();
}