using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NCLims.Models;

public class TestCategory : BaseModel
{
    [Required]
    [StringLength(50)]
    public string Name { get; set; }
    [StringLength(250)]
    public string Description { get; set; }
    public int StateId { get; set; }
    public State State { get; set; }
    public int? CcTestPackageId { get; set; }

    [NotMapped]
    public virtual ICollection<NeededBy> NeededByList { get; set; }
}