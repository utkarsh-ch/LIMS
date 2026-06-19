using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace NCLims.Models.Lims6000.LabAssets;

// disc = "pur"
public class PurchasedReagentLabAsset : ReagentLabAsset
{
    [StringLength(250)]
    public string PurchaseOrder { get; set; }
    [StringLength(250)]
    public string Manufacturer { get; set; }
    [StringLength(250)]
    public string PartNumber { get; set; }
    [StringLength(250)]
    public string StandardSolvent { get; set; }
    [Precision(18,2)]
    public decimal? Concentration { get; set; }
    [StringLength(50)]
    public string ConcUoM { get; set; }
    [Precision(18, 2)]
    public decimal? Quantity { get; set; }
    [StringLength(50)]
    public string QuantityUoM { get; set; }
    [Precision(18, 2)]
    public decimal? UnitSize { get; set; }
    [StringLength(50)]
    public string UnitSizeUoM { get; set; }
    public DateTime? ReceivedOn { get; set; }
    public int? ReceivedById { get; set; }
    public ApplicationUser ReceivedBy { get; set; } 
    public string Notes { get; set; }
    [StringLength(250)]
    public string LotNumber { get; set; }
    [StringLength(250)]
    public string StorageLocation { get; set; }
    [StringLength(250)]
    public string StorageConditions { get; set; }
    public int? LabAssetVendorId { get; set; }
    public LabAssetVendor LabAssetVendor { get; set; }
    public ICollection<ReferenceStandardConcentration> ReferenceStandardConcentrations { get; set; } = [];
}