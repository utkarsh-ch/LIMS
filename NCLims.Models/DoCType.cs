using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

public class DoCType : BaseModel
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; }
    public int LabId { get; set; }
    public ICollection<UserDoC> UserDoCs { get; set; }
}