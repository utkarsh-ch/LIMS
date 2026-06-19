using System.Collections.Generic;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    /// <summary>
    /// Response model for paginated sample queue data
    /// TODO: Implement full paging logic and sample projection
    /// </summary>
    public class SampleQueuePagedResponse
    {
        public List<SampleQueueRs> Samples { get; set; } = new List<SampleQueueRs>();
        public int TotalSamples { get; set; }
        public int FilteredTotal { get; set; }  // Total matching current filters
        public int TotalInProgress { get; set; }
        public int TotalFailed { get; set; }
        public int TotalReadyToReport { get; set; }
        public int TotalRecentlyReported { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public int TotalDueToday { get; set; }
        public int TotalDueTomorrow { get; set; }
        public int TotalDPMEarlyStart { get; set; }
        public int TotalPassed { get; set; }
        public int TotalNotBatched { get; set; }
    }

    public class SampleQueueRs
    {
        public int SampleId { get; set; }
        public string SampleId_Display { get; set; }
        public string ManifestNumber { get; set; }
        public string Product { get; set; }
        public string Client { get; set; }
        public string TestCategory { get; set; }
        public string MetrcTag { get; set; }
        public bool CcOrderVerified { get; set; }
        public List<AssayBadgeRs> Assays { get; set; } = new List<AssayBadgeRs>();
        public string DueDateTime { get; set; }
        public string DueDateFormatted { get; set; }
        public string DueTimeFormatted { get; set; }
        public bool HasFailedTests { get; set; }
        public decimal? GrossWeight { get; set; }
        public string GrossWeightUnit { get; set; }
    }

    public class AssayBadgeRs
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsFailed { get; set; }
        public bool IsInProgress { get; set; }
        public bool IsNotStarted { get; set; }
        public int AssayType { get; set; }
    }
}
