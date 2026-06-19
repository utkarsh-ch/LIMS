using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using NCLims.Models.DTOs;
using NCLims.Models.Lims6000.LabAssets;

namespace NCLims.Business.Lims6000.LabAssets;

public class DurableLabAssetVm : LabAssetVm
{
    public Guid UniqueId { get; set; }
    public int LabAssetTypeId { get; set; }
    public bool OutOfService { get; set; }
    public DateTime? LastCalibratedOn { get; set; }
    public DateTime? NextCalibrationOn { get; set; }
    public DateTime? PurchasedOn { get; set; }
    public DateTime? RetireOn { get; set; }
    [StringLength(250)] public string Location { get; set; }

    [StringLength(250)] public string Model { get; set; }
    public string Manifacturer { get; set; }
    [StringLength(250)] public string SerialNr { get; set; }
    public int? CalibrationCoordinatorId { get; set; }
    public string? CalibrationCoordinator { get; set; } //=> CalibrationCoordinatorSelector.Key(CalibrationCoordinatorId);
    public int? AssetOwnerId { get; set; }
    public string? AssetOwner { get; set; } //=> AssetOwnerSelector.Key(AssetOwnerId);
    public SelectorVm CalibrationCoordinatorSelector { get; set; }
    public SelectorVm AssetOwnerSelector { get; set; }

    public void UpdateLabAsset(DurableLabAsset model)
    {
        model.NCTLId = NCTLId;
        model.LabAssetTypeId = LabAssetTypeId;
        model.Manufacturer = Manifacturer;
        model.OutOfService = OutOfService;
        model.LastCalibratedOn = LastCalibratedOn;
        model.NextCalibrationOn = NextCalibrationOn;
        model.PurchasedOn = PurchasedOn;
        model.RetireOn = RetireOn;
        model.Location = Location;
        model.Model = Model;
        model.SerialNr = SerialNr;
        model.CalibrationCoordinatorId = CalibrationCoordinatorId;
        model.AssetOwnerId = AssetOwnerId;
        base.UpdateLabAsset(model);
    }

    public static IQueryable<DurableLabAssetVm> ProjectToDurableLabAssetVms(IQueryable<DurableLabAsset> query)
    {
        var result = query.Select(q => new DurableLabAssetVm
        {
            Id = q.Id,
            NCTLId = q.NCTLId,
            Active = q.Active,
            UseInBatch = q.LabAssetBatchObjects.Any(),
            OutOfService = q.OutOfService,
            LastCalibratedOn = q.LastCalibratedOn,
            NextCalibrationOn = q.NextCalibrationOn,
            PurchasedOn = q.PurchasedOn,
            RetireOn = q.RetireOn,
            Location = q.Location,
            Model = q.Model,
            SerialNr = q.SerialNr,
            LabAssetTypeId = q.LabAssetTypeId,
            Manifacturer = q.Manufacturer,
            CalibrationCoordinatorId = q.CalibrationCoordinator == null ? null : q.CalibrationCoordinator.Id,
            AssetOwnerId = q.AssetOwner == null ? null : q.AssetOwner.Id,
            CalibrationCoordinator = q.CalibrationCoordinator == null ? null : q.CalibrationCoordinator.FirstName + " " + q.CalibrationCoordinator.LastName,
            AssetOwner = q.AssetOwner == null ? null : q.AssetOwner.FirstName + " " + q.AssetOwner.LastName

        });

        return result;
    }
}