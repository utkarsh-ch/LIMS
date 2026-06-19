using System.ComponentModel.DataAnnotations;

namespace NCLims.Models.Lims6000;

public class SopProcedureItem : BaseModel
{
    public int Order { get; set; }
    [StringLength(50)]
    public string ItemNumber { get; set; }
    [StringLength(500)]
    public string Text { get; set; }
    public int IndentLevel { get; set; }
    public int SopProcedureId { get; set; }
    public SopProcedure SopProcedure { get; set; }
}