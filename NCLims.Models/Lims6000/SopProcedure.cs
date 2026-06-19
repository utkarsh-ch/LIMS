using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models.Lims6000;

public class SopProcedure : BaseModel
{
    [Required]
    [StringLength(50)]
    public string Section { get; set; }
    [Required]
    [StringLength(50)]
    public string ProcedureName { get; set; }
    [Required]
    [StringLength(250)]
    public int BatchSopId { get; set; }
    public BatchSop BatchSop { get; set; }
    public ICollection<SopProcedureItem> SopProcedureItems { get; set; } = new List<SopProcedureItem>();
}