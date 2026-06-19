using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models.Lims6000;

public class SopEnumType : BaseModel
{
    [Required] 
    [StringLength(50)] 
    public string Name { get; set; }
    public ICollection<SopEnumTypeSopEnumItem> SopEnumTypeSopEnumItems { get; set; }
}

public class SopEnumItem : BaseModel
{
    [Required]
    [StringLength(50)]
    public string Name { get; set; }
    public ICollection<SopEnumTypeSopEnumItem> SopEnumTypeSopEnumItems { get; set; }
}

public class SopEnumTypeSopEnumItem : EffectiveDateBaseModel
{
    public int BatchSopId { get; set; }
    public BatchSop BatchSop { get; set; }
    public int SopEnumTypeId { get; set; }
    public SopEnumType SopEnumType { get; set; }
    public int SopEnumItemId { get; set; }
    public SopEnumItem SopEnumItem { get; set; }
}