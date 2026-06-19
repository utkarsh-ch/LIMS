using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

public class ClientLicenseCategory : BaseModel
{
    [Required]
    [StringLength(150)]
    public string Name { get; set; }
    [StringLength(250)]
    public string Description { get; set; }
    public ICollection<LabLicense> LabLicenses { get; set; }
}