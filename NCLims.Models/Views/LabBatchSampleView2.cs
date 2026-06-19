using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace NCLims.Models.Views;

public class LabBatchSampleView2
{
    // Analysis
    public string AnalysisAnalystInitials { get; set; }
    public int? AnalysisLabBatchId { get; set; }
    public string AnalysisLabBatchNr { get; set; }
    public LabBatchSamplePanel.LabBatchSamplePanelStatus? AnalysisBatchStatus { get; set; }
    public LabBatch.LabBatchType? AnalysisBatchType { get; set; }
    public int? AnalysisBatchSamplePanelId { get; set; }

    //Prep
    public string PrepAnalystInitials { get; set; }
    public int? PrepLabBatchId { get; set; }
    public string PrepLabBatchNr { get; set; }
    public LabBatchSamplePanel.LabBatchSamplePanelStatus? PrepBatchStatus { get; set; }
    public LabBatch.LabBatchType? PrepBatchType { get; set; }
    public int? PrepBatchSamplePanelId { get; set; }

    // Remaining
    public string ClientName { get; set; }
    public string ClientLicenseNumber { get; set; }
    public string ItemName { get; set; }
    public string ItemCategoryName { get; set; }
    public string ItemTypeName { get; set; }
    public Guid LabBatchSampleViewId { get; set; }
    public int LabId { get; set; }
    public int LabSampleNr { get; set; }
    public string LabSampleNrString => LabSampleNr.ToString();
    public int ManifestId { get; set; }
    public string MetrcPackageNr { get; set; }
    [Obsolete("No longer used.", false)]
    public DateTime NeededBy { get; set; }
    public string PanelGroupName { get; set; }
    public int PanelType { get; set; }
    public DateTime ReceivedOn { get; set; }
    public bool Rush { get; set; }
    public int SampleId { get; set; }
    public string SampleNotes { get; set; }
    public bool SampleEarlyStartDeferred { get; set; }
    public int SamplePanelId { get; set; }
    public bool SamplePanelIsEarlyStart { get; set; }
    public bool PotencyOffTarget { get; set; }
    public double? GrossWeight { get; set; }
}
    