using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

public class PotencyCategory : BaseModel, INamedModel
{
    [Required]
    [StringLength(150)]
    public string Name { get; set; }
    [StringLength(250)]
    public string Description { get; set; }
    [Required]
    public int StateId { get; set; }
    public State State { get; set; }
}