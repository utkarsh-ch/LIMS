using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using NCLims.Data.Utilities;
using NCLims.Models.DTOs;
using NCLims.Models.Lims6000.LabAssets;

namespace NCLims.Business.Lims6000.LabAssets;

public class PurchasedReagentLabAssetVm : ReagentLabAssetVm
{
    public Guid UniqueId { get; set; }
    public int LabAssetTypeId { get; set; }
    public string PurchaseOrder { get; set; }
    public string Manufacturer { get; set; }
    public string PartNumber { get; set; }
    public string LotNumber { get; set; }
    public string StandardSolvent { get; set; }
    [Precision(18, 2)]
    public decimal? Concentration { get; set; }
    public string ConcUoM { get; set; }
    [Precision(18, 2)]
    public decimal? Quantity { get; set; }
    public string QuantityUoM { get; set; }
    [Precision(18, 2)]
    public decimal? UnitSize { get; set; }
    public string UnitSizeUoM { get; set; }
    public DateTime? ReceivedOn { get; set; }
    public int? ReceivedById { get; set; }
    public string ReceivedBy { get; set; }
    // public DateTime? ExpiresOn { get; set; }
    public string Notes { get; set; }
    public string LabAssetVendor { get; set; }
    public string StorageLocation { get; set; }
    public string StorageConditions { get; set; }
    // public string Status { get; set; }

    public SelectorVm ConcUoMSelector { get; set; }
    public SelectorVm QuantityUoMSelector { get; set; }
    public SelectorVm UnitSizeUoMSelector { get; set; }
    public SelectorVm StorageConditionsSelector { get; set; }
    public SelectorVm StorageLocationsSelector { get; set; }
    public SelectorVm LabAssetVendorSelector { get; set; }
    public SelectorVm ReceivedBySelector { get; set; }
    public SelectorVm StatusSelector { get; set; }
    [StringLength(250)]
    public string? MeasuredConcentrationHeader { get; set; }
    public IList<ReferenceStandardConcentrationVm> ReferenceStandardConcentrations { get; set; }


    public void UpdateLabAsset(PurchasedReagentLabAsset model)
    {
        model.LabAssetTypeId = LabAssetTypeId;
        model.PurchaseOrder = PurchaseOrder;
        model.Manufacturer = Manufacturer;
        model.PartNumber = PartNumber;
        model.LotNumber = LotNumber;
        model.StandardSolvent = StandardSolvent;
        model.Concentration = Concentration;
        model.ConcUoM = ConcUoM;
        model.Quantity = Quantity;
        model.QuantityUoM = QuantityUoM;
        model.UnitSize = UnitSize;
        model.UnitSizeUoM = UnitSizeUoM;
        model.ReceivedOn = ReceivedOn;
        model.ReceivedById = ReceivedById;
        model.Notes = Notes;
        model.StorageLocation = StorageLocation;
        model.StorageConditions = StorageConditions;
        model.Notes = Notes;
        model.LabAssetVendorId = string.IsNullOrEmpty(LabAssetVendor) ? null : LabAssetVendorSelector.Value(LabAssetVendor).Value;
        base.UpdateLabAsset(model);
    }


    public static IQueryable<PurchasedReagentLabAssetVm> ProjectToPurchasedReagentLabAssetVms(
        IQueryable<PurchasedReagentLabAsset> query)
    {
        var result = query.Select(q => new PurchasedReagentLabAssetVm
        {
            Id = q.Id,
            NCTLId = q.NCTLId,
            Active = q.Active,
            UseInBatch = q.LabAssetBatchObjects.Any(),
            PurchaseOrder = q.PurchaseOrder,
            Manufacturer = q.Manufacturer,
            PartNumber = q.PartNumber,
            LotNumber = q.LotNumber,
            StandardSolvent = q.StandardSolvent,
            Concentration = q.Concentration,
            ConcUoM = q.ConcUoM,
            Quantity = q.Quantity,
            QuantityUoM = q.QuantityUoM,
            UnitSize = q.UnitSize,
            UnitSizeUoM = q.UnitSizeUoM,
            ReceivedOn = q.ReceivedOn,
            ReceivedById = q.ReceivedBy == null ? null : q.ReceivedBy.Id,
            Notes = q.Notes,
            LabAssetVendor = q.LabAssetVendor.Name,
            LabAssetTypeId = q.LabAssetTypeId,
            StorageConditions = q.StorageConditions,
            StorageLocation = q.StorageLocation,
            Status = q.Status.GetDescription(),
            ExpiresOn = q.ExpiresOn,
            ReceivedBy = q.ReceivedBy == null ? null : q.ReceivedBy.FirstName + " " + q.ReceivedBy.LastName,
            MeasuredConcentrationHeader = "Measured Conc (" + q.LabAssetType.ConcentrationUoM + ")",
            ReferenceStandardConcentrations = q.ReferenceStandardConcentrations
            .Select(r => new ReferenceStandardConcentrationVm
            {
                Id = r.Id,
                ChromatographicPurity = r.ChromatographicPurity ?? 0,
                MeasuredConcentration = r.MeasuredConcentration ?? 0,
                PurchasedReagentLabAssetId = q.Id,
            }).ToList()
        });

        return result;
    }
}