using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

public class ClientLicenseType : BaseModel, INamedModel
{
    [Required]
    [StringLength(150)]
    public string Name { get; set; }
    [StringLength(250)]
    public string Description { get; set; }
    public string LicenseFormat { get; set; }
    public int StateId { get; set; }
    public State State { get; set; }
    public int ClientLicenseCategoryId { get; set; }
    public ClientLicenseCategory ClientLicenseCategory { get; set; }
    public virtual ICollection<ClientStateLicense> ClientLicenses { get; set; } = new List<ClientStateLicense>();
}