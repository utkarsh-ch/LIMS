namespace NCLims.Models.Lims6000;

public enum SopBatchPositionType
{
    None = 0,
    BeforeSamples = 1,
    AfterSamples = 2,
    BeforeAndAfterSamples = 3,
    EveryNSamples = 4,
}