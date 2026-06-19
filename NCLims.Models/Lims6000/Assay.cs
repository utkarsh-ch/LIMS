using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models.Lims6000;

public class Assay : BaseModel
{
    [Required] 
    [StringLength(150)] 
    public string Name { get; set; }
    [Required]
    [StringLength(50)]
    public string Slug { get; set; }
    public int LabId { get; set; }
    public Lab Lab { get; set; }
    public decimal? Price { get; set; }
    public ICollection<AssayBundle> AssayBundle { get; set; }
}
