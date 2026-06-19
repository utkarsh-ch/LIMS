namespace NCLims.Business.Lims6000.Results;

public class InternalStandardResultsSamplePeakAreaVm
{
    public int AnalyticalSampleId { get; set; }
    public string BatchSampleNr { get; set; }
    public string? BatchSampleType { get; set; }
    public string DataFileName { get; set; } = "SSC_000_111.txt";
    public int SampleOrder { get; set; }
    public double? PeakArea { get; set; }
    public StdDeviationType StdDeviationType { get; set; } = StdDeviationType.None;
    public bool ExcludeFromStats { get; set; } = false;
}

public enum StdDeviationType
{
    None,
    OutsideWarningStd,
    OutsideConfidenceStd,
    OutsideTestStd
}