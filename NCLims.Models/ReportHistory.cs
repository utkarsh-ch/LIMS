using System;

namespace NCLims.Models;

public class ReportHistory : BaseModel
{
    public int ReportFileId { get; set; }
    public ReportFile ReportFile { get; set; }
    public int SamplePanelId { get; set; }
 //   public SamplePanel SamplePanel { get; set; }
    public DateTime ReportedOn { get; set; }
    public int ApplicationUserId { get; set; }
    public ApplicationUser User { get; set; }
}