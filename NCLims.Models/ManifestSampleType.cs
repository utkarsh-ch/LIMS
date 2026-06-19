using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using NCLims.Models.Lims6000;

namespace NCLims.Models;

public class ManifestSampleType : BaseModel
{
    [Required]
    [StringLength(10)]
    public string Slug { get; set; }
    [StringLength(250)]
    public string Name { get; set; }
    public int LabId { get; set; }
    public Lab Lab { get; set; }

    public List<Sample> Samples { get; set; }
    public List<ManifestSampleTypePrepBatchSop> ManifestSampleTypePrepBatchSop { get; set; }
}
