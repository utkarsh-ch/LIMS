using Ardalis.GuardClauses;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using NCLims.Business;
using NCLims.Business.FileStorage;
using NCLims.Data;
using NCLims.Models;
using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Serilog;

namespace NCLims.MetrcApi
{
    public interface IMetrcApiServiceV2
    {
        Task<MetricResponseV2<string>> RecordLabTest(int sampleId, int labId, bool includeCoaFile = false);
        Task GetPackageLabResults();
        Task<MetricResponseV2<string>> ProcessTransferData(int labId);
        Task<List<TransferMetrc>> GetTransfers();
        Task<MetricResponseV2<string>> RefreshManifest(int deliveryId);
        Task<MetricResponseV2<List<TransporterDetail>>> GetTransporterDetails(int deliveryId);
    }
    public class MetrcApiServiceV2 : IMetrcApiServiceV2
    {
        [NotNull] private readonly INCLimsContextFactory _ctxFactory;
        [NotNull] private readonly IFileStorageService _fileStorageService;
        [NotNull] private readonly IHostingEnvironment _hostingEnvironment;
        [NotNull] private readonly IUserDetailService _userDetailService;
        [NotNull] private ApiSettings _appSettings;
        [NotNull] private readonly HttpClient _httpClient;
        [NotNull] private readonly JsonSerializerOptions _jsonSerializerOptions;

        public MetrcApiServiceV2(HttpClient httpClient, JsonSerializerOptions jsonSerializerOptions, INCLimsContextFactory ctxFactory, IFileStorageService fileStorageService, IHostingEnvironment hostingEnvironment, IUserDetailService userDetailService)
        {
            _httpClient = httpClient;
            _jsonSerializerOptions = jsonSerializerOptions;
            _ctxFactory = ctxFactory;
            _fileStorageService = fileStorageService;
            _hostingEnvironment = hostingEnvironment;
            _userDetailService = userDetailService;
            _appSettings = PopulateAppSettings();
        }

        public async Task<MetricResponseV2<string>> RecordLabTest(int sampleId, int labId, bool includeCoaFile = false)
        {
            try
            {
                var labtest = await GetLabTest(sampleId, includeCoaFile);
                if (labtest is null)
                    throw new NullReferenceException($"Lab result returned null");

                var license = await GetLicense(sampleId);
                if (string.IsNullOrEmpty(license))
                    throw new NullReferenceException($"Lab license returned null");

                var uriSuffix = $@"labtests/{_appSettings.UriVersion}/record?";
                var queryString = "licenseNumber=[LicenseKey]";

                var json = $@"[{JsonConvert.SerializeObject(labtest)}]";

                var metricRequestModel = SetupMetricRequestModel(HttpMethod.Post, uriSuffix, queryString, license, json);


                var response = await SendRequest(metricRequestModel);

                var metricResponse = await ProcessResponse<string>(response);

                return metricResponse;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        // Need to update this method
        public async Task GetPackageLabResults()
        {
            var uriSuffix = $@"labtests/{_appSettings.UriVersion}/results";
            var queryString = $@"?packageId=21&licenseNumber=405R-X0001";

            var metricRequestModel = SetupMetricRequestModel(HttpMethod.Get, uriSuffix, queryString, "");

            try
            {
                var response = await SendRequest(metricRequestModel);

                var metricResponse = await ProcessResponse<string>(response);

                var results = JsonConvert.DeserializeObject<List<LabResult>>(metricResponse.Data);
                //return metricResponse.Client;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private async Task<MetricResponseV2<List<Transfer>>> GetIncomingTransfers(string license, string startDate, string endDate)
        {
            var uriSuffix = $@"transfers/{_appSettings.UriVersion}/incoming?";
            var queryString = $@"licenseNumber=[LicenseKey]&lastModifiedStart={startDate}&lastModifiedEnd={endDate}";

            var metricRequestModel = SetupMetricRequestModel(HttpMethod.Get, uriSuffix, queryString, license);

            try
            {
                var response = await SendRequest(metricRequestModel);

                var metricResponse = await ProcessResponse<List<Transfer>>(response);

                return metricResponse;
            }
            catch (Exception ex)
            {
                Log.Logger.Warning("GetIncomingTransfers - throw", ex);
                throw;
            }
        }

        private async Task<MetricResponseV2<List<RequiredLabTestBatch>>> GetRequiredLabTestBatches(int packageId)
        {
            var uriSuffix = $@"transfers/{_appSettings.UriVersion}/delivery/package/{packageId}/requiredlabtestbatches";

            var metricRequestModel = SetupMetricRequestModel(HttpMethod.Get, uriSuffix);

            try
            {
                var response = await SendRequest(metricRequestModel);

                var metricResponse = await ProcessResponse<List<RequiredLabTestBatch>>(response);

                return metricResponse;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private async Task<MetricResponseV2<List<Package>>> GetTransferPackages(int transferId)
        {
            var uriSuffix = $@"transfers/{_appSettings.UriVersion}/delivery/{transferId}/packages";

            var metricRequestModel = SetupMetricRequestModel(HttpMethod.Get, uriSuffix);

            try
            {
                var response = await SendRequest(metricRequestModel);

                var metricResponse = await ProcessResponse<List<Package>>(response);

                return metricResponse;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private async Task<MetricResponseV2<PackageDetail>> GetPackageDetail(int packageId)
        {
            var uriSuffix = $@"packages/{_appSettings.UriVersion}/{packageId}";

            var metricRequestModel = SetupMetricRequestModel(HttpMethod.Get, uriSuffix);

            try
            {
                var response = await SendRequest(metricRequestModel);

                var metricResponse = await ProcessResponse<PackageDetail>(response, isDirectResult: true);

                return metricResponse;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<MetricResponseV2<string>> ProcessTransferData(int labId)
        {
            try
            {
                var metrcResponse = new MetricResponseV2<string>() { Success = true };
                await using var ctx = _ctxFactory.Create;

                var lablicenses = await ctx.LabLicenses.Where(x => x.LabId == labId).ToListAsync();

                var transfersCount = 0;

                foreach (var labLicense in lablicenses)
                {
                    var license = GetLabLicense(labLicense);

                    var todayDate = DateTime.Today.AddDays(-1);
                    var startDate = (labLicense.LastFetchDateMetrc == null ? todayDate : labLicense.LastFetchDateMetrc.Value);
                    var endDate = todayDate.AddDays(1);

                    int Days = (endDate.Date - startDate.Date).Days + 1;

                    for (var i = 0; i < Days; i++)
                    {
                        var startDateString = $"{startDate.AddDays(i).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}T00:00:00Z";
                        var endDateString = $"{startDate.AddDays(i).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}T24:00:00Z";

                        Log.Logger.Warning($"GetIncomingTransfers - {startDateString} - {endDateString}");

                        var metrcTransferResponse = await GetIncomingTransfers(license, startDateString, endDateString);
                        Log.Logger.Warning(metrcTransferResponse.Data is null
                            ? "Start GetIncomingTransfers - metrcTransferResponse is null"
                            : $"Start GetIncomingTransfers - metrcTransferResponse {metrcTransferResponse.Data} {metrcTransferResponse.Data.Count}");

                        if (!metrcTransferResponse.Success || metrcTransferResponse.Data == null)
                        {
                            metrcResponse.Success = metrcTransferResponse.Success;
                            metrcResponse.Errors = metrcTransferResponse.Errors;

                            Log.Logger.Warning("GTI - Failed or No Content");
                            return metrcResponse;
                        }

                        Log.Logger.Warning("GTI - Success");
                        var pendingTransfers = metrcTransferResponse.Data.Where(m => m.ReceivedDateTime == null && !m.IsVoided).ToList();

                        foreach (var transfer in pendingTransfers)
                        {
                            var existingTransferMetrc = await ctx.TransferMetrc
                                .Include(t => t.TransferPackages)
                                .ThenInclude(t => t.RequiredLabTestBatches)
                                .SingleOrDefaultAsync(x => x.TransferId == transfer.Id);
                            var isManifestAlreadyReceived = await ctx.Manifests
                                .AnyAsync(m =>
                                    m.LabId == labId
                                    && m.MetrcManifestId == transfer.ManifestNumber);

                            if (existingTransferMetrc != null && existingTransferMetrc.Status == TransferMetrcStatusEnum.Received) continue;

                            Sleep(500);

                            var transporterDetails = await GetTransporterDetails(transfer.DeliveryId);

                            var metrcPackageResponse = await GetTransferPackages(transfer.DeliveryId);

                            if (!metrcPackageResponse.Success)
                            {
                                metrcResponse.Success = metrcPackageResponse.Success;
                                metrcResponse.Errors = metrcPackageResponse.Errors;
                                return metrcResponse;
                            }

                            if (metrcPackageResponse.Data == null) continue;


                            var transferMetrc = new TransferMetrc();

                            if (isManifestAlreadyReceived) transferMetrc.Status = TransferMetrcStatusEnum.Received;

                            var tests = new List<RequiredLabTestBatch>();
                            var packagesDetails = new List<PackageDetail>();

                            foreach (var package in metrcPackageResponse.Data)
                            {
                                Sleep(500);
                                var metrcPackageLabTestResponse = await GetRequiredLabTestBatches(package.PackageId);

                                if (!metrcPackageLabTestResponse.Success)
                                {
                                    metrcResponse.Success = metrcPackageResponse.Success;
                                    metrcResponse.Errors = metrcPackageResponse.Errors;
                                    return metrcResponse;
                                }

                                if (metrcPackageLabTestResponse.Data == null) continue;

                                tests.AddRange(metrcPackageLabTestResponse.Data);

                                Sleep(500);

                                var packageDetailResponse = await GetPackageDetail(package.PackageId);

                                if (packageDetailResponse.Success && packageDetailResponse.Data != null)
                                {
                                    packagesDetails.Add(packageDetailResponse.Data);
                                }
                            }

                            if (existingTransferMetrc == null)
                            {
                                transferMetrc = transferMetrc.Map(transfer, metrcPackageResponse.Data, tests, labId, packagesDetails, transporterDetails.Data);

                                ctx.TransferMetrc.Add(transferMetrc);
                                transfersCount++;
                            }
                            else
                            {
                                var packagesId = metrcPackageResponse.Data.Select(p => p.PackageId).ToList();
                                var packagesToDelete = existingTransferMetrc.TransferPackages.Where(p => !packagesId.Contains(p.PackageId)).ToList();

                                transferMetrc = existingTransferMetrc.Map(transfer, metrcPackageResponse.Data, tests, labId, packagesDetails, transporterDetails.Data);

                                ctx.TransferMetrc.Update(transferMetrc);

                                foreach (var test in packagesToDelete.SelectMany(package => package.RequiredLabTestBatches))
                                    ctx.Remove(test);

                                var packageTestsToDelete = packagesToDelete.SelectMany(package => package.RequiredLabTestBatches);
                                foreach (var test in packageTestsToDelete)
                                    ctx.Remove(test);

                                ctx.TransferPackagesMetrc.RemoveRange(packagesToDelete);
                            }
                        }

                        lablicenses.ForEach(l => l.LastFetchDateMetrc = DateTime.Now);

                        await ctx.SaveChangesAsync();
                    }
                }

                metrcResponse.RecordsCount = transfersCount;

                return metrcResponse;
            }
            catch (Exception ex)
            {
                Log.Logger.Warning($"GIT - {ex.Message}");
                throw;
            }
        }
        public async Task<MetricResponseV2<string>> RefreshManifest(int transferMetrcId)
        {
            await using var ctx = _ctxFactory.Create;

            var existingTransferMetrc = ctx.TransferMetrc.Include(tm => tm.TransferPackages).ThenInclude(tm => tm.RequiredLabTestBatches).Where(tm => tm.Id == transferMetrcId).Single();

            var metrcResponse = new MetricResponseV2<string>() { Success = true };

            var metrcPackageResponse = await GetTransferPackages(existingTransferMetrc.DeliveryId);

            if (!metrcPackageResponse.Success)
            {
                metrcResponse.Success = metrcPackageResponse.Success;
                metrcResponse.Errors = metrcPackageResponse.Errors;
                return metrcResponse;
            }

            var transferMetrc = new TransferMetrc();

            var tests = new List<RequiredLabTestBatch>();

            foreach (var package in metrcPackageResponse.Data)
            {
                Sleep(500);
                var metrcPackageLabTestResponse = await GetRequiredLabTestBatches(package.PackageId);

                if (!metrcPackageLabTestResponse.Success)
                {
                    metrcResponse.Success = metrcPackageResponse.Success;
                    metrcResponse.Errors = metrcPackageResponse.Errors;
                    return metrcResponse;
                }

                if (metrcPackageLabTestResponse.Data == null) continue;

                tests.AddRange(metrcPackageLabTestResponse.Data);
            }

            var packagesId = metrcPackageResponse.Data.Select(p => p.PackageId).ToList();
            var packagesToDelete = existingTransferMetrc.TransferPackages.Where(p => !packagesId.Contains(p.PackageId)).ToList();

            transferMetrc = existingTransferMetrc.Map(metrcPackageResponse.Data, tests, existingTransferMetrc.LabId);

            ctx.TransferMetrc.Update(transferMetrc);

            foreach (var test in packagesToDelete.SelectMany(package => package.RequiredLabTestBatches))
                ctx.Remove(test);

            var packageTestsToDelete = packagesToDelete.SelectMany(package => package.RequiredLabTestBatches);
            foreach (var test in packageTestsToDelete)
                ctx.Remove(test);

            ctx.TransferPackagesMetrc.RemoveRange(packagesToDelete);

            await ctx.SaveChangesAsync();

            return metrcResponse;
        }
        public async Task<MetricResponseV2<List<TransporterDetail>>> GetTransporterDetails(int deliveryId)
        {
            var uriSuffix = $"transfers/{_appSettings.UriVersion}/deliveries/{deliveryId}/transporters/details";

            var metricRequestModel = SetupMetricRequestModel(HttpMethod.Get, uriSuffix);

            try
            {
                var response = await SendRequest(metricRequestModel);

                var metricResponse = await ProcessResponse<List<TransporterDetail>>(response);

                return metricResponse; 
            }
            catch (Exception ex)
            {
                Log.Logger.Error($"Error fetching transporter details for deliveryId {deliveryId}: {ex.Message}");
                throw;
            }
        }
        public async Task<List<TransferMetrc>> GetTransfers()
        {
            await using var ctx = _ctxFactory.Create;

            var transfers = await ctx.TransferMetrc.Where(t => t.Status == TransferMetrcStatusEnum.InTransit).ToListAsync();

            return transfers;
        }
        private async Task<HttpResponseMessage> SendRequest(MetricRequest metricRequestModel)
        {
            try
            {
                var request = SignRequest(metricRequestModel);
                var cancellationToken = new CancellationToken();
                var response = await _httpClient.SendAsync(request, cancellationToken);

                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        protected HttpRequestMessage SignRequest(MetricRequest metricRequestModel)
        {
            var requestMessage = BuildRequestMessage(metricRequestModel);

            var authenticationString = $"{metricRequestModel.VendorKey}:{metricRequestModel.Userkey}";
            var base64EncodedAuthenticationString = Convert.ToBase64String(ASCIIEncoding.ASCII.GetBytes(authenticationString));

            requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Basic", base64EncodedAuthenticationString);

            requestMessage.Content = metricRequestModel.Content;
            return requestMessage;
        }

        protected async Task<MetricResponseV2<T>> ProcessResponse<T>(HttpResponseMessage response, bool isDirectResult = false)
        {
            Guard.Against.Null(response, nameof(response));

            var content = Convert.ToString(await response.Content.ReadAsStringAsync());

            var metricResponse = new MetricResponseV2<T>();
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                var errorResponse = new List<MetricErrorResponse>() { };
                errorResponse.Add(new MetricErrorResponse() { Message = "Api Not found" });
                metricResponse.Errors = errorResponse;
                metricResponse.Success = false;
            }
            else if (response.StatusCode == HttpStatusCode.OK)
            {
                if (isDirectResult) metricResponse.Data = JsonConvert.DeserializeObject<T>(content);
                else metricResponse = JsonConvert.DeserializeObject<MetricResponseV2<T>>(content);

                metricResponse.Success = true;
            }
            else if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                var errorResponse = new List<MetricErrorResponse>() { };
                errorResponse.Add(new MetricErrorResponse() { Message = "UnAuthorized" });
                metricResponse.Errors = errorResponse;
                metricResponse.Success = false;
            }
            else
            {
                metricResponse.Success = false;
                metricResponse.Errors = new List<MetricErrorResponse>();
                try
                {
                    var error = JsonConvert.DeserializeObject<MetricErrorResponse>(content);
                    if (error != null)
                        metricResponse.Errors.Add(error);
                }
                catch
                {
                    var errors = JsonConvert.DeserializeObject<List<MetricErrorResponse>>(content);
                    if (errors != null)
                        metricResponse.Errors = errors;
                }
            }
            return metricResponse;
        }

        protected HttpRequestMessage BuildRequestMessage(MetricRequest metricRequestModel)
        {
            return new HttpRequestMessage(
            metricRequestModel.HttpMethod,
            @$"{metricRequestModel.UriBaseAddress}/{metricRequestModel.UriSuffix}{metricRequestModel.QueryString}");
        }

        protected MetricRequest SetupMetricRequestModel(HttpMethod method, string uriSuffix, string queryString = "", string licenseKey = "", string json = "")
        {
            using var ctx = _ctxFactory.Create;

            if (_userDetailService?.User is null) throw new NullReferenceException($"{nameof(ApplicationUser)} is not defined");

            var vendorKey = _userDetailService.Lab.MetrcVendorKey;
            var userKey = _userDetailService.User.MetrcUserKey;
            Guard.Against.Default(vendorKey, nameof(vendorKey));
            Guard.Against.Default(userKey, nameof(userKey));

            return new MetricRequest() { HttpMethod = method, UriSuffix = uriSuffix, QueryString = queryString.Replace("[LicenseKey]", licenseKey), UriBaseAddress = _appSettings.UriBaseAddress, UriVersion = _appSettings.UriVersion, Userkey = userKey, VendorKey = vendorKey, LicenseKey = licenseKey, Content = !string.IsNullOrEmpty(json) ? new StringContent(json, Encoding.UTF8, "application/json") : null };
        }

        protected async Task<LabTest?> GetLabTest(int sampleId, bool includeCoaFile)
        {
            var fileName = "";
            var base64CoaFile = "";

            await using var ctx = _ctxFactory.Create;

            var csvReportFile = await ctx.ReportFiles.AsNoTracking()
                .Include(m => m.FileStorage)
                .Where(r => r.SampleId == sampleId && r.ReportType == ReportType.MetrcCsv).OrderByDescending(x => x.CreatedOn)
                .FirstOrDefaultAsync();
            var pdfReportFile = await ctx.ReportFiles.AsNoTracking()
                .Include(m => m.FileStorage)
                .Where(r => r.SampleId == sampleId && r.ReportType == ReportType.CoA).OrderByDescending(x => x.CreatedOn)
                .FirstOrDefaultAsync();

            if (includeCoaFile && pdfReportFile?.FileStorage != null)
            {
                var coaPdfFile = _fileStorageService.GetFile(pdfReportFile.FileStorage);
                fileName = pdfReportFile.FileName;
                base64CoaFile = Convert.ToBase64String(coaPdfFile);
            }

            if (csvReportFile?.FileStorage != null)
            {
                var csvBytes = _fileStorageService.GetFile(csvReportFile.FileStorage);
                var csvString = RawDataFile.Decompress(csvBytes);
                return InterpretResult(csvString, fileName, base64CoaFile);
            }

            return null;
        }

        protected LabTest InterpretResult(string csvString, string coaFileName, string base64CoaFile)
        {
            var labTestRecord = new LabTest() { DocumentFileName = coaFileName, DocumentFileBase64 = base64CoaFile };
            var results = csvString.Split(new string[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < results.Length; i++)
            {

                var labResult = new LabTestResult();
                var resultData = Regex.Split(results[i].Trim(), "[,]{1}(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");
                if (resultData.Length > 0)
                {
                    if (i == 0)
                    {
                        labTestRecord.ResultDate = resultData[0];
                        labTestRecord.Label = resultData[1];
                    }
                    labResult.LabTestTypeName = resultData[2].Replace("\"", "").Replace("\\", "").Trim();
                    labResult.Quantity = float.Parse(resultData[3]);
                    labResult.Passed = Convert.ToBoolean(resultData[4]);
                    labResult.Notes = resultData[5].Replace("Csv", "Metrc Api");
                }
                labTestRecord.Results.Add(labResult);
            }

            return labTestRecord;
        }

        protected async Task<string> GetLicense(int sampleId)
        {
            await using var ctx = _ctxFactory.Create;

            var sample = await ctx.Samples.AsNoTracking()
                .Include(s => s.Manifest.ClientStateLicense.ClientLicenseType)
                .SingleOrDefaultAsync(s => s.Id == sampleId);

            if (sample is null)
                throw new NullReferenceException($"Sample returned null");

            var clientLicenseType = sample.Manifest.ClientStateLicense.ClientLicenseType;

            if (clientLicenseType is null)
                throw new NullReferenceException($"ClientLicenseType returned null");

            var labLicense = await ctx.LabLicenses.FirstOrDefaultAsync(l => l.LabId == sample.LabId && l.ClientLicenseCategoryId == clientLicenseType.ClientLicenseCategoryId && l.StateId == clientLicenseType.StateId);

            return GetLabLicense(labLicense);
        }

        private string GetLabLicense(LabLicense labLicense)
        {
            return ((_hostingEnvironment.IsProduction() || _hostingEnvironment.EnvironmentName.ToLower() == "qa" || _hostingEnvironment.EnvironmentName.ToLower() == "staging" || _hostingEnvironment.EnvironmentName.ToLower() == "feature") ? labLicense?.LicenseNumber : labLicense?.SandBoxLicense);
        }

        private ApiSettings PopulateAppSettings()
        {
            var state = _userDetailService.Lab.USState.Abbreviation;

            return new ApiSettings()
            {
                UriVersion = "v2",
                UriBaseAddress = (_hostingEnvironment.IsProduction() || _hostingEnvironment.EnvironmentName.ToLower() == "qa" || _hostingEnvironment.EnvironmentName.ToLower() == "staging" || _hostingEnvironment.EnvironmentName.ToLower() == "feature") ? $"https://api-{state}.metrc.com" : $"https://sandbox-api-{state}.metrc.com"
            };
        }

        private void Sleep(int milliseconds)
        {
            Thread.Sleep(milliseconds);
        }

    }
    public class ApiSettings
    {
        public string UriVersion { get; set; }
        public string UriBaseAddress { get; set; }
    }
}
