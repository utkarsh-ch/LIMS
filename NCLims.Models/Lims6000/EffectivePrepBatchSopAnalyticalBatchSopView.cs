using System;

namespace NCLims.Models.Lims6000;

public class EffectivePrepBatchSopAnalyticalBatchSopView
{
    public int Id { get; set; }
    public int PrepBatchSopId { get; set; }
    public int AnalyticalBatchSopId { get; set; }
    public DateTime EffectiveOn { get; set; }
    public string AnalyticalBatchSopName { get; set; }
    public string AnalyticalBatchSopVersion { get; set; }
    public int LabId { get; set; }
}