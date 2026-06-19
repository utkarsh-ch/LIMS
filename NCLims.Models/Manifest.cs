using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NCLims.Models;

public class Manifest : BaseModel
{
    public static string MetrcManifestIdRegex = @"^\d{10}$";

    [StringLength(50)]
    [Required(ErrorMessage = "METRC Manifest # is required.")]
    [RegularExpression(@"^\d{10}$",
        ErrorMessage = "Must be 10 digits")]
    public string MetrcManifestId { get; set; }

    [StringLength(50)] public string ConfidentCannabisId { get; set; }
    public int LabManifestNr { get; set; }
    public DateTime ReceivedOn { get; set; }
    [Obsolete("No longer used.", false)]
    public DateTime NeededBy { get; set; }

    //[Obsolete("Manifests are now under License", true)]
    //public int ClientId { get; set; }
    //[Obsolete("Manifests are now under License", true)]
    //public Client Client { get; set; }
    [Obsolete("Manifests are now under License", true)]
    public string ClientLicense { get; set; }

    public int? ClientStateLicenseId { get; set; }
    public ClientStateLicense ClientStateLicense { get; set; }
    public int LabId { get; set; }
    public int StateId { get; set; }
    public State State { get; set; }
    public Lab Lab { get; set; }
    public bool NewBatch { get; set; }
    [StringLength(500)]
    public string? DuplicateSourcePackageReason { get; set; }
    public virtual ICollection<Sample> Samples { get; set; } = new List<Sample>();
    public virtual TransferMetrc TransferMetrc { get; set; }
    public virtual ICollection<ReportFile> ReportFiles { get; set; } = new List<ReportFile>();

    [Column("VehicleLicensePlateNumber")]
    public string DriverVehicleLicenseNumber { get; set; }
    public enum DayFilterType
    {
        [Description(" 7 Days")] Days7 = 7,
        [Description("15 Days")] Days15 = 15,
        [Description("30 Days")] Days30 = 30,
        [Description("60 Days")] Days60 = 60,
        [Description("90 Days")] Days90 = 90,
        [Description("All")] All = 0
    }
}