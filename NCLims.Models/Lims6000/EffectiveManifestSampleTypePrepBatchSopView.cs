using System;

namespace NCLims.Models.Lims6000;

public class EffectiveManifestSampleTypePrepBatchSopView
{
    public int Id { get; set; }
    public int ManifestSampleTypeId { get; set; }
    public int PanelGroupId { get; set; }
    public int PrepBatchSopId { get; set; }
    public string SopGroup { get; set; }
    public string SopName { get; set; }
    public string SopVersion { get; set; }
    public int LabId { get; set; }
    public DateTime EffectiveOn { get; set; }
}