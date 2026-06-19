using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

public class AnalyteCoAFormat : DynamicRowModel
{
    [StringLength(150)]
    public string CoaName { get; set; }
    [StringLength(50)]
    public string Superscript { get; set; }
    public int CoaOrder { get; set; }
    public bool BoldStyle { get; set; }
    public int LabId { get; set; }
    public Lab Lab { get; set; }
}