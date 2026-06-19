namespace NCLims.Models;

public class AnalyteLimit : DynamicRowModel
{
    public double? UpperLimit { get; set; }
    public double? ServingLimitMg { get; set; }
    public double? ContainerLimitMg { get; set; }
    public int StateId { get; set; }
    public State State { get; set; }
}