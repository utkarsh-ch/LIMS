using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace NCLims.Models;

public class LabBatch : BaseModel
{
    public DateTime BatchedOn { get; set; }
    [Required]
    [StringLength(50)]
    public string LabBatchNr { get; set; }
    public int? AnalystId { get; set; }
    public ApplicationUser Analyst { get; set; }
    public int LabId { get; set; }
    public Lab Lab { get; set; }
    public LabBatchType BatchType { get; set; }

    public virtual ICollection<LabBatchSamplePanel> LabBatchSamplePanels { get; set;  } = new List<LabBatchSamplePanel>();

    public enum LabBatchType
    {
        [Description("Not Batched")]
        NotBatched = 1,
        [Description("Prep")]
        Prep = 2,
        [Description("Analysis")]
        Analysis = 3,
    }
}