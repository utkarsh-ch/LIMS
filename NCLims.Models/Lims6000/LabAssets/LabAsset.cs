using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models.Lims6000.LabAssets;

public abstract class LabAsset : EffectiveDateBaseModel
{
    [Required]
    [StringLength(50)]
    public string NCTLId { get; set; }
    public int LabAssetTypeId { get; set; }
    public LabAssetType LabAssetType { get; set; }
    public ICollection<LabAssetBatchObject> LabAssetBatchObjects { get; set; } = [];
    public ICollection<LabAssetLabDocument> Documents { get; set; } = [];
}

