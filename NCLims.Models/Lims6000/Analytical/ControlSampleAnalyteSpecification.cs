namespace NCLims.Models.Lims6000.Analytical;

public abstract class ControlSampleAnalyteSopSpecification : BaseModel
{
    public int AnalyteId { get; set; }
    public Analyte Analyte { get; set; }
    public double ExpectedRecovery { get; set; }
    public int? QCType { get; set; }
}

public class PrepBatchControlSampleAnalyteSopSpecification : ControlSampleAnalyteSopSpecification
{
    public int PrepBatchSopControlSampleId { get; set; }
    public PrepBatchSopControlSample PrepBatchSopControlSample { get; set; }
}

public class AnalyticalBatchControlAnalyteSopSpecification : ControlSampleAnalyteSopSpecification
{
    public int AnalyticalBatchSopControlSampleId { get; set; }
    public AnalyticalBatchSopControlSample AnalyticalBatchSopControlSample { get; set; }
}