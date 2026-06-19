using System;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

public class LabCounter : BaseModel
{
    public int LabId { get; set; }
    public Lab Lab { get; set; }
    [Required]
    [StringLength(50)]
    public string CounterName { get; set; }
    public DateTime? DateLastUpdatedUtc { get; set; }
    public int LastValue { get; set; }
}