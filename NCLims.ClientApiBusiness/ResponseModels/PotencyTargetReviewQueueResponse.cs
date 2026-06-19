using NCLims.Models.Enums;
using NCLims.Models;
using Swashbuckle.AspNetCore.Annotations;

namespace NCLims.ClientApiBusiness.ResponseModels
{
    public class PotencyTargetReviewQueueResultResponse
    {
        [SwaggerSchema(Description = "List of cannabinoid potency samples that need review")]
        public List<PotencyTargetReviewQueueResponse> Samples { get; set; }

        [SwaggerSchema(Description = "Total number of records matching the search criteria")]
        public int TotalRecords { get; set; }
    }

    public class PotencyTargetReviewQueueResponse
    {
        [SwaggerSchema(Description = "Name of the client who submitted the sample")]
        public string ClientName { get; set; }

        [SwaggerSchema(Description = "Unique identifier in the Confident Cannabis system")]
        public string ConfidentCannabisId { get; set; }

        [SwaggerSchema(Description = "Identifier for the laboratory")]
        public int LabId { get; set; }

        [SwaggerSchema(Description = "Laboratory's internal sample number")]
        public int LabSampleNr { get; set; }

        [SwaggerSchema(Description = "Client's cannabis license number")]
        public string LicenseNumber { get; set; }

        [SwaggerSchema(Description = "METRC package identifier")]
        public string MetrcPackageNr { get; set; }

        [SwaggerSchema(Description = "Date and time when the sample was received by the lab", Format = "date-time")]
        public DateTime? ReceivedOn { get; set; }

        [SwaggerSchema(Description = "Date by which the results are needed", Format = "date-time")]
        public DateTime? NeededBy { get; set; }

        [SwaggerSchema(Description = "Brand name of the sampled item")]
        public string ItemBrand { get; set; }

        [SwaggerSchema(Description = "Unique identifier for the sample")]
        public int SampleId { get; set; }

        [SwaggerSchema(Description = "Identifier for the sample assay")]
        public int SampleAssayId { get; set; }

        [SwaggerSchema(Description = "Source package number in METRC")]
        public string SourcePackageNr { get; set; }

        [SwaggerSchema(Description = "Current status of any reanalysis request for this sample")]
        public ReplicateRequestStatus? ReanalysisStatus { get; set; }

        [SwaggerSchema(Description = "Unit of measurement for potency targets")]
        public PotencyTargetUnitEnum? PotencyTargetUnit { get; set; }

        [SwaggerSchema(Description = "Type of potency target")]
        public PotencyTargetType? PotencyTargetType { get; set; }

        [SwaggerSchema(Description = "List of analytes with their historical data and current results")]
        public List<SampleAnalyteHistoricalResultResponse> Analytes { get; set; }
    }

    public class SampleAnalyteHistoricalResultResponse
    {
        [SwaggerSchema(Description = "Full name of the analyte")]
        public string AnalyteName { get; set; }

        [SwaggerSchema(Description = "Chemical Abstracts Service registry number")]
        public string Cas { get; set; }

        [SwaggerSchema(Description = "Current measured result value for this analyte")]
        public double? MeasuredResult { get; set; }

        [SwaggerSchema(Description = "Target value for this analyte")]
        public double? Target { get; set; }

        [SwaggerSchema(Description = "Average value from historical data")]
        public double? Average { get; set; }

        [SwaggerSchema(Description = "Lowest value found in historical data")]
        public double? LowestValue { get; set; }

        [SwaggerSchema(Description = "Highest value found in historical data")]
        public double? HighestValue { get; set; }

        [SwaggerSchema(Description = "Standard deviation of historical values")]
        public double? StdDev { get; set; }

        [SwaggerSchema(Description = "Number of historical records used for statistics")]
        public int HistoricalCount { get; set; }

        [SwaggerSchema(Description = "Unique identifier for this analyte")]
        public int AnalyteId { get; set; }

        [SwaggerSchema(Description = "Indicates whether the measured result deviates significantly from the target")]
        public bool OffTarget { get; set; }

        //[SwaggerSchema(Description = "Chronological list of historical analysis results with dates")]
        //public List<AnalysisResultsWithDate> HistoricalData { get; set; }
    }

    //public static class PotencyTargetReviewQueueResultModelDtoExtensions
    //{
    //    public static IQueryable<PotencyTargetReviewQueueResponse> ProjectToHistoricalSamplesResultDtos(
    //    this IQueryable<SamplePanel> samplePanels,
    //    Dictionary<int, Dictionary<int, (double? MeasuredResult, double? Target, double Avg, double StdDev, double Low, double High, int Total, List<AnalysisResultsWithDate> AnalysisResults)>> statisticsData = null)
    //    {
    //        var ret = samplePanels
    //            .Where(s => !s.Deleted && s.Active && (!s.ReplicateRequests.Any() ||
    //             !s.ReplicateRequests.Any(r => r.Status == ReplicateRequestStatus.NFA)))
    //            .Select(s => new PotencyTargetReviewQueueResponse
    //            {
    //                ClientName = s.Sample.Manifest.ClientStateLicense.Client.Name,
    //                ConfidentCannabisId = s.Sample.ConfidentCannabisId,
    //                LabId = s.Sample.LabId,
    //                LabSampleNr = s.Sample.LabSampleNr,
    //                LicenseNumber = s.Sample.Manifest.ClientStateLicense.LicenseNumber,
    //                MetrcPackageNr = s.Sample.MetrcPackageNr,
    //                ReceivedOn = s.Sample.ReceivedOn,
    //                NeededBy = s.NeededBy,
    //                SourcePackageNr = s.Sample.SourcePackageNr,
    //                ItemBrand = s.Sample.ItemBrand,
    //                SampleId = s.Sample.Id,
    //                SamplePanelId = s.Id,
    //                PotencyTargetType = s.Sample.PotencyTargetType,
    //                PotencyTargetUnit = s.Sample.PotencyTargetUnit,
    //                ReanalysisStatus = s.ReplicateRequests.Any()
    //                ? s.ReplicateRequests
    //                    .OrderByDescending(r => r.RequestDateTime)
    //                    .Select(r => r.Status)
    //                    .First()
    //                : null,
    //                Analytes = s.SamplePanelAnalytes
    //                    .Select(analyte => new SampleAnalyteHistoricalResultResponse
    //                    {
    //                        AnalyteName = analyte.Analyte.Name,
    //                        Cas = analyte.Analyte.Cas,
    //                        AnalyteId = analyte.Id,
    //                        OffTarget = analyte.PotencyOffTarget
    //                    }).ToList()
    //            }).ToList();

    //        // If statistics data is provided, enrich the model with it
    //        if (statisticsData != null)
    //        {
    //            foreach (var smpl in ret)
    //            {
    //                foreach (var analyte in smpl.Analytes)
    //                {
    //                    if (statisticsData.TryGetValue(smpl.SamplePanelId, out var panelStats) &&
    //                        panelStats.TryGetValue(analyte.AnalyteId, out var stats))
    //                    {
    //                        analyte.MeasuredResult = stats.MeasuredResult;
    //                        analyte.Target = stats.Target;
    //                        analyte.Average = stats.Avg;
    //                        analyte.StdDev = stats.StdDev;
    //                        analyte.LowestValue = stats.Low;
    //                        analyte.HighestValue = stats.High;
    //                        analyte.HistoricalCount = stats.Total;
    //                        analyte.HistoricalData = stats.AnalysisResults;
    //                    }
    //                }
    //            }
    //        }

    //        return ret.AsQueryable();
    //    }


    //}
}
