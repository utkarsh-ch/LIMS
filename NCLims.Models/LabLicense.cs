using System;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

public class LabLicense : BaseModel
{
    [Required]
    [StringLength(150)]
    public string Name { get; set; }
    [Required]
    [StringLength(150)]
    public string LicenseNumber { get; set; }
    [StringLength(150)]
    public string SandBoxLicense { get; set; }
    public DateTime? LastFetchDateMetrc { get; set; }
    public int ClientLicenseCategoryId { get; set; }
    [Required]
    public int StateId { get; set; }
    public State State { get; set; }
    [Required]
    public int LabId { get; set; }
    public int? CCLabLicenseId { get; set; }
    public Lab Lab { get; set; }
    public ClientLicenseCategory ClientLicenseCategory { get; set; }
}