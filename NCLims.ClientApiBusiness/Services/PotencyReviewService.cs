//using Microsoft.EntityFrameworkCore;
//using NCLims.Business;
//using NCLims.ClientApiBusiness.RequestModels;
//using NCLims.ClientApiBusiness.ResponseModels;
//using NCLims.Data;
//using NCLims.Models;
//using NCLims.Models.Enums;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace NCLims.ClientApiBusiness.Services
//{
//    public interface IPotencyReviewService
//    {
//        Task<List<PotencyTargetReviewQueueResponse>> GetPotencyTargetReviewQueue(PotencyTargetReviewQueueRequest searchModel, int labId);
//        Task<AliquotBulkExportResponse> GetAliquotDataJson(AliquotRequest searchModel, int labId);
//        Task<List<SampleAnalyteHistoricalResultResponse>> GetHistoricalData(HistoricalSampleRequest searchModel, int labId);
//        Task<ReplicateRequestResponse> CreateReplicateRequest(CreateReplicateRequest requestModel, int userId);
//        Task<ReplicateRequestStatusRequest> UpdateReplicateRequestStatus(ReplicateRequestStatusRequest requestModel, int userId);
//        Task<List<ReplicateRequestListResponse>> GetReplicateRequests(RequestModels.ReplicateRequestRequest searchModel, int labId);
//        List<(int Id, string Text)> GetReplicateStatuses();
//        Task<List<ReplicateResultResponse>> GetReplicateResultsBySamplePanel(ReplicateResultRequest searchModel, int labId);
//        Task<SuccessResponse> UpdateReplicateRequestStatusAsNFA(int samplePanelId, int userId);
//    }
//    public class PotencyReviewService : IPotencyReviewService
//    {
//        private readonly NCLimsContextFactory _ctxFactory;

//        private IPotencyTargetAnalyzerService _potencyAnalayzerService;

//        public PotencyReviewService(NCLimsContextFactory ctxFactory, IPotencyTargetAnalyzerService potencyAnalayzerService)
//        {
//            _ctxFactory = ctxFactory;
//            _potencyAnalayzerService = potencyAnalayzerService;
//        }
//        public async Task<List<PotencyTargetReviewQueueResponse>> GetPotencyTargetReviewQueue(PotencyTargetReviewQueueRequest searchModel, int labId)
//        {
//            // Fix date parsing logic
//            DateTime? startDate = null;
//            DateTime? endDate = null;
//            if (!string.IsNullOrEmpty(searchModel.ReceivedStartDate))
//            {
//                DateTime.TryParseExact(searchModel.ReceivedStartDate, "MM-dd-yyyy",
//                    System.Globalization.CultureInfo.InvariantCulture,
//                    System.Globalization.DateTimeStyles.None, out DateTime parsedStartDate);
//                startDate = parsedStartDate;
//            }
//            if (!string.IsNullOrEmpty(searchModel.ReceivedEndDate))
//            {
//                DateTime.TryParseExact(searchModel.ReceivedEndDate, "MM-dd-yyyy",
//                    System.Globalization.CultureInfo.InvariantCulture,
//                    System.Globalization.DateTimeStyles.None, out DateTime parsedEndDate);
//                endDate = parsedEndDate;
//            }
//            using var ctx = _ctxFactory.Create;

//            var baseQuery = ctx.SamplePanels
//               .Where(s => !s.Deleted &&
//                      s.Sample.LabId == labId &&
//                      s.Panel.Slug == "POT" &&
//                      (searchModel.Clients.Contains(s.Sample.Manifest.ClientStateLicense.Client.Id.ToString())
//                      || searchModel.Clients.Contains(s.Sample.Manifest.ClientStateLicense.Client.Name)
//                      || !searchModel.Clients.Any()) &&
//                        (searchModel.TestCategories.Count == 0 || searchModel.TestCategories.Contains(s.TestCategory.Name)) &&
//                      (startDate == null || s.Sample.ReceivedOn >= startDate) &&
//                      (endDate == null || s.Sample.ReceivedOn <= endDate))
//               .AsNoTracking();

//            // Load all needed data in a single query with the right includes
//            var samples = await baseQuery
//                .Include(s => s.ReplicateRequests)
//                .Include(s => s.Sample.ItemCategory).ThenInclude(ic => ic.PotencyTargetGroup)
//                .Include(s => s.Sample.Manifest).ThenInclude(m => m.ClientStateLicense).ThenInclude(csl => csl.Client)
//                .Include(sp => sp.SamplePanelAnalytes.Where(sp => !searchModel.Analytes.Any() ? true : searchModel.Analytes.Contains(sp.Analyte.Cas)))
//                .ThenInclude(spa => spa.Analyte)
//                .ToListAsync();

//            var allStatistics = await GetStatisticalData(samples, searchModel.HistoricalDays, ctx);

//            // Project to DTOs using your existing method and pass the statistics
//            var resultModels = samples.AsQueryable().ProjectToHistoricalSamplesResultDtos(allStatistics).ToList();

//            return resultModels;
//        }
//        /// <summary>
//        /// Gets statistical data for samples
//        /// </summary>
//        private async Task<Dictionary<int, Dictionary<int, (double? MeasuredResult, double? Target, double Avg, double StdDev, double Low, double High, int Total, List<AnalysisResultsWithDate> AnalysisResults)>>>
//            GetStatisticalData(List<SamplePanel> samplePanels, int historicalDays, NCLimsContext ctx, bool includeHistoricalData = false)
//        {
//            // Dictionary to store statistics for each sample panel and analyte
//            var allStatistics = new Dictionary<int, Dictionary<int, (double? MeasuredResult, double? Target, double Avg, double StdDev, double Low, double High, int Total, List<AnalysisResultsWithDate> AnalysisResults)>>();

//            foreach (var samplePanel in samplePanels)
//            {
//                // Call the analyzer service
//                var statistics = await _potencyAnalayzerService.RecalculateHistoricalData(
//                    samplePanel,
//                    historicalDays,
//                    ctx,
//                    includeHistoricalData: includeHistoricalData);

//                // Convert the dictionary to use int for Total since that's what the projection method expects
//                var convertedStats = new Dictionary<int, (double? MeasuredResult, double? Target, double Avg, double StdDev, double Low, double High, int Total, List<AnalysisResultsWithDate> AnalysisResults)>();
//                foreach (var entry in statistics)
//                {
//                    convertedStats[entry.Key] = (
//                        entry.Value.MeasuredResult,
//                        entry.Value.Target,
//                        entry.Value.Avg,
//                        entry.Value.StdDev,
//                        entry.Value.Low,
//                        entry.Value.High,
//                        entry.Value.Total,
//                        entry.Value.AnalysisResults
//                    );
//                }

//                // Store in our dictionary
//                allStatistics[samplePanel.Id] = convertedStats;
//            }

//            return allStatistics;
//        }
//        public async Task<List<SampleAnalyteHistoricalResultResponse>> GetHistoricalData(HistoricalSampleRequest searchModel, int labId)
//        {
//            using var ctx = _ctxFactory.Create;
//            // Base query with all necessary filters
//            var baseQuery = ctx.SamplePanels
//                .Where(s => !s.Deleted &&
//                       s.Sample.LabId == labId &&
//                       (s.Id == searchModel.SamplePanelId) &&
//                       s.Panel.Slug == "POT")
//                .AsNoTracking();

//            // Load all needed data in a single query with the right includes
//            var samples = await baseQuery
//                .Include(s => s.Sample.ItemCategory).ThenInclude(ic => ic.PotencyTargetGroup)
//                .Include(s => s.Sample.Manifest).ThenInclude(m => m.ClientStateLicense).ThenInclude(csl => csl.Client)
//                .Include(sp => sp.SamplePanelAnalytes)
//                .ThenInclude(spa => spa.Analyte)
//                .ToListAsync();

//            var allStatistics = await GetStatisticalData(samples, searchModel.HistoricalDays, ctx, includeHistoricalData: true);

//            // Project to DTOs using your existing method and pass the statistics
//            var result = samples.AsQueryable().ProjectToHistoricalSamplesResultDtos(allStatistics).SingleOrDefault();

//            return result?.Analytes;
//        }
//        public async Task<ReplicateRequestResponse> CreateReplicateRequest(CreateReplicateRequest requestModel, int userId)
//        {
//            using var ctx = _ctxFactory.Create;

//            var request = new Models.ReplicateRequest()
//            {
//                SamplePanelId = requestModel.SamplePanelId,
//                UserId = userId,
//                RequestDateTime = DateTime.Now,
//                Replicates = requestModel.Replicates,
//                ETA = requestModel.ETA,
//                GoalTime = requestModel.GoalTime,
//                Notes = requestModel.Notes
//            };

//            await ctx.ReplicateRequests.AddAsync(request);

//            await ctx.SaveChangesAsync();

//            var existingRequest = await ctx.ReplicateRequests.SingleAsync(r => r.Id == request.Id);

//            var rrModel = new ReplicateRequestResponse()
//            {
//                Id = existingRequest.Id,
//                SamplePanelId = existingRequest.SamplePanelId,
//                UserId = existingRequest.UserId,
//                RequestDateTime = existingRequest.RequestDateTime,
//                Replicates = existingRequest.Replicates,
//                ETA = existingRequest.ETA,
//                GoalTime = existingRequest.GoalTime,
//                Notes = existingRequest.Notes
//            };

//            return rrModel;
//        }

//        public async Task<ReplicateRequestStatusRequest> UpdateReplicateRequestStatus(ReplicateRequestStatusRequest requestModel, int userId)
//        {
//            using var ctx = _ctxFactory.Create;

//            var existingRequest = await ctx.ReplicateRequests.SingleAsync(r => r.Id == requestModel.ReplicateRequestId);

//            if (existingRequest != null)
//            {
//                existingRequest.Status = requestModel.Status;

//                await ctx.SaveChangesAsync();
//            }

//            return requestModel;
//        }

//        public async Task<SuccessResponse> UpdateReplicateRequestStatusAsNFA(int samplePanelId, int userId)
//        {
//            using var ctx = _ctxFactory.Create;

//            var existingRequest = await ctx.ReplicateRequests.Where(r => r.SamplePanelId == samplePanelId)
//                                 .OrderByDescending(r => r.RequestDateTime)
//                                 .FirstOrDefaultAsync();

//            if (existingRequest != null && existingRequest.Status != ReplicateRequestStatus.NFA)
//            {
//                existingRequest.Status = ReplicateRequestStatus.NFA;
//                existingRequest.ModifiedBy = userId;

//                await ctx.SaveChangesAsync();

//                return new SuccessResponse() { Success = true, Message = "Status updated successfully." };
//            }

//            if (existingRequest == null)
//            {
//                var replicateRequest = new ReplicateRequest();
//                replicateRequest.Status = ReplicateRequestStatus.NFA;
//                replicateRequest.UserId = userId;
//                replicateRequest.SamplePanelId = samplePanelId;
//                replicateRequest.RequestDateTime = DateTime.Now;

//                await ctx.ReplicateRequests.AddAsync(replicateRequest);
//                await ctx.SaveChangesAsync();

//                return new SuccessResponse() { Success = true, Message = "Status updated successfully." };
//            }
//            else
//                return new SuccessResponse() { Success = false, Message = "Status is already marked as NFA." };

//        }

//        public async Task<List<ReplicateRequestListResponse>> GetReplicateRequests(ReplicateRequestRequest searchModel, int labId)
//        {
//            using var ctx = _ctxFactory.Create;

//            var startDate = DateTime.ParseExact(searchModel.ReceivedStartDate, "MM-dd-yyyy", null);
//            var endDate = DateTime.ParseExact(searchModel.ReceivedEndDate, "MM-dd-yyyy", null);

//            var baseQuery = ctx.ReplicateRequests
//               .Where(s => !s.Deleted && s.Active &&
//                      s.SamplePanel.Sample.LabId == labId &&
//                      s.SamplePanel.Panel.Slug == "POT" &&
//                      (s.SamplePanel.Sample.ReceivedOn >= startDate && s.SamplePanel.Sample.ReceivedOn <= endDate))
//               .AsNoTracking();

//            var replicates = await baseQuery
//                .Include(s => s.SamplePanel.Sample)
//                .ProjectToReplicateRequestListDtos().ToListAsync();

//            return replicates;
//        }

//        public List<(int Id, string Text)> GetReplicateStatuses()
//        {
//            return Enum.GetValues(typeof(ReplicateRequestStatus))
//                       .Cast<ReplicateRequestStatus>()
//                       .Select(e => (Id: Convert.ToInt32(e), Text: e.ToString()))
//                       .ToList();
//        }

//        public async Task<List<ReplicateResultResponse>> GetReplicateResultsBySamplePanel(ReplicateResultRequest searchModel, int labId)
//        {
//            using var ctx = _ctxFactory.Create;

//            var baseQuery = ctx.ReplicateResults
//               .Where(s => !s.Deleted && s.Active &&
//                      s.SamplePanelAnalyte.SamplePanel.Id == searchModel.SamplePanelId &&
//                      s.SamplePanelAnalyte.SamplePanel.Sample.LabId == labId &&
//                      (!searchModel.Analytes.Any() ? true : searchModel.Analytes.Contains(s.SamplePanelAnalyte.Analyte.Cas)) &&
//                      s.SamplePanelAnalyte.SamplePanel.Panel.Slug == "POT")
//               .AsNoTracking();

//            var replicateResults = await baseQuery
//                .Include(s => s.SamplePanelAnalyte.Analyte)
//                .Include(s => s.SamplePanelAnalyte.SamplePanel.Sample)
//                .Include(s => s.RawResult).ProjectToReplicateResultDtos().ToListAsync();

//            return replicateResults;
//        }

//        public async Task<AliquotBulkExportResponse> GetAliquotDataJson(AliquotRequest searchModel, int labId)
//        {
//            DateTime? startDate = DateTime.TryParseExact(searchModel.ReceivedStartDate, "MM-dd-yyyy",
//                System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime parsedStartDate) ? parsedStartDate : (DateTime?)null;

//            DateTime? endDate = DateTime.TryParseExact(searchModel.ReceivedEndDate, "MM-dd-yyyy",
//                System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime parsedEndDate) ? parsedEndDate : (DateTime?)null;

//            AliquotBulkExportResponse response = new AliquotBulkExportResponse();

//            await using var ctx = _ctxFactory.Create;

//            var bulkExportQuery = ctx.SamplePanels
//                .Where(s => !s.Deleted &&
//                       s.Sample.LabId == labId &&
//                       (s.Id == searchModel.SamplePanelId || searchModel.SamplePanelId == null) &&
//                       s.Panel.Slug == "POT" &&
//                       (startDate == null || s.Sample.ReceivedOn >= startDate) &&
//                       (endDate == null || s.Sample.ReceivedOn <= endDate))
//                .AsNoTracking()
//                .Select(s => new AliquotResultResponse
//                {
//                    LabSampleNr = s.Sample.LabSampleNr,
//                    ClientName = s.Sample.Manifest.ClientStateLicense.Client.Name,
//                    LabId = s.Sample.LabId,
//                    ConfidentCannabisId = s.Sample.ConfidentCannabisId,
//                    LicenseNumber = s.Sample.Manifest.ClientStateLicense.LicenseNumber,
//                    MetrcPackageNr = s.Sample.MetrcPackageNr,
//                    Analytes = s.SamplePanelAnalytes
//                        .Where(a => a.Analyte != null)
//                        .Select(analyte => new AliquotAnalyteResponse
//                        {
//                            AnalyteName = analyte.Analyte.Name,
//                            Cas = analyte.Analyte.Cas,
//                            AveragePc = analyte.AveragePc,
//                            AverageResult = analyte.AverageResult,
//                            PotencyOffTarget = analyte.PotencyOffTarget,
//                            PotencyTargetHigh = analyte.PotencyTargetHigh,
//                            PotencyTargetLow = analyte.PotencyTargetLow,
//                            AverageResultFmt = analyte.AverageResult.FormatDouble(analyte.SamplePanel.Panel.SignificantDigits, analyte.SamplePanel.Panel.DecimalFormatType),
//                            AveragePcFmt = analyte.AveragePc.FormatDouble(analyte.SamplePanel.Panel.SignificantDigits, analyte.SamplePanel.Panel.DecimalFormatType),
//                            Replicates = analyte.ReplicateResults.Select(r => new AliquotReplicateResponse
//                            {
//                                ReplicateNumber = r.Id,
//                                MeasuredConcentration = r.MeasuredResult,
//                                ExtractionVolume = r.RawResult.RawDataFile.ExtractionVolumeL,
//                                DilutionFactor = r.RawResult.RawDataFile.FinalDilutionFactor,
//                                SampleWeight = r.RawResult.RawDataFile.WetWeightG,
//                                Uom = s.Sample.PotencyTargetUnit
//                            }).ToList()
//                        }).ToList()
//                });

//            response.TotalRecords = await bulkExportQuery.CountAsync();

//            if (searchModel.PageSize > 0)
//            {
//                int recordsToSkip = (searchModel.PageNumber - 1) * searchModel.PageSize;
//                response.Samples = await bulkExportQuery.Skip(recordsToSkip).Take(searchModel.PageSize).ToListAsync();
//            }
//            else
//            {
//                response.Samples = await bulkExportQuery.ToListAsync();
//            }

//            return response;
//        }
//    }
//}
