
namespace NCLims.Models.Enums
{
    public enum ReplicateRequestStatus
    {
        Requested,
        InPrep,
        OnInstrument,
        RFR, // Ready for Review
        NFA, // No Further Action
        Completed
    }
}
