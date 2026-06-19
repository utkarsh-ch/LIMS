using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NCLims.Models.Lims6000.LabAssets;

public class LabAssetType : EffectiveDateBaseModel
{
    [StringLength(250)]
    public string Specification { get; set; } // i.e. PO Number, SOP document reference, ...
    [Required]
    [StringLength(250)]
    public string Category { get; set; }
    [StringLength(250)]
    public string SubCategory { get; set; }
    [StringLength(250)]
    public string SubSubCategory { get; set; }
    [StringLength(250)]
    public string StorageConditions { get; set; }
    public int LabId { get; set; }
    public bool ReferenceStandard { get; set; }
    [StringLength(250)]
    public string? ConcentrationUoM { get; set; }
    public Lab Lab { get; set; }
    [Column(TypeName = "nvarchar(50)")] 
    public AssetType AssetType { get; set; }

    // Used only for PreparedReagentLabAssetType
    public ICollection<ReagentPrepLogBatchSop> ReagentPrepLogBatchSops { get; set; } = [];

    public ICollection<LabAsset> LabAssets { get; set; } = [];
    public virtual ICollection<LabAssetSopField> LabAssetSopFields { get; set; } = [];
    public virtual ICollection<LabAssetTypeLabDocument> Documents { get; set; } = [];
    public ICollection<ReferenceStandardCompound> ReferenceStandardCompounds { get; set; }
}