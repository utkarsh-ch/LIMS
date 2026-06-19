using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

public class State : BaseModel, INamedModel
{
     
    [Required]
    [StringLength(150)]
    public string Name { get; set; }
    public bool IsDefault { get; set; }
    [Required]
    [StringLength(2)]
    public string Abbreviation { get; set; }
    [Required]
    [StringLength(150)]
    public string RegulationName { get; set; }
    public bool IncludeCoaFile { get; set; }
}