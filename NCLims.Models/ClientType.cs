using System;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

[Obsolete("Replaced by ClientLicenseType")]
public class ClientType : BaseModel
{
    [Required]
    [StringLength(150)]
    public string Name { get; set; }
}