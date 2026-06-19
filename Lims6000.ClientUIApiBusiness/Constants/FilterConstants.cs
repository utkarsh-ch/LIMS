namespace Lims6000.ClientUIApiBusiness.Constants;

public static class FilterConstants
{
    public const string ALL_CLIENTS = "all";
    public const string ALL_STATUSES = "all";
    public const string ALL_ASSAYS = "all";
}

public static class TestStatusConstants
{
    public const string NOT_BATCHED = "Not Batched";
    public const string IN_PREP = "In Prep";
    public const string AWAITING_ANALYSIS = "Awaiting Analysis";
    public const string ON_INSTRUMENT = "On Instrument";
    public const string DATA_REVIEW = "Data Review";
    public const string COMPLETED = "Completed";
    
    public static readonly string[] ALL_STATUSES = {
        NOT_BATCHED,
        IN_PREP,
        AWAITING_ANALYSIS,
        ON_INSTRUMENT,
        DATA_REVIEW,
        COMPLETED
    };
}