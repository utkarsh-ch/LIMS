using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

public class ClientStateLicense : BaseModel
{
    [Required]
    [StringLength(150)]
    public string Name { get; set; }
    [Required]
    [StringLength(150)]
    public string LicenseNumber { get; set; }
    public int ClientLicenseTypeId { get; set; }
    public ClientLicenseType ClientLicenseType { get; set; }
    public int ClientId { get; set; }
    public int? CCLicenseId { get; set; }
    public Client Client { get; set; }
    public virtual ICollection<Manifest> Manifests { get; set; } = new List<Manifest>();
}