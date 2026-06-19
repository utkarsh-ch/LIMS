using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models.Lims6000.LabAssets;

public class ReferenceStandardCompound : BaseModel
{
    public int LabAssetTypeId { get; set; }
    public LabAssetType LabAssetType { get; set; }
    [Required]
    [StringLength(150)]
    public string StandardCas { get; set; }
    [Required]
    [StringLength(150)]
    public string StandardName { get; set; }
    public int AnalyteId { get; set; }
    public Analyte Analyte { get; set; }
    public double NominalConcentration { get; set; }
    public int? MixturePercent { get; set; }
    public ICollection<ReferenceStandardConcentration> ReferenceStandardConcentrations { get; set; }
}