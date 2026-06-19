using System;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models.Lims6000.LabAssets;

// disc = "dur"
public class DurableLabAsset : LabAsset
{
    public bool OutOfService { get; set; }
    public DateTime? LastCalibratedOn { get; set; }
    public DateTime? NextCalibrationOn { get; set; }
    public DateTime? PurchasedOn { get; set; }
    public DateTime? RetireOn { get; set; }
    [StringLength(250)]
    public string Location { get; set; }
    [StringLength(250)]
    public string Manufacturer { get; set; }
    [StringLength(250)]
    public string Model { get; set; }
    [StringLength(250)]
    public string SerialNr { get; set; }
    public int? CalibrationCoordinatorId { get; set; }
    public ApplicationUser CalibrationCoordinator { get; set; }
    public int? AssetOwnerId { get; set; }
    public ApplicationUser AssetOwner { get; set; }

    public InstrumentPeripheral InstrumentPeripheral { get; set; }
}