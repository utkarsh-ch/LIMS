using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

public class ItemType : BaseModel
{
    [Required]
    [StringLength(250)]
    public string Name { get; set; }
    public int StateId { get; set; }
    public State State { get; set; }
    public bool ReportPercent { get; set; }
    public ICollection<ItemCategory> ItemCategories { get; set; } = [];
}