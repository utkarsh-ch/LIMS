using System.Collections.Generic;
using NCLims.Models.Lims6000;

namespace NCLims.Business.Lims6000;

public class NotBatchedSamplesDto
{
    public int BatchSopId { get; set; }
    public string BatchSopName { get; set; }
    public string BatchSopFullName { get; set; }
    public int SampleId { get; set; }
    public PrepBatchSampleVm Sample { get; set; }
    public int PanelGroupId { get; set; }
    public string PanelGroupName { get; set; }
}

public class BatchStateVm
{
    public IEnumerable<PrepBatchState> BatchStates { get; set; }
    public int Count { get; set; }
}
