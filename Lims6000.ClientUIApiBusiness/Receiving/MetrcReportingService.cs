using System;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using NCLims.Data;
using NCLims.Models;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000;
using NCLims.Business;
using NCLims.Business.FileStorage;
using Lims6000.ClientUIApiBusiness.Requests;
using Lims6000.ClientUIApiBusiness.Responses;
using Lims6000.ClientUIApiBusiness.Receiving.Responses;
using Lims6000.ClientUIApiBusiness.Receiving.Extensions;
using Lims6000.ClientUIApiBusiness.Constants;
// TODO: Uncomment when reporter infrastructure is migrated to Assay
//using Lims6000.ClientUIApiBusiness.Reporter.Ui;
using Lims6000.ClientUIApiBusiness.Helper;
// MIGRATED: CC/METRC services now using Assay
using NCLims.ConfidentCannabisApi;
using NCLims.MetrcApi;
using NCLims.Models.Lims6000.Analytical;
// PDF Generation using Telerik
using Telerik.Documents.Primitives;
using Telerik.Windows.Documents.Fixed.FormatProviders.Pdf;
using Telerik.Windows.Documents.Fixed.Model;
using Telerik.Windows.Documents.Fixed.Model.Editing;
using Telerik.Windows.Documents.Fixed.Model.ColorSpaces;

namespace Lims6000.ClientUIApiBusiness.Receiving
{
    public interface IMetrcReportingService
    {
        Task<SampleQueuePagedResponse> GetNonReportedSamples(SampleQueueFilterRequest request);
        Task<SampleQueuePagedResponse> GetReportedSamples(SampleQueueFilterRequest request);
        Task<SampleQueuePagedResponse> GetArchiveSamples(SampleQueueFilterRequest request);
        Task<List<string>> GetSampleStatuses();
        Task<List<ClientSelectionRs>> GetClients();
        Task<List<AssaySelectionRs>> GetAssays();

        Task<ReportPreviewRs> GetReportPreview(int sampleId);
        Task<ReportPreviewRs> RegenerateReportPreview(int sampleId, List<int> selectedAssayIds);
        Task<DownloadReportResponse> DownloadReport(int sampleId, List<int> selectedAssayIds, string format);
        Task<GenerateReportsResponse> GenerateReports(List<int> sampleIds);
        Task<SendToCcResponse> SendToConfidentCannabis(List<int> sampleIds);
        Task<SendToMetrcResponse> SendToMetrc(List<int> sampleIds, bool includeCoaFile = false, bool generateReports = true);
        Task<SendToCcAndMetrcResponse> SendToCcAndMetrc(List<int> sampleIds, bool includeCoaFile = false);
        Task<CannabinoidResultsRs> GetCannabinoidResults(int sampleId);

        Task<ForeignMatterResultsRs> GetForeignMatterResults(int sampleId);

        Task<HeavyMetalsResultsRs> GetHeavyMetalsResults(int sampleId);

        Task<MicrobialsResultsRs> GetMicrobialsResults(int sampleId);

        Task<MycotoxinsResultsRs> GetMycotoxinsResults(int sampleId);

        Task<TerpenesResultsRs> GetTerpenesResults(int sampleId);

        Task<PesticidesResultsRs> GetPesticidesResults(int sampleId);

        Task<WaterActivityResultsRs> GetWaterActivityResults(int sampleId);

        Task<MoistureContentResultsRs> GetMoistureContentResults(int sampleId);

        Task<ResidualSolventsResultsRs> GetResidualSolventsResults(int sampleId);
    }

    public class MetrcReportingService : IMetrcReportingService
    {
        private readonly INCLimsContextFactory _ctxFactory;
        private readonly IUserDetailsJwtService _userDetailsJwtService;
        private readonly IFileStorageService _fileStorageService;
        private readonly AzureFileStorageFolder _azureFileStorageFolder;
        private readonly IReportQueueIndicatorService _reportQueueIndicatorService;
        // MIGRATED: CC/METRC services now using Assay
        private readonly ICcApiService _ccApiService;
        private readonly IMetrcApiServiceJwt _metrcApiServiceJwt;
        private readonly IWebHostEnvironment _env;

        public MetrcReportingService(
            INCLimsContextFactory ctxFactory,
            IUserDetailsJwtService userDetailsJwtService,
            IFileStorageService fileStorageService,
            AzureFileStorageFolder azureFileStorageFolder,
            IReportQueueIndicatorService reportQueueIndicatorService,
            // MIGRATED: CC/METRC services now using Assay
            ICcApiService ccApiService,
            IMetrcApiServiceJwt metrcApiServiceJwt,
            IWebHostEnvironment env)
        {
            _ctxFactory = ctxFactory;
            _userDetailsJwtService = userDetailsJwtService;
            _fileStorageService = fileStorageService;
            _azureFileStorageFolder = azureFileStorageFolder;
            _reportQueueIndicatorService = reportQueueIndicatorService;
            // MIGRATED: CC/METRC services now using Assay
            _ccApiService = ccApiService;
            _metrcApiServiceJwt = metrcApiServiceJwt;
            _env = env;
        }

        // MIGRATED: Result retrieval using SampleAssay → SampleAnalyteReportableResult
        public async Task<CannabinoidResultsRs> GetCannabinoidResults(int sampleId)
        {
            // Cannabinoids can be POTF (Flower) or POTP (Processed Product) - use StartsWith to match both
            return await GetAssayResultsWithSlugPrefix<CannabinoidResultsRs, CannabinoidAnalyteRs>(
                sampleId,
                "POT", // Matches POTF and POTP
                MapToCannabinoidAnalyte);
        }

        public async Task<ForeignMatterResultsRs> GetForeignMatterResults(int sampleId)
        {
            return await GetAssayResults<ForeignMatterResultsRs, ForeignMatterAnalyteRs>(
                sampleId,
                SlugConstants.Assays.FOREIGN_MATTER,
                MapToForeignMatterAnalyte);
        }

        public async Task<HeavyMetalsResultsRs> GetHeavyMetalsResults(int sampleId)
        {
            return await GetAssayResults<HeavyMetalsResultsRs, HeavyMetalAnalyteRs>(
                sampleId,
                SlugConstants.Assays.HEAVY_METALS,
                MapToHeavyMetalAnalyte);
        }

        public async Task<MicrobialsResultsRs> GetMicrobialsResults(int sampleId)
        {
            return await GetAssayResults<MicrobialsResultsRs, MicrobialAnalyteRs>(
                sampleId,
                SlugConstants.Assays.MICROBIALS,
                MapToMicrobialAnalyte);
        }

        public async Task<MycotoxinsResultsRs> GetMycotoxinsResults(int sampleId)
        {
            // Mycotoxins are combined with Pesticides in PEST_MYCO assay
            return await GetAssayResults<MycotoxinsResultsRs, MycotoxinAnalyteRs>(
                sampleId,
                SlugConstants.Assays.PESTICIDES_MYCOTOXINS,
                MapToMycotoxinAnalyte);
        }

        public async Task<TerpenesResultsRs> GetTerpenesResults(int sampleId)
        {
            return await GetAssayResults<TerpenesResultsRs, TerpeneAnalyteRs>(
                sampleId,
                SlugConstants.Assays.TERPENES,
                MapToTerpeneAnalyte);
        }

        public async Task<PesticidesResultsRs> GetPesticidesResults(int sampleId)
        {
            // Pesticides are combined with Mycotoxins in PEST_MYCO assay
            return await GetAssayResults<PesticidesResultsRs, PesticideAnalyteRs>(
                sampleId,
                SlugConstants.Assays.PESTICIDES_MYCOTOXINS,
                MapToPesticideAnalyte);
        }

        public async Task<WaterActivityResultsRs> GetWaterActivityResults(int sampleId)
        {
            return await GetAssayResults<WaterActivityResultsRs, WaterActivityAnalyteRs>(
                sampleId,
                SlugConstants.Assays.WATER_ACTIVITY,
                MapToWaterActivityAnalyte);
        }

        public async Task<MoistureContentResultsRs> GetMoistureContentResults(int sampleId)
        {
            return await GetAssayResults<MoistureContentResultsRs, MoistureContentAnalyteRs>(
                sampleId,
                SlugConstants.Assays.MOISTURE_CONTENT,
                MapToMoistureContentAnalyte);
        }

        public async Task<ResidualSolventsResultsRs> GetResidualSolventsResults(int sampleId)
        {
            return await GetAssayResults<ResidualSolventsResultsRs, ResidualSolventAnalyteRs>(
                sampleId,
                SlugConstants.Assays.RESIDUAL_SOLVENTS,
                MapToResidualSolventAnalyte);
        }

        // Generic helper method for fetching assay results
        private async Task<TResponse> GetAssayResults<TResponse, TAnalyte>(
            int sampleId,
            string assaySlug,
            Func<SampleAnalyteReportableResult, TAnalyte> mapper)
            where TResponse : class, new()
        {
            await using var ctx = _ctxFactory.Create;
            ctx.ChangeTracker.Clear();

            // Find the sample assay for the given assay slug
            var sampleAssay = await ctx.SampleAssays
                .AsNoTracking()
                .Include(sa => sa.Assay)
                .Include(sa => sa.SampleAnalyteReportableResults)
                    .ThenInclude(sarr => sarr.Analyte)
                .Where(sa => sa.SampleId == sampleId &&
                             sa.Assay.Slug == assaySlug &&
                             sa.Active && !sa.Deleted &&
                             sa.Sample.Manifest.LabId == _userDetailsJwtService.LabId)
                .FirstOrDefaultAsync();

            var response = new TResponse();
            var responseType = typeof(TResponse);

            // Set HasResults property
            var hasResultsProp = responseType.GetProperty("HasResults");
            hasResultsProp?.SetValue(response, sampleAssay != null && sampleAssay.SampleAnalyteReportableResults.Any());

            // Set OverallStatus property
            var overallStatusProp = responseType.GetProperty("OverallStatus");
            if (sampleAssay != null)
            {
                var status = sampleAssay.PassFailComplete switch
                {
                    PassFailComplete.Pass => "Pass",
                    PassFailComplete.Fail => "Fail",
                    PassFailComplete.Complete => "Complete",
                    _ => "Pending"
                };
                overallStatusProp?.SetValue(response, status);
            }
            else
            {
                overallStatusProp?.SetValue(response, "No Data");
            }

            // Set Analytes property
            var analytesProp = responseType.GetProperty("Analytes");
            if (analytesProp != null && sampleAssay != null)
            {
                var analytes = sampleAssay.SampleAnalyteReportableResults
                    .OrderBy(sarr => sarr.DisplayOrder ?? sarr.AnalyteId)
                    .Select(mapper)
                    .ToList();

                // Create a generic list of the correct type
                var listType = typeof(List<>).MakeGenericType(typeof(TAnalyte));
                var list = Activator.CreateInstance(listType);
                var addMethod = listType.GetMethod("AddRange");
                addMethod?.Invoke(list, new object[] { analytes });
                analytesProp.SetValue(response, list);
            }

            return response;
        }

        // Generic helper method for fetching assay results using slug prefix (e.g., "POT" matches "POTF" and "POTP")
        private async Task<TResponse> GetAssayResultsWithSlugPrefix<TResponse, TAnalyte>(
            int sampleId,
            string assaySlugPrefix,
            Func<SampleAnalyteReportableResult, TAnalyte> mapper)
            where TResponse : class, new()
        {
            await using var ctx = _ctxFactory.Create;
            ctx.ChangeTracker.Clear();

            // Find the sample assay where the assay slug starts with the prefix
            var sampleAssay = await ctx.SampleAssays
                .AsNoTracking()
                .Include(sa => sa.Assay)
                .Include(sa => sa.SampleAnalyteReportableResults)
                    .ThenInclude(sarr => sarr.Analyte)
                .Where(sa => sa.SampleId == sampleId &&
                             sa.Assay.Slug.StartsWith(assaySlugPrefix) &&
                             sa.Active && !sa.Deleted &&
                             sa.Sample.Manifest.LabId == _userDetailsJwtService.LabId)
                .FirstOrDefaultAsync();

            var response = new TResponse();
            var responseType = typeof(TResponse);

            // Set HasResults property
            var hasResultsProp = responseType.GetProperty("HasResults");
            hasResultsProp?.SetValue(response, sampleAssay != null && sampleAssay.SampleAnalyteReportableResults.Any());

            // Set OverallStatus property
            var overallStatusProp = responseType.GetProperty("OverallStatus");
            if (sampleAssay != null)
            {
                var status = sampleAssay.PassFailComplete switch
                {
                    PassFailComplete.Pass => "Pass",
                    PassFailComplete.Fail => "Fail",
                    PassFailComplete.Complete => "Complete",
                    _ => "Pending"
                };
                overallStatusProp?.SetValue(response, status);
            }
            else
            {
                overallStatusProp?.SetValue(response, "No Data");
            }

            // Set Analytes property
            var analytesProp = responseType.GetProperty("Analytes");
            if (analytesProp != null && sampleAssay != null)
            {
                var analytes = sampleAssay.SampleAnalyteReportableResults
                    .OrderBy(sarr => sarr.DisplayOrder ?? sarr.AnalyteId)
                    .Select(mapper)
                    .ToList();

                // Create a generic list of the correct type
                var listType = typeof(List<>).MakeGenericType(typeof(TAnalyte));
                var list = Activator.CreateInstance(listType);
                var addMethod = listType.GetMethod("AddRange");
                addMethod?.Invoke(list, new object[] { analytes });
                analytesProp.SetValue(response, list);
            }

            return response;
        }

        // Mapper functions for each analyte type
        private static CannabinoidAnalyteRs MapToCannabinoidAnalyte(SampleAnalyteReportableResult sarr)
        {
            return new CannabinoidAnalyteRs
            {
                AnalyteName = sarr.Analyte?.Name ?? "Unknown",
                ReportableMgG = (decimal?)sarr.AverageResult,
                ReportablePercent = (decimal?)(sarr.ReportPercent ? sarr.AverageResult / (sarr.PercentScaling ?? 10000) * 100 : null)
            };
        }

        private static ForeignMatterAnalyteRs MapToForeignMatterAnalyte(SampleAnalyteReportableResult sarr)
        {
            return new ForeignMatterAnalyteRs
            {
                AnalyteName = sarr.Analyte?.Name ?? "Unknown",
                ResultPercent = (decimal?)sarr.AverageResult,
                LimitPercent = (decimal?)sarr.ActionLimit,
                Status = sarr.Failed == true ? "Fail" : sarr.Failed == false ? "Pass" : "Pending"
            };
        }

        private static HeavyMetalAnalyteRs MapToHeavyMetalAnalyte(SampleAnalyteReportableResult sarr)
        {
            return new HeavyMetalAnalyteRs
            {
                AnalyteName = sarr.Analyte?.Name ?? "Unknown",
                ResultPpm = (decimal?)sarr.AverageResult,
                LimitPpm = (decimal?)sarr.ActionLimit,
                Status = sarr.Failed == true ? "Fail" : sarr.Failed == false ? "Pass" : "Pending"
            };
        }

        private static MicrobialAnalyteRs MapToMicrobialAnalyte(SampleAnalyteReportableResult sarr)
        {
            return new MicrobialAnalyteRs
            {
                TestName = sarr.Analyte?.Name ?? "Unknown",
                Result = sarr.AverageResult?.ToString() ?? "",
                Status = sarr.Failed == true ? "Fail" : sarr.Failed == false ? "Pass" : "Pending"
            };
        }

        private static MycotoxinAnalyteRs MapToMycotoxinAnalyte(SampleAnalyteReportableResult sarr)
        {
            return new MycotoxinAnalyteRs
            {
                AnalyteName = sarr.Analyte?.Name ?? "Unknown",
                ResultPpb = (decimal?)sarr.AverageResult,
                LimitPpb = (decimal?)sarr.ActionLimit,
                Status = sarr.Failed == true ? "Fail" : sarr.Failed == false ? "Pass" : "Pending"
            };
        }

        private static TerpeneAnalyteRs MapToTerpeneAnalyte(SampleAnalyteReportableResult sarr)
        {
            return new TerpeneAnalyteRs
            {
                AnalyteName = sarr.Analyte?.Name ?? "Unknown",
                ResultMgG = (decimal?)sarr.AverageResult,
                ResultPercent = (decimal?)(sarr.ReportPercent ? sarr.AverageResult / (sarr.PercentScaling ?? 10000) * 100 : null)
            };
        }

        private static PesticideAnalyteRs MapToPesticideAnalyte(SampleAnalyteReportableResult sarr)
        {
            return new PesticideAnalyteRs
            {
                AnalyteName = sarr.Analyte?.Name ?? "Unknown",
                ResultPpm = (decimal?)sarr.AverageResult,
                LimitPpm = (decimal?)sarr.ActionLimit,
                Status = sarr.Failed == true ? "Fail" : sarr.Failed == false ? "Pass" : "Pending"
            };
        }

        private static WaterActivityAnalyteRs MapToWaterActivityAnalyte(SampleAnalyteReportableResult sarr)
        {
            return new WaterActivityAnalyteRs
            {
                AnalyteName = sarr.Analyte?.Name ?? "Unknown",
                ResultPpm = (decimal?)sarr.AverageResult,
                LimitPpm = (decimal?)sarr.ActionLimit,
                Status = sarr.Failed == true ? "Fail" : sarr.Failed == false ? "Pass" : "Pending"
            };
        }

        private static MoistureContentAnalyteRs MapToMoistureContentAnalyte(SampleAnalyteReportableResult sarr)
        {
            return new MoistureContentAnalyteRs
            {
                AnalyteName = sarr.Analyte?.Name ?? "Unknown",
                ResultPercent = (decimal?)sarr.AverageResult,
                LimitPercent = (decimal?)sarr.ActionLimit,
                Status = sarr.Failed == true ? "Fail" : sarr.Failed == false ? "Pass" : "Pending"
            };
        }

        private static ResidualSolventAnalyteRs MapToResidualSolventAnalyte(SampleAnalyteReportableResult sarr)
        {
            return new ResidualSolventAnalyteRs
            {
                AnalyteName = sarr.Analyte?.Name ?? "Unknown",
                ResultPpm = (decimal?)sarr.AverageResult,
                LimitPpm = (decimal?)sarr.ActionLimit,
                Status = sarr.Failed == true ? "Fail" : sarr.Failed == false ? "Pass" : "Pending"
            };
        }

//        public async Task<SampleQueuePagedResponse> GetNonReportedSamples(SampleQueueFilterRequest request)
//        {
//            try
//            {
//                await using var ctx = _ctxFactory.Create;
//                ctx.ChangeTracker.Clear();

//                var unfilteredBaseQuery = BuildNonReportedSamplesQuery(ctx);
//                var filteredQuery = ApplyFilters(unfilteredBaseQuery, request);
                
//                return await SampleQueuePagedResponse.GetNonReported(request, unfilteredBaseQuery, filteredQuery);
//            }
//            catch (Exception ex)
//            {
//                throw;
//            }
//        }

//        public async Task<SampleQueuePagedResponse> GetReportedSamples(SampleQueueFilterRequest request)
//        {
//            await using var ctx = _ctxFactory.Create;
//            ctx.ChangeTracker.Clear();

//            var (startDate, endDate) = CalculateDateRange(request.DateRange);
//            var baseQuery = BuildReportedSamplesQuery(ctx, startDate, endDate);
//            var filteredQuery = ApplyFilters(baseQuery, request);
            
//            return await SampleQueuePagedResponse.GetReported(request, baseQuery, filteredQuery);
//        }

//        public async Task<SampleQueuePagedResponse> GetArchiveSamples(SampleQueueFilterRequest request)
//        {
//            await using var ctx = _ctxFactory.Create;
//            ctx.ChangeTracker.Clear();

//            var baseQuery = BuildArchiveSamplesQuery(ctx);
//            var filteredQuery = ApplyFilters(baseQuery, request);
            
//            return await SampleQueuePagedResponse.GetArchive(request, baseQuery, filteredQuery);
//        }

        public async Task<List<string>> GetSampleStatuses()
        {
            return TestStatusConstants.ALL_STATUSES.ToList();
        }

        public async Task<List<ClientSelectionRs>> GetClients()
        {
            await using var ctx = _ctxFactory.Create;

            var query = ctx.Clients.AsNoTracking()
                .Where(c => c.Active && !c.Deleted &&
                       c.ClientLicenses.Any(csl => csl.Active && !csl.Deleted &&
                           csl.Manifests.Any(m => m.LabId == _userDetailsJwtService.LabId && m.Active && !m.Deleted)));

            return await query.ProjectToClientSelectionRs();
        }

        public async Task<List<AssaySelectionRs>> GetAssays()
        {
            await using var ctx = _ctxFactory.Create;

            var query = ctx.Assays.AsNoTracking()
                .Where(a => a.LabId == _userDetailsJwtService.LabId && a.Active);

            return await query.ProjectToAssaySelectionRs();
        }

//        public async Task<ReportPreviewRs> GetReportPreview(int sampleId)
//        {
//            await using var ctx = _ctxFactory.Create;
//            ctx.ChangeTracker.Clear();

//            try
//            {
//                // Single query to get sample data and validate access
//                var sampleData = await ctx.Samples
//                    .GetSampleReportData(sampleId, _userDetailsJwtService.LabId.Value);

//                if (sampleData == null)
//                {
//                    throw new UnauthorizedAccessException($"Sample {sampleId} not found");
//                }

//                // Get reportable assays efficiently
//                var reportableAssays = (await ReportableAssayRs.FetchReportableAssays(sampleId, _userDetailsJwtService.LabId, ctx))
//                    .OrderBy(ra => ra.Name)
//                    .ToList();

//                if (!reportableAssays.Any())
//                {
//                    throw new ArgumentException("No active panels found for sample");
//                }

//                // Generate filenames without additional queries
//                var now = DateTime.Now.ToString("yyyyMMddHHmmssfff");
//                var pdfFileName = $"{sampleData.LabSampleNr}_{sampleData.ClientName}_{now}.pdf";
//                var csvFileName = $"{sampleData.LabSampleNr}_{sampleData.ClientName}_{now}.csv";

//                // Get panel IDs from reportable assays
//                var panelIds = reportableAssays.Select(ra => ra.PanelId).ToList();
                
//                // Generate content using panel IDs
//                var pdfContent = await GeneratePdfForPreview(sampleId, panelIds);
                
//                string csvContent = null;
//                try
//                {
//                    csvContent = await GenerateCsvForPreview(sampleId, panelIds);
//                }
//                catch (Exception)
//                {
//                    csvContent = null;
//                    csvFileName = null;
//                }

//                return ReportPreviewRs.Create(sampleId, Convert.ToBase64String(pdfContent), pdfFileName, csvContent ?? string.Empty, csvFileName ?? string.Empty, reportableAssays);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception($"Error retrieving report preview for sample {sampleId}: {ex.Message}", ex);
//            }
//        }

//        public async Task<ReportPreviewRs> RegenerateReportPreview(int sampleId, List<int> selectedPanelIds)
//        {
//            await using var ctx = _ctxFactory.Create;

//            try
//            {
//                // Validate sample exists in this lab
//                var sampleExists = await ctx.Samples
//                    .AnyAsync(s => s.Id == sampleId && s.Lab.Id == _userDetailsJwtService.LabId);

//                if (!sampleExists)
//                {
//                    throw new UnauthorizedAccessException($"Sample {sampleId} not found");
//                }

//                // Get reportable assays based on the selected panel IDs only
//                var reportableAssays = (await ReportableAssayRs.FetchReportableAssaysByPanelIds(selectedPanelIds, _userDetailsJwtService.LabId, ctx))
//                    .OrderBy(ra => ra.Name)
//                    .ToList();

//                if (!reportableAssays.Any())
//                {
//                    throw new ArgumentException("No active panels found for selected IDs");
//                }

//                // Generate PDF content with selected panels only
//                var pdfContent = await GeneratePdfForPreview(sampleId, selectedPanelIds);
//                var pdfFileName = await GeneratePdfFileName(sampleId, ctx);

//                // Generate CSV content with selected panels only
//                string csvContent = null;
//                string csvFileName = null;
                
//                try
//                {
//                    csvContent = await GenerateCsvForPreview(sampleId, selectedPanelIds);
//                    csvFileName = await GenerateCsvFileName(sampleId, ctx);
//                }
//                catch (Exception)
//                {
//                    csvContent = null;
//                    csvFileName = null;
//                }

//                return ReportPreviewRs.Create(sampleId, Convert.ToBase64String(pdfContent), pdfFileName, csvContent ?? string.Empty, csvFileName ?? string.Empty, reportableAssays);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception($"Error regenerating report preview for sample {sampleId}: {ex.Message}", ex);
//            }
//        }

//        public async Task<GenerateReportsResponse> GenerateReports(List<int> sampleIds)
//        {
//            var results = new List<ReportResult>();
//            var downloadFiles = new List<DownloadFile>();
//            var reportedOn = DateTime.Now;

//            foreach (var sampleId in sampleIds)
//            {
//                try
//                {
//                    await using var ctx = _ctxFactory.Create;
                    
//                    // Get all active panels for this sample
//                    var selectedPanelIds = await ctx.SamplePanels
//                        .Where(sp => sp.SampleId == sampleId && sp.Sample.Manifest.LabId == _userDetailsJwtService.LabId && sp.Active && !sp.Deleted)
//                        .Select(sp => sp.Id)
//                        .ToListAsync();

//                    if (selectedPanelIds.Any())
//                    {
//                        var userId = _userDetailsJwtService.UserId.Value;
                        
//                        // Generate reports and get file contents for download (like original Blazor behavior)
//                        (byte[] csvContent, byte[] pdfContent, string csvFileName, string pdfFileName) = await GenerateReportsForSample(sampleId, userId, selectedPanelIds, reportedOn);

//                        // Add files for download (Base64 encoded for JSON transfer)
//                        downloadFiles.Add(new DownloadFile
//                        {
//                            FileName = csvFileName,
//                            ContentType = "text/csv",
//                            Content = Convert.ToBase64String(csvContent),
//                            SampleId = sampleId,
//                            FileType = "CSV"
//                        });

//                        downloadFiles.Add(new DownloadFile
//                        {
//                            FileName = pdfFileName,
//                            ContentType = "application/pdf",
//                            Content = Convert.ToBase64String(pdfContent),
//                            SampleId = sampleId,
//                            FileType = "PDF"
//                        });
                        
//                        results.Add(new ReportResult 
//                        { 
//                            SampleId = sampleId, 
//                            Success = true,
//                            CsvFilePath = csvFileName,
//                            PdfFilePath = pdfFileName
//                        });
//                    }
//                    else
//                    {
//                        results.Add(new ReportResult 
//                        { 
//                            SampleId = sampleId, 
//                            Success = false, 
//                            Error = "No active panels found for sample" 
//                        });
//                    }
//                }
//                catch (Exception ex)
//                {
//                    results.Add(new ReportResult 
//                    { 
//                        SampleId = sampleId, 
//                        Success = false, 
//                        Error = ex.Message 
//                    });
//                }
//            }

//            return new GenerateReportsResponse
//            {
//                TotalRequested = sampleIds.Count,
//                Successful = results.Count(r => r.Success),
//                Failed = results.Count(r => !r.Success),
//                Results = results,
//                DownloadFiles = downloadFiles
//            };
//        }

//        private async Task<(byte[] csvContent, byte[] pdfContent, string csvFileName, string pdfFileName)> GenerateReportsForSample(int sampleId, int userId, IEnumerable<int> selectedPanelIds, DateTime reportedOn)
//        {
//            try
//            {
//                await using var ctx = _ctxFactory.Create;
                
//                // Create a concrete SampleGraph using the same method as preview
//                var sampleGraph = await CreateRealSampleGraph(sampleId, ctx);
//                var sample = sampleGraph.Sample;
//                var stateAbbrev = sampleGraph.State.Abbreviation;

//                // Use CSV reporter logic to determine panels (same as original ReportOnSample)
//                //CsvReporter csvReporter = stateAbbrev switch
//                //{
//                //    "OH" => OHCsvReporter.Create(sampleGraph),
//                //    "MI" => MICsvReporter.Create(sampleGraph),
//                //    _ => throw new InvalidOperationException($"Unknown state: {stateAbbrev}")
//                //};

//                // Use CSV reporter's panel selection (includes Ohio compliance logic)
//                var panelsToReportOn = csvReporter.PanelsToReportOn(ctx, sampleGraph, selectedPanelIds).ToList();
//                panelsToReportOn = panelsToReportOn.Where(p => p.Id != 0).ToList(); // ignore invalid sample panels

//                // ProcessCsv returns compressed bytes, but we need plain text for download
//                var compressedCsvContents = csvReporter.ProcessCsv(panelsToReportOn);
//                var csvText = RawDataFile.Decompress(compressedCsvContents);
//                var csvContents = Encoding.UTF8.GetBytes(csvText);

//                // Generate PDF using the same method as preview (ProcessRealCoa)
//                var pdfContents = await ProcessRealCoa(sample, sampleGraph, panelsToReportOn);

//                // Generate filenames
//                var now = DateTime.Now.ToString("yyyyMMddHHmmssfff");
//                var csvFileName = $"{sample.LabSampleNr}_{sampleGraph.Client.PreferredName}_{now}.csv";
//                var pdfFileName = $"{sample.LabSampleNr}_{sampleGraph.Client.PreferredName}_{now}.pdf";

//                // Return file contents for download (same PDF generation as preview but still provides download)
//                return (csvContents, pdfContents, csvFileName, pdfFileName);
//            }
//            catch (Exception ex)
//            {
//                throw;
//            }
//        }

//        private async Task<SampleGraph> CreateRealSampleGraph(int sampleId, NCLimsContext ctx)
//        {
//            // Create JWT-compatible user service that doesn't depend on Blazor authentication
//            var jwtCompatibleUserService = new JwtCompatibleUserDetailService(_userDetailsJwtService);
//            var sampleGraph = new SampleGraph(jwtCompatibleUserService);
//            await sampleGraph.GetSample(sampleId, ctx);
//            await sampleGraph.GetReportingBranch(ctx);
//            return sampleGraph;
//        }

//        private async Task<byte[]> ProcessRealCoa(Sample sample, SampleGraph sampleGraph, List<SamplePanel> panelsToReportOn)
//        {
//            try
//            {
//                var stateAbbrev = sampleGraph.State.Abbreviation;
//                var coaResourcePath = $"NCLims.App.Resources.{sample.Manifest.ClientStateLicense.Client.Lab.MarijuanaCoAUnc}";
//                var isPlant = sampleGraph.ItemType.Name == "Plant";

//                var assembly = System.Reflection.Assembly.GetEntryAssembly();
//                if (assembly == null) throw new InvalidOperationException("Could not get entry assembly");
                
//                var availableResources = assembly.GetManifestResourceNames();
                
//                await using var resourceStream = assembly.GetManifestResourceStream(coaResourcePath);
//                if (resourceStream == null) throw new InvalidOperationException($"Could not find resource: {coaResourcePath}. Available resources: {string.Join(", ", availableResources)}");

//                CoAReporter reporter = stateAbbrev switch
//                {
//                    "OH" => OHCoAReporter.Create(_fileStorageService, isPlant),
//                    "MI" => MICoAReporter.Create(_fileStorageService, isPlant),
//                    _ => throw new InvalidOperationException($"Unknown state: {stateAbbrev}")
//                };

//                return reporter.ProcessCoA(sampleGraph, resourceStream, panelsToReportOn);
//            }
//            catch (ArgumentNullException ex) when (ex.ParamName == "imageStream")
//            {
//                var panelImages = panelsToReportOn.Select(p => $"Panel {p.Panel.Name}: AccreditationImage = '{p.Panel.AccreditationImage}'").ToList();
//                throw new Exception($"PDF preview unavailable - missing required accreditation image files. Check that all Panel.AccreditationImage files are set as Embedded Resources in NCLims.App/Resources/", ex);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception($"Failed to process CoA for sample {sample.Id}: {ex.Message}", ex);
//            }
//        }

//        private async Task<byte[]> GeneratePdfForPreview(int sampleId, IEnumerable<int> selectedPanelIds)
//        {
//            try
//            {
//                await using var ctx = _ctxFactory.Create;
                
//                // Create a concrete SampleGraph using a simplified user service that won't call Blazor auth
//                var sampleGraph = await CreateRealSampleGraph(sampleId, ctx);
//                var sample = sampleGraph.Sample;
//                var stateAbbrev = sampleGraph.State.Abbreviation;

//                CsvReporter csvReporter = stateAbbrev switch
//                {
//                    "OH" => OHCsvReporter.Create(sampleGraph),
//                    "MI" => MICsvReporter.Create(sampleGraph),
//                    _ => throw new InvalidOperationException($"Unknown state: {stateAbbrev}")
//                };

//                var panelsToReportOn = csvReporter.PanelsToReportOn(ctx, sampleGraph, selectedPanelIds).ToList();
//                panelsToReportOn = panelsToReportOn.Where(p => p.Id != 0).ToList(); // ignore invalid sample panels

//                // Generate PDF content (same as ProcessRealCoa but without saving)
//                return await ProcessRealCoa(sample, sampleGraph, panelsToReportOn);
//            }
//            catch (Exception ex)
//            {
//                throw new Exception($"Failed to generate PDF preview for sample {sampleId}: {ex.Message}", ex);
//            }
//        }

        private async Task<string> GeneratePdfFileName(int sampleId, NCLimsContext ctx)
        {
            var sample = await ctx.Samples
                .AsNoTracking()
                .Include(s => s.Manifest)
                .ThenInclude(m => m.ClientStateLicense)
                .ThenInclude(csl => csl.Client)
                .FirstAsync(s => s.Id == sampleId);

            var now = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            return $"{sample.LabSampleNr}_{sample.Manifest.ClientStateLicense.Client.PreferredName}_{now}.pdf";
        }

//        private async Task<string> GenerateCsvForPreview(int sampleId, IEnumerable<int> selectedPanelIds)
//        {
//            try
//            {
//                await using var ctx = _ctxFactory.Create;
                
//                // Create SampleGraph using the same method as PDF generation
//                var sampleGraph = await CreateRealSampleGraph(sampleId, ctx);
//                var stateAbbrev = sampleGraph.State.Abbreviation;

//                // Use CSV reporter logic to determine panels (same as original ReportOnSample)
//                CsvReporter csvReporter = stateAbbrev switch
//                {
//                    "OH" => OHCsvReporter.Create(sampleGraph),
//                    "MI" => MICsvReporter.Create(sampleGraph),
//                    _ => throw new InvalidOperationException($"Unknown state: {stateAbbrev}")
//                };

//                // Use CSV reporter's panel selection (TestCategory should be loaded via CreateRealSampleGraph)
//                var panelsToReportOn = csvReporter.PanelsToReportOn(ctx, sampleGraph, selectedPanelIds).ToList();
//                panelsToReportOn = panelsToReportOn.Where(p => p.Id != 0).ToList(); // ignore invalid sample panels

//                // Generate CSV content (same as original ReportOnSample)
//                var compressedCsvContents = csvReporter.ProcessCsv(panelsToReportOn);
//                var csvText = RawDataFile.Decompress(compressedCsvContents);

//                return csvText;
//            }
//            catch (Exception ex)
//            {
//                throw new Exception($"Failed to generate CSV preview for sample {sampleId}: {ex.Message}", ex);
//            }
//        }

        private async Task<string> GenerateCsvFileName(int sampleId, NCLimsContext ctx)
        {
            var sample = await ctx.Samples
                .AsNoTracking()
                .Include(s => s.Manifest)
                .ThenInclude(m => m.ClientStateLicense)
                .ThenInclude(csl => csl.Client)
                .FirstAsync(s => s.Id == sampleId);

            var now = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            return $"{sample.LabSampleNr}_{sample.Manifest.ClientStateLicense.Client.PreferredName}_{now}.csv";
        }

        private async Task<ClientStateLicense> GetLicense(NCLimsContext ctx, Manifest manifest)
        {
            var license = await ctx.ClientStateLicenses
                .Include(c => c.Client)
                .ThenInclude(c => c.Lab)
                .ThenInclude(c => c.LabLicenses)
                .Include(c => c.ClientLicenseType)
                .Where(c => c.Id == manifest.ClientStateLicenseId)
                .FirstOrDefaultAsync();

            return license;
        }

//        public async Task<SendToCcResponse> SendToConfidentCannabis(List<int> sampleIds)
//        {
//            var results = new List<CcResult>();

//            foreach (var sampleId in sampleIds)
//            {
//                try
//                {
//                    await using var ctx = _ctxFactory.Create;

//                    // Get all active panels for this sample (same as Generate Reports)
//                    var selectedPanelIds = await ctx.SamplePanels
//                        .Where(sp => sp.SampleId == sampleId && sp.Sample.Manifest.LabId == _userDetailsJwtService.LabId && sp.Active && !sp.Deleted)
//                        .Select(sp => sp.Id)
//                        .ToListAsync();

//                    if (selectedPanelIds.Any())
//                    {
//                        var manifest = await ctx.Samples
//                            .Where(s => s.Id == sampleId)
//                            .Select(s => s.Manifest)
//                            .FirstAsync();

//                        var license = await GetLicense(ctx, manifest);
//                        if (!_env.IsProduction() && 
//                            license.Client.Name != "Rope-A-Dope" && 
//                            license.Client.CcClientId != 23665)
//                        {
//                            throw new Exception("This client is not allowed to process CC orders");
//                        }

//                        var ccResponse = await _ccApiService.SendSampleToCc(sampleId, selectedPanelIds);
                        
//                        if (ccResponse.Success)
//                        {
//                            results.Add(new CcResult 
//                            { 
//                                SampleId = sampleId, 
//                                Success = true,
//                                CcOrderId = ccResponse.Order?.Id ?? "CC_SUCCESS_" + sampleId
//                            });
//                        }
//                        else
//                        {
//                            results.Add(new CcResult 
//                            { 
//                                SampleId = sampleId, 
//                                Success = false, 
//                                Error = ccResponse.Error_Message ?? "Failed to send to Confident Cannabis"
//                            });
//                        }
//                    }
//                    else
//                    {
//                        results.Add(new CcResult 
//                        { 
//                            SampleId = sampleId, 
//                            Success = false, 
//                            Error = "No active panels found for sample" 
//                        });
//                    }
//                }
//                catch (Exception ex)
//                {
//                    results.Add(new CcResult 
//                    { 
//                        SampleId = sampleId, 
//                        Success = false, 
//                        Error = ex.Message 
//                    });
//                }
//            }

        //    return new SendToCcResponse
        //    {
        //        TotalRequested = sampleIds.Count,
        //        Successful = results.Count(r => r.Success),
        //        Failed = results.Count(r => !r.Success),
        //        Results = results
        //    };
        //}

        //public async Task<ReportPreviewRs> RegenerateReportPreview(int sampleId, List<int> selectedPanelIds)
        //{
        //    await using var ctx = _ctxFactory.Create;

        //    try
        //    {
        //        // Validate sample exists in this lab
        //        var sampleExists = await ctx.Samples
        //            .AnyAsync(s => s.Id == sampleId && s.Lab.Id == _userDetailsJwtService.LabId);

        //        if (!sampleExists)
        //        {
        //            throw new UnauthorizedAccessException($"Sample {sampleId} not found");
        //        }

        //        // Get reportable assays based on the selected panel IDs only
        //        var reportableAssays = (await ReportableAssayRs.FetchReportableAssaysByPanelIds(selectedPanelIds, _userDetailsJwtService.LabId, ctx))
        //            .OrderBy(ra => ra.Name)
        //            .ToList();

        //        if (!reportableAssays.Any())
        //        {
        //            throw new ArgumentException("No active panels found for selected IDs");
        //        }

        //        // Generate PDF content with selected panels only
        //        var pdfContent = await GeneratePdfForPreview(sampleId, selectedPanelIds);
        //        var pdfFileName = await GeneratePdfFileName(sampleId, ctx);

        //        // Generate CSV content with selected panels only
        //        string csvContent = null;
        //        string csvFileName = null;
                
        //        try
        //        {
        //            csvContent = await GenerateCsvForPreview(sampleId, selectedPanelIds);
        //            csvFileName = await GenerateCsvFileName(sampleId, ctx);
        //        }
        //        catch (Exception)
        //        {
        //            csvContent = null;
        //            csvFileName = null;
        //        }

        //        return ReportPreviewRs.Create(sampleId, Convert.ToBase64String(pdfContent), pdfFileName, csvContent ?? string.Empty, csvFileName ?? string.Empty, reportableAssays);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Error regenerating report preview for sample {sampleId}: {ex.Message}", ex);
        //    }
        //}

        //public async Task<SendToMetrcResponse> SendToMetrc(List<int> sampleIds, bool includeCoaFile = false, bool generateReports = true)
        //{
        //    var results = new List<MetrcResult>();

        //    foreach (var sampleId in sampleIds)
        //    {
        //        try
        //        {
        //            await using var ctx = _ctxFactory.Create;

        //            // Get all active panels for this sample (same as other bulk operations)
        //            var selectedPanelIds = await ctx.SamplePanels
        //                .Where(sp => sp.SampleId == sampleId && sp.Sample.Manifest.LabId == _userDetailsJwtService.LabId && sp.Active && !sp.Deleted)
        //                .Select(sp => sp.Id)
        //                .ToListAsync();

        //            if (selectedPanelIds.Any())
        //            {
        //                var manifest = await ctx.Samples
        //                    .Where(s => s.Id == sampleId)
        //                    .Select(s => s.Manifest)
        //                    .FirstAsync();

        //                var license = await GetLicense(ctx, manifest);
        //                if (!_env.IsProduction() && 
        //                    license.Client.Name != "Rope-A-Dope" && 
        //                    license.Client.CcClientId != 23665)
        //                {
        //                    throw new Exception("This client is not allowed to process CC orders");
        //                }

        //                if (generateReports)
        //                {
        //                    await GenerateReports(new List<int> { sampleId });
        //                }

        //                var metrcResponse = await _metrcApiServiceJwt.RecordLabTest(sampleId, _userDetailsJwtService.LabId.Value, includeCoaFile);
                        
        //                if (metrcResponse.Success)
        //                {
        //                    results.Add(new MetrcResult 
        //                    { 
        //                        SampleId = sampleId, 
        //                        Success = true,
        //                        MetrcTransactionId = metrcResponse.Data ?? string.Empty
        //                    });
        //                }
        //                else
        //                {
        //                    var errors = string.Join(" ", metrcResponse.Errors.Select(x => x.Message));
        //                    results.Add(new MetrcResult 
        //                    { 
        //                        SampleId = sampleId, 
        //                        Success = false,
        //                        Error = errors
        //                    });
        //                }
        //            }
        //            else
        //            {
        //                results.Add(new MetrcResult 
        //                { 
        //                    SampleId = sampleId, 
        //                    Success = false, 
        //                    Error = "No active panels found for sample" 
        //                });
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            results.Add(new MetrcResult 
        //            { 
        //                SampleId = sampleId, 
        //                Success = false, 
        //                Error = ex.Message 
        //            });
        //        }
        //    }

        //    return new SendToMetrcResponse
        //    {
        //        TotalRequested = sampleIds.Count,
        //        Successful = results.Count(r => r.Success),
        //        Failed = results.Count(r => !r.Success),
        //        Results = results
        //    };
        //}

        //public async Task<SendToCcAndMetrcResponse> SendToCcAndMetrc(List<int> sampleIds, bool includeCoaFile = false)
        //{
        //    var ccResult = await SendToConfidentCannabis(sampleIds);
            
        //    var metrcResult = await SendToMetrc(sampleIds, includeCoaFile: includeCoaFile, generateReports: false);

        //    var results = new List<CcAndMetrcResult>();

        //    foreach (var sampleId in sampleIds)
        //    {
        //        var ccSampleResult = ccResult.Results.FirstOrDefault(r => r.SampleId == sampleId);
        //        var metrcSampleResult = metrcResult.Results.FirstOrDefault(r => r.SampleId == sampleId);

        //        results.Add(await CcAndMetrcResult.Create(sampleId, ccSampleResult, metrcSampleResult));
        //    }

        //    return new SendToCcAndMetrcResponse
        //    {
        //        TotalRequested = sampleIds.Count,
        //        Successful = results.Count(r => r.Success),
        //        Failed = results.Count(r => !r.Success),
        //        Results = results
        //    };
        //}

        //public async Task<DownloadReportResponse> DownloadReport(int sampleId, List<int> selectedPanelIds, string format)
        //{
        //    var (csvContent, pdfContent, csvFileName, pdfFileName) = await GenerateReportsForSample(sampleId, 0, selectedPanelIds, DateTime.Now);
            
        //    var response = new DownloadReportResponse
        //    {
        //        SampleId = sampleId,
        //        Format = format
        //    };

        //    if (format == "coa" || format == "both")
        //    {
        //        response.Files.Add(DownloadFileRs.CreatePdf(pdfFileName, pdfContent));
        //    }

        //    if (format == "csv" || format == "both")
        //    {
        //        response.Files.Add(DownloadFileRs.CreateCsv(csvFileName, csvContent));
        //    }

        //    return response;
        //}

        //private IQueryable<Sample> BuildSampleBaseQuery(NCLimsContext ctx)
        //{
        //    return ctx.Samples
        //        .AsNoTracking()
        //        .Include(s => s.Manifest)
        //            .ThenInclude(m => m.ClientStateLicense)
        //                .ThenInclude(csl => csl.Client)
        //        .Include(s => s.ItemCategory)
        //        .Include(s => s.SamplePanels.Where(sp => sp.Active && !sp.Deleted))
        //            .ThenInclude(sp => sp.Panel)
        //        .Include(s => s.SamplePanels.Where(sp => sp.Active && !sp.Deleted))
        //            .ThenInclude(sp => sp.LabBatchSamplePanels)
        //                .ThenInclude(lbsp => lbsp.LabBatch)
        //        .Include(s => s.SamplePanels.Where(sp => sp.Active && !sp.Deleted))
        //            .ThenInclude(sp => sp.ReportHistories)
        //        .Where(s => s.Manifest.LabId == _userDetailsJwtService.LabId && s.Active && !s.Deleted);
        //}

//        private IQueryable<Sample> BuildNonReportedSamplesQuery(NCLimsContext ctx)
//        {
//            return BuildSampleBaseQuery(ctx)
//                .Where(s => !s.SamplePanels.Any(sp => sp.ReportHistories.Any()));
//        }

//        private IQueryable<Sample> BuildReportedSamplesQuery(NCLimsContext ctx, DateTime startDate, DateTime endDate)
//        {
//            return BuildSampleBaseQuery(ctx)
//                .Include(s => s.SamplePanels)
//                    .ThenInclude(sp => sp.ReportHistories)
//                        .ThenInclude(rh => rh.ReportFile)
//                .Where(s => s.SamplePanels.Any(sp => sp.ReportHistories.Any(rh =>
//                        rh.ReportFile.CreatedOn >= startDate &&
//                        rh.ReportFile.CreatedOn <= endDate)) &&
//                       s.SamplePanels.Any(sp => sp.Active && !sp.Deleted));
//        }

//        private IQueryable<Sample> BuildArchiveSamplesQuery(NCLimsContext ctx)
//        {
//            var thirtyDaysAgo = DateTime.Now.AddDays(-30);
            
//            return BuildSampleBaseQuery(ctx)
//                .Include(s => s.SamplePanels)
//                    .ThenInclude(sp => sp.ReportHistories)
//                        .ThenInclude(rh => rh.ReportFile)
//                .Where(s => s.ReceivedOn.HasValue && s.ReceivedOn < thirtyDaysAgo ||
//                           s.SamplePanels.Any(sp => sp.ReportHistories.Any(rh =>
//                               rh.ReportFile.CreatedOn < thirtyDaysAgo)));
//        }

//        private (DateTime startDate, DateTime endDate) CalculateDateRange(string dateRange)
//        {
//            var endDate = DateTime.Now;
//            var startDate = dateRange switch
//            {
//                "7Days" => endDate.AddDays(-7),
//                "30Days" => endDate.AddDays(-30),
//                "90Days" => endDate.AddDays(-90),
//                _ => endDate.AddDays(-30)
//            };
//            return (startDate, endDate);
//        }

//        private IQueryable<Sample> ApplyFilters(IQueryable<Sample> baseQuery, SampleQueueFilterRequest request)
//        {
//            baseQuery = ApplySearchFilter(baseQuery, request.SearchTerm);
//            baseQuery = ApplyClientFilter(baseQuery, request.ClientId);
//            baseQuery = ApplyAssayFilter(baseQuery, request.AssayIds);
//            baseQuery = ApplyDateRangeFilter(baseQuery, request.DueDateFrom, request.DueDateTo);
            
//            var dueDateFilter = request.DueDateFilter ?? MapSpecialFilterToDueDateFilter(request.SpecialFilter);
//            baseQuery = ApplyDueDateFilter(baseQuery, dueDateFilter);
            
//            return baseQuery;
//        }

//        private IQueryable<Sample> ApplySearchFilter(IQueryable<Sample> baseQuery, string searchTerm)
//        {
//            if (string.IsNullOrWhiteSpace(searchTerm))
//                return baseQuery;

//            return baseQuery.Where(s =>
//                s.LabSampleNr.ToString().Contains(searchTerm) ||
//                (s.Manifest.MetrcManifestId != null && s.Manifest.MetrcManifestId.Contains(searchTerm)) ||
//                (s.ItemBrand != null && s.ItemBrand.Contains(searchTerm)) ||
//                s.Manifest.ClientStateLicense.Client.Name.Contains(searchTerm) ||
//                s.SamplePanels.Any(sp => sp.Panel.Slug != null && sp.Panel.Slug.Contains(searchTerm)) ||
//                s.SamplePanels.Any(sp => sp.Panel.Name != null && sp.Panel.Name.Contains(searchTerm))
//            );
//        }

//        private IQueryable<Sample> ApplyClientFilter(IQueryable<Sample> baseQuery, string clientId)
//        {
//            if (string.IsNullOrWhiteSpace(clientId) || clientId == FilterConstants.ALL_CLIENTS)
//                return baseQuery;

//            if (int.TryParse(clientId, out int clientIdInt))
//            {
//                var filteredQuery = baseQuery.Where(s => s.Manifest.ClientStateLicense.ClientId == clientIdInt);
                
//                // Order by samples that have any assays first
//                return filteredQuery.OrderByDescending(s => 
//                    s.SamplePanels.Any(sp => sp.Active && !sp.Deleted))
//                    .ThenBy(s => s.LabSampleNr);
//            }
            
//            return baseQuery;
//        }

//        private IQueryable<Sample> ApplyAssayFilter(IQueryable<Sample> baseQuery, string[] assayIds)
//        {
//            if (assayIds == null || assayIds.Length == 0)
//                return baseQuery;

//            return baseQuery.Where(s => s.SamplePanels.Any(sp => 
//                sp.Active && !sp.Deleted && 
//                assayIds.Contains(sp.Panel.Id.ToString())));
//        }

//        private IQueryable<Sample> ApplyDueDateFilter(IQueryable<Sample> baseQuery, string dueDateFilter)
//        {
//            if (string.IsNullOrWhiteSpace(dueDateFilter))
//                return baseQuery;

//            var today = DateTime.Today;
            
//            return dueDateFilter switch
//            {
//                "DueToday" => baseQuery.Where(s => s.SamplePanels.Any(sp => sp.Active && !sp.Deleted &&
//                    sp.GoalDue.HasValue && sp.GoalDue.Value.Date == today)),
//                "DueTomorrow" => baseQuery.Where(s => s.SamplePanels.Any(sp => sp.Active && !sp.Deleted &&
//                    sp.GoalDue.HasValue && sp.GoalDue.Value.Date == today.AddDays(1))),
//                "DPMEarlyStart" => baseQuery.Where(s => s.EarlyStartDeferred),
//                _ => baseQuery
//            };
//        }

//        private static string MapSpecialFilterToDueDateFilter(string specialFilter)
//        {
//            if (string.IsNullOrWhiteSpace(specialFilter))
//                return null;

//            return specialFilter.ToLower() switch
//            {
//                "duetoday" => "DueToday",
//                "duetomorrow" => "DueTomorrow",
//                "dpmeearlystart" => "DPMEarlyStart",
//                _ => null
//            };
//        }

//        private static IQueryable<Sample> ApplyDateRangeFilter(IQueryable<Sample> baseQuery, DateTime? dateFrom, DateTime? dateTo)
//        {
//            if (dateFrom.HasValue || dateTo.HasValue)
//            {
//                return baseQuery.Where(s => s.NeededBy > DateTime.MinValue &&
//                    (!dateFrom.HasValue || s.NeededBy.Date >= dateFrom.Value.Date) &&
//                    (!dateTo.HasValue || s.NeededBy.Date <= dateTo.Value.Date));
//            }
//            return baseQuery;
//        }

        private async Task<string> ValidateSampleAndGetState(NCLimsContext ctx, int sampleId)
        {
            var stateAbbreviation = await ctx.Samples
                .Where(s => s.Id == sampleId && s.Lab.Id == _userDetailsJwtService.LabId)
                .Select(s => s.Lab.State.Abbreviation)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(stateAbbreviation))
            {
                throw new UnauthorizedAccessException($"Sample {sampleId} not found");
            }

            return stateAbbreviation.ToUpper();
        }

        // ========================================
        // MIGRATED IMPLEMENTATIONS - Using SampleAssay (was SamplePanel)
        // ========================================

        public async Task<SampleQueuePagedResponse> GetNonReportedSamples(SampleQueueFilterRequest request)
        {
            try
            {
                await using var ctx = _ctxFactory.Create;
                ctx.ChangeTracker.Clear();

                var unfilteredBaseQuery = BuildNonReportedSamplesQuery(ctx);
                var filteredQuery = ApplyFilters(unfilteredBaseQuery, request);

                return await BuildPagedResponse(request, unfilteredBaseQuery, filteredQuery);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<SampleQueuePagedResponse> GetReportedSamples(SampleQueueFilterRequest request)
        {
            await using var ctx = _ctxFactory.Create;
            ctx.ChangeTracker.Clear();

            var (startDate, endDate) = CalculateDateRange(request.DateRange);
            var baseQuery = BuildReportedSamplesQuery(ctx, startDate, endDate);
            var filteredQuery = ApplyFilters(baseQuery, request);

            return await BuildPagedResponse(request, baseQuery, filteredQuery);
        }

        public async Task<SampleQueuePagedResponse> GetArchiveSamples(SampleQueueFilterRequest request)
        {
            await using var ctx = _ctxFactory.Create;
            ctx.ChangeTracker.Clear();

            var baseQuery = BuildArchiveSamplesQuery(ctx);
            var filteredQuery = ApplyFilters(baseQuery, request);

            return await BuildPagedResponse(request, baseQuery, filteredQuery);
        }

        // MIGRATED: GetReportPreview using SampleAssay
        public async Task<ReportPreviewRs> GetReportPreview(int sampleId)
        {
            await using var ctx = _ctxFactory.Create;
            ctx.ChangeTracker.Clear();

            try
            {
                // Single query to get sample data and validate access
                var sampleData = await ctx.Samples
                    .GetSampleReportData(sampleId, _userDetailsJwtService.LabId.Value);

                if (sampleData == null)
                {
                    throw new UnauthorizedAccessException($"Sample {sampleId} not found or not accessible for lab {_userDetailsJwtService.LabId}");
                }

                // Get reportable assays efficiently - MIGRATED: Using SampleAssay
                var reportableAssays = (await ReportableAssayRs.FetchReportableAssays(sampleId, _userDetailsJwtService.LabId, ctx))
                    .OrderBy(ra => ra.Name)
                    .ToList();

                // Generate filenames
                var now = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                var pdfFileName = $"{sampleData.LabSampleNr}_{sampleData.ClientName}_{now}.pdf";
                var csvFileName = $"{sampleData.LabSampleNr}_{sampleData.ClientName}_{now}.csv";

                // If no assays, return empty preview with message
                if (!reportableAssays.Any())
                {
                    return ReportPreviewRs.Create(
                        sampleId,
                        string.Empty,
                        pdfFileName,
                        "No assays available for this sample",
                        csvFileName,
                        reportableAssays);
                }

                // Get assay IDs from reportable assays - MIGRATED: PanelId → AssayId
                var assayIds = reportableAssays.Select(ra => ra.AssayId).ToList();

                // Generate CSV content from SampleAnalyteReportableResults
                var csvContent = await GenerateCsvContent(sampleId, assayIds, ctx);

                // Generate PDF content using Telerik
                var pdfBytes = await GeneratePdfContent(sampleId, assayIds, ctx);
                var pdfContent = pdfBytes.Length > 0 ? Convert.ToBase64String(pdfBytes) : string.Empty;

                return ReportPreviewRs.Create(
                    sampleId,
                    pdfContent,
                    pdfFileName,
                    csvContent,
                    csvFileName,
                    reportableAssays);
            }
            catch (UnauthorizedAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving report preview for sample {sampleId}: {ex.Message}", ex);
            }
        }

        // MIGRATED: RegenerateReportPreview using SampleAssay (selectedPanelIds → selectedAssayIds)
        public async Task<ReportPreviewRs> RegenerateReportPreview(int sampleId, List<int> selectedAssayIds)
        {
            await using var ctx = _ctxFactory.Create;

            try
            {
                // Validate sample exists in this lab
                var sampleExists = await ctx.Samples
                    .AnyAsync(s => s.Id == sampleId && s.Lab.Id == _userDetailsJwtService.LabId);

                if (!sampleExists)
                {
                    throw new UnauthorizedAccessException($"Sample {sampleId} not found");
                }

                // Get reportable assays based on the selected assay IDs only - MIGRATED
                // FIX: Pass sampleId to filter by both sample and assay IDs
                var reportableAssays = (await ReportableAssayRs.FetchReportableAssaysByAssayIds(sampleId, selectedAssayIds, _userDetailsJwtService.LabId, ctx))
                    .OrderBy(ra => ra.Name)
                    .ToList();

                if (!reportableAssays.Any())
                {
                    throw new ArgumentException("No active assays found for selected IDs");
                }

                // Generate filenames
                var pdfFileName = await GeneratePdfFileName(sampleId, ctx);
                var csvFileName = await GenerateCsvFileName(sampleId, ctx);

                // Generate CSV content with selected assays only
                var csvContent = await GenerateCsvContent(sampleId, selectedAssayIds, ctx);

                // Generate PDF content using Telerik
                var pdfBytes = await GeneratePdfContent(sampleId, selectedAssayIds, ctx);
                var pdfContent = pdfBytes.Length > 0 ? Convert.ToBase64String(pdfBytes) : string.Empty;

                return ReportPreviewRs.Create(
                    sampleId,
                    pdfContent,
                    pdfFileName,
                    csvContent,
                    csvFileName,
                    reportableAssays);
            }
            catch (Exception ex) when (ex is not UnauthorizedAccessException && ex is not ArgumentException)
            {
                throw new Exception($"Error regenerating report preview for sample {sampleId}: {ex.Message}", ex);
            }
        }

        // MIGRATED: DownloadReport using SampleAssay (selectedPanelIds → selectedAssayIds)
        public async Task<DownloadReportResponse> DownloadReport(int sampleId, List<int> selectedAssayIds, string format)
        {
            await using var ctx = _ctxFactory.Create;

            // Get sample info for filename generation
            var sample = await ctx.Samples
                .Include(s => s.Manifest).ThenInclude(m => m.ClientStateLicense).ThenInclude(csl => csl.Client)
                .FirstAsync(s => s.Id == sampleId);

            var clientName = sample.Manifest?.ClientStateLicense?.Client?.PreferredName ?? "Unknown";
            var now = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            var csvFileName = $"{sample.LabSampleNr}_{clientName}_{now}.csv";
            var pdfFileName = $"{sample.LabSampleNr}_{clientName}_{now}.pdf";

            // Generate CSV content
            var csvContent = await GenerateCsvContent(sampleId, selectedAssayIds, ctx);

            // Generate PDF content
            var pdfBytes = await GeneratePdfContent(sampleId, selectedAssayIds, ctx);

            var response = new DownloadReportResponse
            {
                SampleId = sampleId,
                Format = format
            };

            if (format == "coa" || format == "both")
            {
                // Generate PDF using Telerik
                response.Files.Add(DownloadFileRs.CreatePdf(pdfFileName, pdfBytes));
            }

            if (format == "csv" || format == "both")
            {
                // Generate actual CSV content
                var csvBytes = Encoding.UTF8.GetBytes(csvContent);
                response.Files.Add(DownloadFileRs.CreateCsv(csvFileName, csvBytes));
            }

            return response;
        }

        // MIGRATED: GenerateReports using SampleAssay (SamplePanels → SampleAssays)
        public async Task<GenerateReportsResponse> GenerateReports(List<int> sampleIds)
        {
            var results = new List<ReportResult>();
            var downloadFiles = new List<DownloadFile>();
            var reportedOn = DateTime.Now;

            foreach (var sampleId in sampleIds)
            {
                try
                {
                    await using var ctx = _ctxFactory.Create;

                    // Get all active assays for this sample - MIGRATED: SamplePanels → SampleAssays
                    var selectedAssayIds = await ctx.SampleAssays
                        .Where(sa => sa.SampleId == sampleId && sa.Sample.Manifest.LabId == _userDetailsJwtService.LabId && sa.Active && !sa.Deleted)
                        .Select(sa => sa.Id)
                        .ToListAsync();

                    if (selectedAssayIds.Any())
                    {
                        var userId = _userDetailsJwtService.UserId.Value;

                        // TODO: Generate reports when CsvReporter/CoAReporter are migrated
                        // (byte[] csvContent, byte[] pdfContent, string csvFileName, string pdfFileName) = await GenerateReportsForSample(sampleId, userId, selectedAssayIds, reportedOn);

                        // Generate filenames
                        var sample = await ctx.Samples
                            .Include(s => s.Manifest).ThenInclude(m => m.ClientStateLicense).ThenInclude(csl => csl.Client)
                            .FirstAsync(s => s.Id == sampleId);
                        var clientName = sample.Manifest?.ClientStateLicense?.Client?.PreferredName ?? "Unknown";
                        var now = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                        var csvFileName = $"{sample.LabSampleNr}_{clientName}_{now}.csv";
                        var pdfFileName = $"{sample.LabSampleNr}_{clientName}_{now}.pdf";

                        // Get assay IDs for CSV generation
                        var assayIds = await ctx.SampleAssays
                            .Where(sa => selectedAssayIds.Contains(sa.Id))
                            .Select(sa => sa.AssayId)
                            .ToListAsync();

                        // Generate actual CSV content
                        var csvContent = await GenerateCsvContent(sampleId, assayIds, ctx);

                        // Generate PDF content
                        var pdfBytes = await GeneratePdfContent(sampleId, assayIds, ctx);

                        downloadFiles.Add(new DownloadFile
                        {
                            FileName = csvFileName,
                            ContentType = "text/csv",
                            Content = Convert.ToBase64String(Encoding.UTF8.GetBytes(csvContent)),
                            SampleId = sampleId,
                            FileType = "CSV"
                        });

                        downloadFiles.Add(new DownloadFile
                        {
                            FileName = pdfFileName,
                            ContentType = "application/pdf",
                            Content = pdfBytes.Length > 0 ? Convert.ToBase64String(pdfBytes) : string.Empty,
                            SampleId = sampleId,
                            FileType = "PDF"
                        });

                        results.Add(new ReportResult
                        {
                            SampleId = sampleId,
                            Success = true,
                            CsvFilePath = csvFileName,
                            PdfFilePath = pdfFileName
                        });
                    }
                    else
                    {
                        results.Add(new ReportResult
                        {
                            SampleId = sampleId,
                            Success = false,
                            Error = "No active assays found for sample" // MIGRATED: panels → assays
                        });
                    }
                }
                catch (Exception ex)
                {
                    results.Add(new ReportResult
                    {
                        SampleId = sampleId,
                        Success = false,
                        Error = ex.Message
                    });
                }
            }

            return new GenerateReportsResponse
            {
                TotalRequested = sampleIds.Count,
                Successful = results.Count(r => r.Success),
                Failed = results.Count(r => !r.Success),
                Results = results,
                DownloadFiles = downloadFiles
            };
        }

        // MIGRATED: SendToConfidentCannabis using SampleAssay (SamplePanels → SampleAssays)
        public async Task<SendToCcResponse> SendToConfidentCannabis(List<int> sampleIds)
        {
            var results = new List<CcResult>();

            foreach (var sampleId in sampleIds)
            {
                try
                {
                    await using var ctx = _ctxFactory.Create;

                    // Get all active assays for this sample - MIGRATED: SamplePanels → SampleAssays
                    var selectedAssayIds = await ctx.SampleAssays
                        .Where(sa => sa.SampleId == sampleId && sa.Sample.Manifest.LabId == _userDetailsJwtService.LabId && sa.Active && !sa.Deleted)
                        .Select(sa => sa.Id)
                        .ToListAsync();

                    if (selectedAssayIds.Any())
                    {
                        var manifest = await ctx.Samples
                            .Where(s => s.Id == sampleId)
                            .Select(s => s.Manifest)
                            .FirstAsync();

                        var license = await GetLicense(ctx, manifest);
                        if (!_env.IsProduction() &&
                            license.Client.Name != "Rope-A-Dope" &&
                            license.Client.CcClientId != 23665)
                        {
                            throw new Exception("This client is not allowed to process CC orders");
                        }

                        // MIGRATED: panelIds → sampleAssayIds
                        var ccResponse = await _ccApiService.SendSampleToCc(sampleId, selectedAssayIds);

                        if (ccResponse.Success)
                        {
                            results.Add(new CcResult
                            {
                                SampleId = sampleId,
                                Success = true,
                                CcOrderId = ccResponse.Order?.Id ?? "CC_SUCCESS_" + sampleId
                            });
                        }
                        else
                        {
                            results.Add(new CcResult
                            {
                                SampleId = sampleId,
                                Success = false,
                                Error = ccResponse.Error_Message ?? "Failed to send to Confident Cannabis"
                            });
                        }
                    }
                    else
                    {
                        results.Add(new CcResult
                        {
                            SampleId = sampleId,
                            Success = false,
                            Error = "No active assays found for sample" // MIGRATED: panels → assays
                        });
                    }
                }
                catch (Exception ex)
                {
                    results.Add(new CcResult
                    {
                        SampleId = sampleId,
                        Success = false,
                        Error = ex.Message
                    });
                }
            }

            return new SendToCcResponse
            {
                TotalRequested = sampleIds.Count,
                Successful = results.Count(r => r.Success),
                Failed = results.Count(r => !r.Success),
                Results = results
            };
        }

        // MIGRATED: SendToMetrc using SampleAssay (SamplePanels → SampleAssays)
        public async Task<SendToMetrcResponse> SendToMetrc(List<int> sampleIds, bool includeCoaFile = false, bool generateReports = true)
        {
            var results = new List<MetrcResult>();

            foreach (var sampleId in sampleIds)
            {
                try
                {
                    await using var ctx = _ctxFactory.Create;

                    // Get all active assays for this sample - MIGRATED: SamplePanels → SampleAssays
                    var selectedAssayIds = await ctx.SampleAssays
                        .Where(sa => sa.SampleId == sampleId && sa.Sample.Manifest.LabId == _userDetailsJwtService.LabId && sa.Active && !sa.Deleted)
                        .Select(sa => sa.Id)
                        .ToListAsync();

                    if (selectedAssayIds.Any())
                    {
                        var manifest = await ctx.Samples
                            .Where(s => s.Id == sampleId)
                            .Select(s => s.Manifest)
                            .FirstAsync();

                        var license = await GetLicense(ctx, manifest);
                        if (!_env.IsProduction() &&
                            license.Client.Name != "Rope-A-Dope" &&
                            license.Client.CcClientId != 23665)
                        {
                            throw new Exception("This client is not allowed to process CC orders");
                        }

                        if (generateReports)
                        {
                            await GenerateReports(new List<int> { sampleId });
                        }

                        var metrcResponse = await _metrcApiServiceJwt.RecordLabTest(sampleId, _userDetailsJwtService.LabId.Value, includeCoaFile);

                        if (metrcResponse.Success)
                        {
                            results.Add(new MetrcResult
                            {
                                SampleId = sampleId,
                                Success = true,
                                MetrcTransactionId = metrcResponse.Data ?? string.Empty
                            });
                        }
                        else
                        {
                            var errors = string.Join(" ", metrcResponse.Errors.Select(x => x.Message));
                            results.Add(new MetrcResult
                            {
                                SampleId = sampleId,
                                Success = false,
                                Error = errors
                            });
                        }
                    }
                    else
                    {
                        results.Add(new MetrcResult
                        {
                            SampleId = sampleId,
                            Success = false,
                            Error = "No active assays found for sample" // MIGRATED: panels → assays
                        });
                    }
                }
                catch (Exception ex)
                {
                    results.Add(new MetrcResult
                    {
                        SampleId = sampleId,
                        Success = false,
                        Error = ex.Message
                    });
                }
            }

            return new SendToMetrcResponse
            {
                TotalRequested = sampleIds.Count,
                Successful = results.Count(r => r.Success),
                Failed = results.Count(r => !r.Success),
                Results = results
            };
        }

        // MIGRATED: SendToCcAndMetrc - calls migrated CC and METRC methods
        public async Task<SendToCcAndMetrcResponse> SendToCcAndMetrc(List<int> sampleIds, bool includeCoaFile = false)
        {
            var ccResult = await SendToConfidentCannabis(sampleIds);

            var metrcResult = await SendToMetrc(sampleIds, includeCoaFile: includeCoaFile, generateReports: false);

            var results = new List<CcAndMetrcResult>();

            foreach (var sampleId in sampleIds)
            {
                var ccSampleResult = ccResult.Results.FirstOrDefault(r => r.SampleId == sampleId);
                var metrcSampleResult = metrcResult.Results.FirstOrDefault(r => r.SampleId == sampleId);

                results.Add(await CcAndMetrcResult.Create(sampleId, ccSampleResult, metrcSampleResult));
            }

            return new SendToCcAndMetrcResponse
            {
                TotalRequested = sampleIds.Count,
                Successful = results.Count(r => r.Success),
                Failed = results.Count(r => !r.Success),
                Results = results
            };
        }

        // ========================================
        // MIGRATED QUERY BUILDERS - Using SampleAssay (was SamplePanel)
        // ========================================

        private IQueryable<Sample> BuildSampleBaseQuery(NCLimsContext ctx)
        {
            return ctx.Samples
                .AsNoTracking()
                .Include(s => s.Manifest)
                    .ThenInclude(m => m.ClientStateLicense)
                        .ThenInclude(csl => csl.Client)
                .Include(s => s.ItemCategory)
                // MIGRATED: SamplePanels → SampleAssays
                .Include(s => s.SampleAssays.Where(sa => sa.Active && !sa.Deleted))
                    .ThenInclude(sa => sa.Assay)
                .Include(s => s.SampleAssays.Where(sa => sa.Active && !sa.Deleted))
                    .ThenInclude(sa => sa.AssayRequests)
                .Include(s => s.SampleAssays.Where(sa => sa.Active && !sa.Deleted))
                    .ThenInclude(sa => sa.TestCategory)
                .Where(s => s.Manifest.LabId == _userDetailsJwtService.LabId && s.Active && !s.Deleted);
        }

        private IQueryable<Sample> BuildNonReportedSamplesQuery(NCLimsContext ctx)
        {
            // Non-reported: Samples that DON'T have any ReportFile records
            // MIGRATED from: .Where(s => !s.SamplePanels.Any(sp => sp.ReportHistories.Any()));
            return BuildSampleBaseQuery(ctx)
                .Where(s => !ctx.ReportFiles.Any(rf =>
                    rf.SampleId == s.Id &&
                    rf.Active && !rf.Deleted));
        }

        private IQueryable<Sample> BuildReportedSamplesQuery(NCLimsContext ctx, DateTime startDate, DateTime endDate)
        {
            // Reported: Samples that HAVE ReportFile records within the date range
            // MIGRATED from: .Where(s => s.SamplePanels.Any(sp => sp.ReportHistories.Any(rh =>
            //     rh.ReportFile.CreatedOn >= startDate && rh.ReportFile.CreatedOn <= endDate)))
            return BuildSampleBaseQuery(ctx)
                .Where(s => ctx.ReportFiles.Any(rf =>
                    rf.SampleId == s.Id &&
                    rf.Active && !rf.Deleted &&
                    rf.CreatedOn >= startDate &&
                    rf.CreatedOn <= endDate));
        }

        private (DateTime startDate, DateTime endDate) CalculateDateRange(string dateRange)
        {
            // Original logic from commented code
            var endDate = DateTime.Now;
            var startDate = dateRange switch
            {
                "7Days" => endDate.AddDays(-7),
                "30Days" => endDate.AddDays(-30),
                "90Days" => endDate.AddDays(-90),
                _ => endDate.AddDays(-30)
            };
            return (startDate, endDate);
        }

        private IQueryable<Sample> BuildArchiveSamplesQuery(NCLimsContext ctx)
        {
            var thirtyDaysAgo = DateTime.Now.AddDays(-30);

            // Archive: Old samples (received 30+ days ago) OR samples with old reports
            // MIGRATED from: .Where(s => s.ReceivedOn.HasValue && s.ReceivedOn < thirtyDaysAgo ||
            //     s.SamplePanels.Any(sp => sp.ReportHistories.Any(rh => rh.ReportFile.CreatedOn < thirtyDaysAgo)));
            return BuildSampleBaseQuery(ctx)
                .Where(s => (s.ReceivedOn.HasValue && s.ReceivedOn < thirtyDaysAgo) ||
                            ctx.ReportFiles.Any(rf =>
                                rf.SampleId == s.Id &&
                                rf.Active && !rf.Deleted &&
                                rf.CreatedOn < thirtyDaysAgo));
        }

        // ========================================
        // MIGRATED FILTER METHODS - Using SampleAssay (was SamplePanel)
        // ========================================

        private IQueryable<Sample> ApplyFilters(IQueryable<Sample> baseQuery, SampleQueueFilterRequest request)
        {
            baseQuery = ApplySearchFilter(baseQuery, request.SearchTerm);
            baseQuery = ApplyClientFilter(baseQuery, request.ClientId);
            baseQuery = ApplyAssayFilter(baseQuery, request.AssayIds);
            baseQuery = ApplyDateRangeFilter(baseQuery, request.DueDateFrom, request.DueDateTo);
            baseQuery = ApplyTestStatusFilter(baseQuery, request.TestStatuses);

            var dueDateFilter = request.DueDateFilter ?? MapSpecialFilterToDueDateFilter(request.SpecialFilter);
            baseQuery = ApplyDueDateFilter(baseQuery, dueDateFilter);

            return baseQuery;
        }

        private IQueryable<Sample> ApplySearchFilter(IQueryable<Sample> baseQuery, string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return baseQuery;

            // MIGRATED: sp.Panel → sa.Assay
            return baseQuery.Where(s =>
                s.LabSampleNr.ToString().Contains(searchTerm) ||
                (s.Manifest.MetrcManifestId != null && s.Manifest.MetrcManifestId.Contains(searchTerm)) ||
                (s.ItemBrand != null && s.ItemBrand.Contains(searchTerm)) ||
                s.Manifest.ClientStateLicense.Client.Name.Contains(searchTerm) ||
                s.SampleAssays.Any(sa => sa.Assay.Slug != null && sa.Assay.Slug.Contains(searchTerm)) ||
                s.SampleAssays.Any(sa => sa.Assay.Name != null && sa.Assay.Name.Contains(searchTerm))
            );
        }

        private IQueryable<Sample> ApplyClientFilter(IQueryable<Sample> baseQuery, string? clientId)
        {
            if (string.IsNullOrWhiteSpace(clientId) || clientId == FilterConstants.ALL_CLIENTS)
                return baseQuery;

            if (int.TryParse(clientId, out int clientIdInt))
            {
                return baseQuery.Where(s => s.Manifest.ClientStateLicense.ClientId == clientIdInt);
            }

            return baseQuery;
        }

        private IQueryable<Sample> ApplyAssayFilter(IQueryable<Sample> baseQuery, string[] assayIds)
        {
            if (assayIds == null || assayIds.Length == 0)
                return baseQuery;

            // MIGRATED: sp.Panel.Id → sa.AssayId
            return baseQuery.Where(s => s.SampleAssays.Any(sa =>
                sa.Active && !sa.Deleted &&
                assayIds.Contains(sa.AssayId.ToString())));
        }

        private IQueryable<Sample> ApplyDueDateFilter(IQueryable<Sample> baseQuery, string dueDateFilter)
        {
            if (string.IsNullOrWhiteSpace(dueDateFilter))
                return baseQuery;

            var today = DateTime.Today;

            // MIGRATED: SamplePanel.GoalDue → AssayRequest.GoalDue
            return dueDateFilter switch
            {
                "DueToday" => baseQuery.Where(s => s.SampleAssays.Any(sa => sa.Active && !sa.Deleted &&
                    sa.AssayRequests.Any(ar => ar.GoalDue.HasValue && ar.GoalDue.Value.Date == today))),
                "DueTomorrow" => baseQuery.Where(s => s.SampleAssays.Any(sa => sa.Active && !sa.Deleted &&
                    sa.AssayRequests.Any(ar => ar.GoalDue.HasValue && ar.GoalDue.Value.Date == today.AddDays(1)))),
                "DPMEarlyStart" => baseQuery.Where(s => s.EarlyStartDeferred),
                _ => baseQuery
            };
        }

        private static string MapSpecialFilterToDueDateFilter(string specialFilter)
        {
            if (string.IsNullOrWhiteSpace(specialFilter))
                return null;

            return specialFilter.ToLower() switch
            {
                "duetoday" => "DueToday",
                "duetomorrow" => "DueTomorrow",
                "dpmeearlystart" => "DPMEarlyStart",
                _ => null
            };
        }

        private static IQueryable<Sample> ApplyDateRangeFilter(IQueryable<Sample> baseQuery, DateTime? dateFrom, DateTime? dateTo)
        {
            if (dateFrom.HasValue || dateTo.HasValue)
            {
                return baseQuery.Where(s => s.NeededBy > DateTime.MinValue &&
                    (!dateFrom.HasValue || s.NeededBy.Date >= dateFrom.Value.Date) &&
                    (!dateTo.HasValue || s.NeededBy.Date <= dateTo.Value.Date));
            }
            return baseQuery;
        }

        private static IQueryable<Sample> ApplyTestStatusFilter(IQueryable<Sample> baseQuery, string[]? testStatuses)
        {
            if (testStatuses == null || testStatuses.Length == 0)
                return baseQuery;

            // Pre-compute which statuses are selected
            var statusSet = new HashSet<string>(testStatuses);
            var includeNotBatched = statusSet.Contains(TestStatusConstants.NOT_BATCHED);
            var includeInPrep = statusSet.Contains(TestStatusConstants.IN_PREP);
            var includeAwaitingAnalysis = statusSet.Contains(TestStatusConstants.AWAITING_ANALYSIS);
            var includeOnInstrument = statusSet.Contains(TestStatusConstants.ON_INSTRUMENT);
            var includeDataReview = statusSet.Contains(TestStatusConstants.DATA_REVIEW);
            var includeCompleted = statusSet.Contains(TestStatusConstants.COMPLETED);

            // Single WHERE clause with OR conditions for selected statuses
            return baseQuery.Where(s => s.SampleAssays.Any(sa =>
                sa.Active && !sa.Deleted && (
                    // Not Batched
                    (includeNotBatched &&
                        (!sa.AssayRequests.Any() || sa.AssayRequests.All(ar => ar.PrepBatchId == null))) ||

                    // In Prep
                    (includeInPrep &&
                        sa.AssayRequests.Any(ar => ar.PrepBatchId != null &&
                            ar.PrepBatch.PrepBatchState == PrepBatchState.InProcess)) ||

                    // Awaiting Analysis
                    (includeAwaitingAnalysis &&
                        sa.AssayRequests.Any(ar => ar.PrepBatchId != null &&
                            (ar.PrepBatch.PrepBatchState == PrepBatchState.ReadyForAnalysis ||
                             ar.PrepBatch.PrepBatchState == PrepBatchState.SentToAnalysis))) ||

                    // On Instrument
                    (includeOnInstrument &&
                        sa.AssayRequests.Any(ar => ar.PrepBatchId != null &&
                            ar.PrepBatch.AnalyticalBatchId != null &&
                            ar.PrepBatch.AnalyticalBatch.AnalyticalBatchState == AnalyticalBatchState.Acquiring)) ||

                    // Data Review
                    (includeDataReview &&
                        sa.AssayRequests.Any(ar => ar.PrepBatchId != null &&
                            ar.PrepBatch.AnalyticalBatchId != null &&
                            (ar.PrepBatch.AnalyticalBatch.AnalyticalBatchState == AnalyticalBatchState.Acquired ||
                             ar.PrepBatch.AnalyticalBatch.AnalyticalBatchState == AnalyticalBatchState.PrimaryApproved))) ||

                    // Completed
                    (includeCompleted && (
                        sa.PassFailComplete == PassFailComplete.Pass ||
                        sa.PassFailComplete == PassFailComplete.Fail ||
                        sa.PassFailComplete == PassFailComplete.Complete ||
                        sa.AssayRequests.Any(ar => ar.PrepBatchId != null &&
                            ar.PrepBatch.AnalyticalBatchId != null &&
                            ar.PrepBatch.AnalyticalBatch.AnalyticalBatchState == AnalyticalBatchState.SecondaryApproved)))
                )));
        }

        // ========================================
        // MIGRATED RESPONSE BUILDER - Using SampleAssay (was SamplePanel)
        // ========================================

        private async Task<SampleQueuePagedResponse> BuildPagedResponse(
            SampleQueueFilterRequest request,
            IQueryable<Sample> unfilteredQuery,
            IQueryable<Sample> filteredQuery)
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            // Get filtered count for paging
            var filteredTotal = await filteredQuery.CountAsync();

            // Get paged data from filtered query
            var pagedSamples = await filteredQuery
                .OrderByDescending(s => s.NeededBy)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            // Map to response model
            var sampleRsList = pagedSamples.Select(s => MapSampleToQueueRs(s)).ToList();

            // Calculate status counts from UNFILTERED query for summary badges
            // These show the overall status distribution regardless of current filters
            var totalInProgress = await unfilteredQuery.CountAsync(s =>
                s.SampleAssays.Any(sa => sa.Active && !sa.Deleted &&
                    sa.PassFailComplete != PassFailComplete.Pass &&
                    sa.PassFailComplete != PassFailComplete.Fail &&
                    sa.PassFailComplete != PassFailComplete.Complete));

            var totalFailed = await unfilteredQuery.CountAsync(s =>
                s.SampleAssays.Any(sa => sa.Active && !sa.Deleted &&
                    sa.PassFailComplete == PassFailComplete.Fail));

            var totalPassed = await unfilteredQuery.CountAsync(s =>
                s.SampleAssays.Any(sa => sa.Active && !sa.Deleted &&
                    sa.PassFailComplete == PassFailComplete.Pass));

            var totalDueToday = await unfilteredQuery.CountAsync(s =>
                s.SampleAssays.Any(sa => sa.Active && !sa.Deleted &&
                    sa.AssayRequests.Any(ar => ar.GoalDue.HasValue && ar.GoalDue.Value.Date == today)));

            var totalDueTomorrow = await unfilteredQuery.CountAsync(s =>
                s.SampleAssays.Any(sa => sa.Active && !sa.Deleted &&
                    sa.AssayRequests.Any(ar => ar.GoalDue.HasValue && ar.GoalDue.Value.Date == tomorrow)));

            var totalDPMEarlyStart = await unfilteredQuery.CountAsync(s => s.EarlyStartDeferred);

            var totalUnfiltered = await unfilteredQuery.CountAsync();

            return new SampleQueuePagedResponse
            {
                Samples = sampleRsList,
                TotalSamples = totalUnfiltered,       // Total in this queue (unfiltered)
                FilteredTotal = filteredTotal,         // Total matching current filters
                TotalInProgress = totalInProgress,
                TotalFailed = totalFailed,
                TotalPassed = totalPassed,
                TotalReadyToReport = totalPassed,
                TotalRecentlyReported = 0,
                TotalDueToday = totalDueToday,
                TotalDueTomorrow = totalDueTomorrow,
                TotalDPMEarlyStart = totalDPMEarlyStart,
                TotalNotBatched = 0,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalPages = (int)Math.Ceiling(filteredTotal / (double)request.PageSize)
            };
        }

        private SampleQueueRs MapSampleToQueueRs(Sample sample)
        {
            // Get the earliest due date from AssayRequests (MIGRATED from SamplePanel.GoalDue)
            var earliestDue = sample.SampleAssays
                .Where(sa => sa.Active && !sa.Deleted)
                .SelectMany(sa => sa.AssayRequests)
                .Where(ar => ar.GoalDue.HasValue)
                .OrderBy(ar => ar.GoalDue)
                .Select(ar => ar.GoalDue)
                .FirstOrDefault();

            var dueDateTime = earliestDue ?? sample.NeededBy;

            return new SampleQueueRs
            {
                SampleId = sample.Id,
                SampleId_Display = sample.LabSampleNr.ToString(),
                ManifestNumber = sample.Manifest?.MetrcManifestId ?? "",
                Product = sample.ItemBrand ?? sample.ItemCategory?.Name ?? "",
                Client = sample.Manifest?.ClientStateLicense?.Client?.Name ?? "",
                TestCategory = sample.SampleAssays.FirstOrDefault(sa => sa.Active && !sa.Deleted)?.TestCategory?.Name ?? "",
                MetrcTag = sample.MetrcPackageNr ?? "", // MIGRATED: MetrcTag → MetrcPackageNr
                CcOrderVerified = false, // TODO: Would need CC integration
                Assays = sample.SampleAssays
                    .Where(sa => sa.Active && !sa.Deleted)
                    .Select(sa => MapSampleAssayToAssayBadgeRs(sa))
                    .ToList(),
                DueDateTime = dueDateTime.ToString("o"),
                DueDateFormatted = dueDateTime.ToString("MM/dd/yyyy"),
                DueTimeFormatted = dueDateTime.ToString("hh:mm tt"),
                HasFailedTests = sample.SampleAssays.Any(sa =>
                    sa.Active && !sa.Deleted &&
                    sa.PassFailComplete == PassFailComplete.Fail),
                GrossWeight = sample.GrossWeightG.HasValue ? (decimal?)sample.GrossWeightG.Value : null, // MIGRATED: GrossWeight → GrossWeightG
                GrossWeightUnit = sample.GrossWeightUnit?.ToString()
            };
        }

        private AssayBadgeRs MapSampleAssayToAssayBadgeRs(SampleAssay sampleAssay)
        {
            var status = sampleAssay.PassFailComplete switch
            {
                PassFailComplete.Pass => "PASS",
                PassFailComplete.Fail => "FAIL",
                PassFailComplete.Complete => "COMPLETE",
                _ => "PENDING"
            };

            // default(PassFailComplete) = 0 is not a defined enum value = "not yet determined"
            var isNotYetDetermined = sampleAssay.PassFailComplete != PassFailComplete.Pass &&
                                     sampleAssay.PassFailComplete != PassFailComplete.Fail &&
                                     sampleAssay.PassFailComplete != PassFailComplete.Complete;

            return new AssayBadgeRs
            {
                Code = sampleAssay.Assay?.Slug ?? "",
                Name = sampleAssay.Assay?.Name ?? "",
                Status = status,
                IsCompleted = sampleAssay.PassFailComplete == PassFailComplete.Pass ||
                              sampleAssay.PassFailComplete == PassFailComplete.Complete,
                IsFailed = sampleAssay.PassFailComplete == PassFailComplete.Fail,
                IsInProgress = isNotYetDetermined && sampleAssay.AssayRequests.Any(),
                IsNotStarted = isNotYetDetermined && !sampleAssay.AssayRequests.Any(),
                AssayType = GetAssayTypeFromSlug(sampleAssay.Assay?.Slug)
            };
        }

        private int GetAssayTypeFromSlug(string slug)
        {
            if (string.IsNullOrEmpty(slug))
                return 0;

            // Map slug to AssayTypes enum value
            return slug.ToLower() switch
            {
                "pot" or "potf" or "potp" or "potency" or "cannabinoid" => 1, // Cannabinoid
                "fm" or "foreign-matter" or "foreignmatter" => 2, // ForeignMatter
                "hm" or "heavy-metals" or "heavymetals" => 3, // HeavyMetals
                "micro" or "microbial" or "microbials" => 4, // Microbial
                "mc" or "moisture" or "moisturecontent" => 5, // MoistureContent
                "myco" or "mycotoxins" => 6, // Mycotoxins
                "pest" or "pesticides" or "pest_myco" => 7, // Pesticides
                "wa" or "water-activity" or "wateractivity" => 8, // WaterActivity
                "rs" or "rsa" or "residual-solvents" or "residualsolvents" => 9, // ResidualSolvents
                "terp" or "terps" or "terpenes" => 10, // Terpenes
                _ => 0 // Composite/Unknown
            };
        }

        #region PDF Generation

        /// <summary>
        /// Generates a Certificate of Analysis PDF from sample analyte results using the template-based CoAReporter.
        /// The CoAReporter uses pre-designed PDF templates and produces professional CoA documents.
        /// </summary>
        private async Task<byte[]> GeneratePdfContent(int sampleId, List<int> assayIds, NCLimsContext ctx)
        {
            // Get sample info with all necessary includes for the report
            var labId = _userDetailsJwtService.LabId.Value;
            var sample = await ctx.Samples
                .AsNoTracking()
                .Include(s => s.Manifest)
                    .ThenInclude(m => m.ClientStateLicense)
                        .ThenInclude(csl => csl.Client)
                .Include(s => s.Lab)
                    .ThenInclude(l => l.State)
                .Include(s => s.ItemCategory)
                    .ThenInclude(ic => ic.ItemType)
                .Include(s => s.SampleAssays)
                    .ThenInclude(sa => sa.Assay)
                .Include(s => s.SampleAssays)
                    .ThenInclude(sa => sa.SampleAnalyteReportableResults)
                        .ThenInclude(sarr => sarr.Analyte)
                            .ThenInclude(a => a.AnalyteCoAFormats)
                .FirstOrDefaultAsync(s => s.Id == sampleId && s.Manifest.LabId == labId);

            if (sample == null)
                return Array.Empty<byte>();

            // Get assays to report on
            var assaysToReport = sample.SampleAssays
                .Where(sa => assayIds.Contains(sa.AssayId) && sa.Active && !sa.Deleted)
                .OrderBy(sa => sa.Assay?.Name)
                .ToList();

            if (!assaysToReport.Any())
                return Array.Empty<byte>();

            // Create sample report graph for the CoA reporter
            var labName = sample.Lab?.Name ?? "Lab";
            var stateAbbrev = sample.Lab?.State?.Abbreviation ?? "OH";
            var stateLimitName = sample.Lab?.State?.RegulationName ?? "Action Limit";

            var sampleGraph = new NCLims.Business.Reporters.Coa.SampleReportGraph(
                sample,
                labName,
                stateAbbrev,
                stateLimitName);

            try
            {
                // Use the template-based CoA reporter to generate the PDF (state-specific)
                var coaReporter = NCLims.Business.Reporters.Coa.CoAReporter.Create(stateAbbrev);

                // Load PDF template from NCLims.App embedded resources
                // Resource names use default convention: AssemblyName.FolderPath.FileName (spaces become underscores)
                var templateResourceName = stateAbbrev?.ToUpperInvariant() switch
                {
                    "MI" => "NCLims.App.Resources.NCTL Michigan CoA Template - PJLA.pdf",
                    "OH" => "NCLims.App.Resources.NCTL Ohio CoA Template - PJLA.pdf",
                    _ => "NCLims.App.Resources.NCTL Ohio CoA Template - PJLA.pdf"
                };

                // Get PDF template from entry assembly (NCLims.App) - same approach as LIMS5000
                var entryAssembly = System.Reflection.Assembly.GetEntryAssembly();
                Stream? templateStream = entryAssembly?.GetManifestResourceStream(templateResourceName);

                if (templateStream != null)
                {
                    using (templateStream)
                    {
                        // Copy stream to byte array first, then create MemoryStream
                        // This ensures the full content is read and avoids potential stream position issues
                        using var memoryStream = new MemoryStream();
                        templateStream.CopyTo(memoryStream);
                        memoryStream.Position = 0; // Reset position to beginning for reading

                        var pdfBytes = coaReporter.ProcessCoA(sampleGraph, memoryStream, assaysToReport);
                        return pdfBytes;
                    }
                }

                // Fallback: generate without template (will have white background)
                // This means the template was not found - throw error to help debug
                var entryAsmName = entryAssembly?.GetName().Name ?? "null";
                var resourceNames = entryAssembly != null
                    ? string.Join(", ", entryAssembly.GetManifestResourceNames().Where(r => r.Contains("pdf")))
                    : "N/A";
                throw new InvalidOperationException(
                    $"PDF template not found: {templateResourceName}. " +
                    $"Entry assembly: {entryAsmName}. " +
                    $"PDF resources in assembly: [{resourceNames}]");
            }
            catch (Exception ex)
            {
                // Log the actual error for debugging
                throw new InvalidOperationException(
                    $"PDF generation failed for sample {sampleId}, state {stateAbbrev}. " +
                    $"Assays: {string.Join(", ", assaysToReport.Select(a => a.Assay?.Name ?? "null"))}. " +
                    $"Error: {ex.Message}", ex);
            }
        }

        #endregion

        #region CSV Generation

        /// <summary>
        /// Generates CSV content from sample analyte results for the given sample and assay IDs
        /// </summary>
        private async Task<string> GenerateCsvContent(int sampleId, List<int> assayIds, NCLimsContext ctx)
        {
            // Get sample info
            var labId = _userDetailsJwtService.LabId.Value;
            var sample = await ctx.Samples
                .AsNoTracking()
                .Include(s => s.Manifest)
                    .ThenInclude(m => m.ClientStateLicense)
                        .ThenInclude(csl => csl.Client)
                .FirstOrDefaultAsync(s => s.Id == sampleId && s.Manifest.LabId == labId);

            if (sample == null)
                return string.Empty;

            // Get all analyte results for the selected assays
            var results = await ctx.SampleAssays
                .AsNoTracking()
                .Include(sa => sa.Assay)
                .Include(sa => sa.SampleAnalyteReportableResults)
                    .ThenInclude(sarr => sarr.Analyte)
                .Where(sa => sa.SampleId == sampleId &&
                             assayIds.Contains(sa.AssayId) &&
                             sa.Active && !sa.Deleted)
                .SelectMany(sa => sa.SampleAnalyteReportableResults.Select(sarr => new
                {
                    AssayName = sa.Assay.Name,
                    AssaySlug = sa.Assay.Slug,
                    AnalyteName = sarr.Analyte.Name,
                    sarr.AverageResult,
                    sarr.ReportPercent,
                    sarr.PercentScaling,
                    sarr.ActionLimit,
                    sarr.LLoq,
                    sarr.Failed,
                    sarr.BelowLLoq,
                    sarr.DisplayOrder
                }))
                .OrderBy(r => r.AssayName)
                .ThenBy(r => r.DisplayOrder)
                .ThenBy(r => r.AnalyteName)
                .ToListAsync();

            var sb = new StringBuilder();

            // CSV Header - Metrc compatible format
            sb.AppendLine("ReportDate,MetrcTag,Assay,Analyte,Result,Unit,Limit,PassFail,Note");

            var reportDate = DateTime.Now.ToString("yyyy-MM-dd");
            var metrcTag = sample.MetrcPackageNr ?? "";

            foreach (var result in results)
            {
                var resultValue = result.AverageResult.HasValue
                    ? (result.ReportPercent && result.PercentScaling.HasValue
                        ? (result.AverageResult.Value / result.PercentScaling.Value).ToString("F4")
                        : result.AverageResult.Value.ToString("F4"))
                    : (result.BelowLLoq == true ? "<LOQ" : "ND");

                var unit = result.ReportPercent ? "%" : "mg/g";
                var limit = result.ActionLimit.HasValue ? result.ActionLimit.Value.ToString("F4") : "";
                var passFail = result.Failed.HasValue
                    ? (result.Failed.Value ? "FAIL" : "PASS")
                    : "PENDING";
                var note = result.BelowLLoq == true ? "Below LOQ" : "";

                // Escape CSV fields
                var assayName = EscapeCsvField(result.AssayName);
                var analyteName = EscapeCsvField(result.AnalyteName);

                sb.AppendLine($"{reportDate},{metrcTag},{assayName},{analyteName},{resultValue},{unit},{limit},{passFail},{note}");
            }

            return sb.ToString();
        }

        /// <summary>
        /// Escapes a CSV field value (handles commas, quotes, newlines)
        /// </summary>
        private string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
                return "";

            if (field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r'))
            {
                return $"\"{field.Replace("\"", "\"\"")}\"";
            }

            return field;
        }

        #endregion
    }
}