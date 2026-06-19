namespace NCLims.Models.Lims6000;

public class PrepBatchSopAnalyticalBatchSop : EffectiveDateBaseModel
{
    public int PrepBatchSopId { get; set; }

    public PrepBatchSop PrepBatchSop { get; set; }
    public int AnalyticalBatchSopId { get; set; }
    public AnalyticalBatchSop AnalyticalBatchSop { get; set; }
}