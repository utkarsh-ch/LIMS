using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NCLims.Models;

public class Lab : BaseModel
{
    [Required]
    [StringLength(250)]
    public string Name { get; set; }
    [Required]
    [StringLength(10)]
    public string Slug { get; set; }
    public Guid LabToken { get; set; }
    public int StateId { get; set; }
    public State State { get; set; }
    public string MarijuanaCoAUnc { get; set; }
    public string MarijuanaCoAWatermarkUnc { get; set; }
    public string ReportUnc { get; set; }
    public Guid? CcApiKey {get; set; }
    public string CcSecretKey {get; set; }
    public string MetrcVendorKey { get; set; }
    [StringLength(50)]
    public string ManifestReportFolder { get; set; }
    [StringLength(500)]
    public string Address { get; set; }
    [StringLength(50)]
    public string ContactEmail { get; set; }
    [StringLength(50)]
    public string ContactPhoneNumber { get; set; }
    [StringLength(30)]
    public string Code { get; set; }
    [StringLength(100)]
    public string SamplingMethod { get; set; }
    public virtual ICollection<LabLicense> LabLicenses { get; set; }

    [NotMapped]
    public virtual ICollection<TransferMetrc> Transfers { get; set; }
    [NotMapped]
    public virtual ICollection<NeededBy> NeededByList { get; set; }
    public virtual ICollection<UserLab> UserLabs { get; set; }
    
    // Lab-specific user roles and permissions
    public virtual ICollection<UserLabRole> UserLabRoles { get; set; }
    public virtual ICollection<UserLabPermission> UserLabPermissions { get; set; }
}