namespace Lims6000.ClientUIApiBusiness.Requests;

public class SampleQueueFilterRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchTerm { get; set; }
    public string? ClientId { get; set; }
    public string[]? AssayIds { get; set; }
    public string[]? TestStatuses { get; set; }
    public string? SpecialFilter { get; set; }
    public string? DateRange { get; set; } = "30Days"; // For GetReportedSamples: "7Days", "30Days", "90Days", etc.
    public string? DueDateFilter { get; set; } // "DueToday", "DueTomorrow", "DPMEarlyStart"
    public DateTime? DueDateFrom { get; set; }
    public DateTime? DueDateTo { get; set; }
}

