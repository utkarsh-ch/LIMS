using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NCLims.Models;

public class Client : BaseModel
{
    [Required]
    [StringLength(150)]
    public string Name { get; set; }
    [StringLength(150)]
    public string DbaName { get; set; }
    [NotMapped]
    public string PreferredName => DbaName ?? Name;
    [StringLength(150)]
    public string ContactFirstName { get; set; }
    [StringLength(150)]
    public string ContactLastName { get; set; }
    [StringLength(150)]
    public string Address1 { get; set; }
    [StringLength(150)]
    public string Address2 { get; set; }
    [StringLength(150)]
    public string City { get; set; }
    [StringLength(150)]
    public string PostalCode { get; set; }
    [StringLength(150)]
    public string Phone { get; set; }
    [StringLength(150)]
    public string Email { get; set; }
    [Required]
    public int LabId { get; set; }

    [StringLength(150)]
    public string LimsClientApiID { get; set; }

    [StringLength(150)]
    public string LimsClientApiKey { get; set; }
    public Lab Lab { get; set; }
    public int? CcClientId { get; set; }
    public int? CcPrimaryAddressId { get; set; }
    public byte[] Logo { get; set; }
    public virtual ICollection<ClientStateLicense> ClientLicenses { get; set; } = [];
    public virtual ICollection<ClientPricing> ClientPricings { get; set; } = [];
    public virtual ICollection<ClientUser> ClientUsers { get; set; } = [];
    public virtual FileStorage FileStorage { get; set; }
    //public int StateId { get; set; }
    //public State State { get; set; }

}