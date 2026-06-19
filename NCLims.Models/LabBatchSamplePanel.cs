using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace NCLims.Models;

public class LabBatchSamplePanel : BaseModel
{
    public int LabBatchId { get; set; }
    public LabBatch LabBatch { get; set; }
    public int SamplePanelId { get; set; }
 //   public SamplePanel SamplePanel { get; set; }
    public LabBatch.LabBatchType BatchType { get; set; }
    public LabBatchSamplePanelStatus Status { get; set; }
    public DateTime? StatusModifiedOn { get; set; }
    public int? StatusModifiedBy { get; set; }
    [ForeignKey("StatusModifiedBy")]
    public ApplicationUser ModifiedByUser { get; set; }

    public enum LabBatchSamplePanelStatus
    {
        [Description("In Process")]
        InProcess = 1,
        [Description("Completed")]
        Completed = 2
    }
}