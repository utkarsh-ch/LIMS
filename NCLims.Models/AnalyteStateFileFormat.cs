using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

public class AnalyteStateFileFormat : DynamicRowModel
{
    [StringLength(250)]
    public string ReportFileFormat { get; set; }
    public bool ReportPercent { get; set; }
    public int StateId { get; set; }
    public State State { get; set; }
}