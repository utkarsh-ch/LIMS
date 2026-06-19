namespace NCLims.Models.Lims6000.Analytical;

public enum AnalyticalBatchState
{
    Ready = 10,
    Acquiring = 20,
    Acquired = 30,
    PrimaryApproved = 40,
    SecondaryApproved = 50
}