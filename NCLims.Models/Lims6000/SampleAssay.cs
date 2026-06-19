using System.Collections.Generic;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Models.Lims6000;

public class SampleAssay : BaseModel
{
    public PassFailComplete PassFailComplete { get; set; }

    public int SampleId { get; set; }
    public Sample Sample { get; set; }
    public int PrepBatchSopId { get; set; }
    public PrepBatchSop PrepBatchSop { get; set; }
    public int AnalyticalBatchSopId { get; set; }
    public AnalyticalBatchSop AnalyticalBatchSop { get; set; }
    public int AssayId { get; set; }
    public Assay Assay { get; set; }
    public int? TestCategoryId { get; set; }
    public TestCategory TestCategory { get; set; }
    public ICollection<AssayRequest> AssayRequests { get; set; } = [];

    #region After Batch Creation
    public virtual ICollection<SampleAnalyteReportableResult> SampleAnalyteReportableResults { get; set; } = [];
    #endregion
}