using System;

namespace NCLims.Models.Views;

public class LabBatchSampleView
{
    public string AnalystInitials { get; set; }
    public LabBatchSamplePanel.LabBatchSamplePanelStatus? BatchStatus { get; set; }
    public LabBatch.LabBatchType? BatchType { get; set; }
    public Guid LabBatchSampleViewId { get; set; }
    public int? LabBatchSamplePanelId { get; set; }
    public int? PrepBatchSamplePanelId { get; set; }
    public int? AnalysisBatchSamplePanelId { get; set; }
    public string ItemCategoryName { get; set; }
    public string ItemTypeName { get; set; }
    public int? LabBatchId { get; set; }
    public string LabBatchNr { get; set; }
    public int LabId { get; set; }
    public int LabSampleNr { get; set; }
    public string LabSampleNrString => LabSampleNr.ToString();
    public string MetrcPackageNr { get; set; }
    public DateTime NeededBy { get; set; }
    public string PanelGroupName { get; set; }
    public DateTime ReceivedOn { get; set; }
    public int SampleId { get; set; }
    public int SamplePanelId { get; set; }
}