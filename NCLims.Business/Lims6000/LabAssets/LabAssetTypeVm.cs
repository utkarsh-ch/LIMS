using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using NCLims.Models.DTOs;
using NCLims.Models.Lims6000.LabAssets;

namespace NCLims.Business.Lims6000.LabAssets;

public class LabAssetTypeVm
{
    public int Id { get; set; }
    [Required]
    [StringLength(150)]
    public string Category { get; set; }
    [StringLength(150)]
    public string SubCategory { get; set; }
    [StringLength(150)]
    public string SubSubCategory { get; set; }
    [StringLength(250)]
    public string Specification { get; set; } // i.e. PO Number, SOP document reference, ...
    public string AssetType { get; set; }
    public bool Active { get; set; }
    public List<string> WhereUsed { get; set; }
    public SelectorVm AssetTypeSelector { get; set; }
    public bool ReferenceStandard { get; set; }
    public string? ConcentrationUoM { get; set; }
    public bool IsReagentPrepLogBatchSop { get; set; }
    public static IQueryable<LabAssetTypeVm> ProjectToLabAssetTypeVm(IQueryable<LabAssetType> query)
    {
        var ret = query
            .Select(q => new LabAssetTypeVm
            {
                Id = q.Id,
                Specification = q.Specification,
                Category = q.Category,
                SubCategory = q.SubCategory,
                SubSubCategory = q.SubSubCategory,
                AssetType = q.AssetType.ToString(),
                Active = q.Active,
                ReferenceStandard = q.ReferenceStandard,
                ConcentrationUoM = q.ConcentrationUoM,
                WhereUsed = q.LabAssetSopFields.Select(f => "Sop " + f.BatchSop.Sop + " v" + f.BatchSop.Version + " " + f.BatchSop.Name).ToList(),
                IsReagentPrepLogBatchSop = q.ReagentPrepLogBatchSops.Count > 0
            });
        return ret;
    }

    public static LabAssetType CreateLabAssetType(LabAssetTypeVm vm)
    {
        var labAssetType = new LabAssetType();
        vm.UpdateLabAssetType(labAssetType);
        return labAssetType;
    }

    public void UpdateLabAssetType(LabAssetType model)
    {
        //  model.Name = Name;
        model.Specification = Specification;
        model.Category = Category;
        model.SubCategory = SubCategory;
        model.SubSubCategory = SubSubCategory;
        model.AssetType = AssetTypeSelector.ToEnum<AssetType>(AssetType);
        model.Active = Active;
    }
}