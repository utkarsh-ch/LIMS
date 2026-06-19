using System.Collections.Generic;

namespace NCLims.Models.Lims6000;

public class AssayBundle : BaseModel
{
    public string Name { get; set; }
    public string Slug { get; set; }
    public int? TestCategoryId { get; set; }
    public TestCategory TestCategory { get; set; }
    public int LabId { get; set; }
    public Lab Lab { get; set; }
    public ICollection<Assay> Assays { get; set; } = [];
}