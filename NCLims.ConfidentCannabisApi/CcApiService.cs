using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using Ardalis.GuardClauses;
using JetBrains.Annotations;
using Microsoft.EntityFrameworkCore;
using NCLims.Business;
using NCLims.Business.FileStorage;
using NCLims.Models;
using NCLims.Models.Lims6000;
using NCLims.Data;
using NCLims.Models.Enums;
using NCLims.Utilities;
using Serilog;
using System.Net.Http.Headers;

namespace NCLims.ConfidentCannabisApi;

public interface ICcApiService
{
    Task<CcClient> Client(string clientId);
    Task<CcClient> Client(string clientId, string apiKey, string secretKey);
    Task<IEnumerable<CcClient>> Clients(
        int? start = null,
        int? limit = null,
        DateTime? modifiedSinceTime = null);

    Task<IEnumerable<CcCompound>> Compounds();
    Task<List<string>> ImportCcSampleIds(string metrcManifestNr, Stream stream, ICcSampleCsvParser ccSampleCsvParser);
    Task<CcLab> Lab();
    Task<CcResponse> ManifestTestResults(int manifestId, bool publishData = false);
    Task<CcOrder> Order(string orderId);

    Task<IEnumerable<CcOrder>> Orders(
        int? start = null,
        int? limit = null,
        int? statusId = null,
        DateTime? modifiedSinceTime = null,
        int? clientId = null);

    Task<IEnumerable<CcOrderStatus>> OrderStatuses();
    Task<CcResponse> OrderUnVerify(string orderId);
    Task<CcResponse> OrderVerify(string orderId, string message = "", bool sendClientEmail = false);
    Task<CcSample> Sample(string sampleId);
    Task<IEnumerable<CcSampleCategory>> SampleCategories();
    Task<CcResponse> SampleCertificateOfAuthentication(string sampleId, string filename, byte[] fileBytes);
    Task<IEnumerable<CcSampleClassification>> SampleClassifications();
    Task<CcSample> SampleImage(string sampleId, string filename, bool setAsCoverImage);
    Task<CcResponse> SampleImage(string sampleId, string filename, byte[] fileBytes, bool setAsCoverImage);
    Task<IEnumerable<CcSampleProductionMethod>> SampleProductionMethods();
    // MIGRATED: samplePanelIds → sampleAssayIds
    Task<CcResponse> SampleTestResults(string sampleId, List<int> sampleAssayIds = null, bool publishData = false);
    Task<IEnumerable<CcSampleType>> SampleTypes();
    Task<List<string>> SendManifestToCc(string metrcManifestId);
    // MIGRATED: samplePanelIds → sampleAssayIds
    Task<CcResponse> SendSampleToCc(int sampleId, List<int> sampleAssayIds);
    Task<CcResponse> SigningTest(string testData);
    Task<IEnumerable<CcTestPackage>> TestPackages();
    Task<IEnumerable<CcTestType>> TestTypes();
    Task<CcOrder> PostOrder(string order);
}

public class CcApiService : ICcApiService
{
    private string _apiKey;
    [NotNull] private readonly INCLimsContextFactory _ctxFactory;
    [NotNull] private readonly List<string> _errors = new List<string>();
    [NotNull] private readonly HttpClient _httpClient;
    [NotNull] private readonly JsonSerializerOptions _jsonSerializerOptions;

    private string _secretKey;

    //[NotNull] private readonly string _uriBaseAddress = @"https://sandbox-api.confidentcannabis.com";
    [NotNull] private readonly string _uriBaseAddress = @"https://api.confidentcannabis.com";
    [NotNull] private readonly string _uriPrefix;
    [NotNull] private readonly string _uriVersion = "v0";
    [NotNull] private readonly IUserDetailService _userDetailService;
    private readonly ICcSampleCsvParser ccSampleCsvParser;
    private readonly IFileStorageService _fileStorageService;
    private readonly AzureFileStorageFolder _azureFileStorageFolder;


    public CcApiService(HttpClient httpClient,
        INCLimsContextFactory ctxFactory,
        IUserDetailService userDetailService,
        IFileStorageService fileStorageService,
        AzureFileStorageFolder azureFileStorageFolder)
    {
        Guard.Against.Null(httpClient, nameof(httpClient));
        Guard.Against.Null(ctxFactory, nameof(ctxFactory));
        Guard.Against.Null(userDetailService, nameof(userDetailService));

        _httpClient = httpClient;
        _ctxFactory = ctxFactory;
        _userDetailService = userDetailService;
        _fileStorageService = fileStorageService;
        _azureFileStorageFolder = azureFileStorageFolder;

        _jsonSerializerOptions = new JsonSerializerOptions
        {
            AllowTrailingCommas = true,
            PropertyNameCaseInsensitive = true,
        };

        _uriPrefix = $@"{_uriBaseAddress}/{_uriVersion}";
    }

    protected async Task SetupApiKeyAndSecretKey()
    {
        var lab = _userDetailService.Lab;

        if (lab is null) throw new NullReferenceException($"{nameof(Lab)} is not defined");

        var apiKey = lab.CcApiKey; //?.ToString() ?? string.Empty;
        Guard.Against.Default(apiKey, nameof(apiKey));
        Guard.Against.Default((Guid)apiKey, nameof(apiKey));

        _apiKey = lab.CcApiKey.ToString();

        var secretKey = lab.CcSecretKey;
        Guard.Against.NullOrWhiteSpace(secretKey, nameof(secretKey));

        _secretKey = SimpleSymmetricEncryption.Decrypt(lab.CcSecretKey).Result;
    }
    protected async Task SetupApiKeyAndSecretKey(string ccApiKey, string ccSecretKey)
    {
        var apiKey = ccApiKey; //?.ToString() ?? string.Empty;
        Guard.Against.Default(apiKey, nameof(apiKey));
        Guard.Against.Default(apiKey, nameof(apiKey));

        _apiKey = ccApiKey.ToString();

        var secretKey = ccSecretKey;
        Guard.Against.NullOrWhiteSpace(secretKey, nameof(secretKey));

        _secretKey = SimpleSymmetricEncryption.Decrypt(ccSecretKey).Result;
    }

    public async Task<CcClient> Client(string clientId)
    {
        var uriSuffix = $@"client/{clientId}";

        await SetupApiKeyAndSecretKey();

        var ccRequest = CcRequest.Create(HttpMethod.Get, _uriVersion, uriSuffix, _apiKey, _secretKey);

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse.Client;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<CcClient> Client(string clientId, string apiKey, string secretKey)
    {
        var uriSuffix = $@"client/{clientId}";

        await SetupApiKeyAndSecretKey(apiKey, secretKey);

        var ccRequest = CcRequest.Create(HttpMethod.Get, _uriVersion, uriSuffix, _apiKey, _secretKey);

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse.Client;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<IEnumerable<CcClient>> Clients(
        int? start = null,
        int? limit = null,
        DateTime? modifiedSinceTime = null)
    {
        var uriSuffix = @"clients";

        await SetupApiKeyAndSecretKey();

        var formParameters = new Dictionary<string, string>()
        {
            {"start", start is null ? null : Convert.ToString(start)},
            {"limit", limit is null ? null : Convert.ToString(limit)},
            {"modifiedSinceTime", modifiedSinceTime is null ? null : Convert.ToString(start)}
        };

        var ccRequest = CcRequest.Create(HttpMethod.Get, _uriVersion, uriSuffix, _apiKey, _secretKey,
            formParameters);

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse.Clients;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<IEnumerable<CcCompound>> Compounds()
    {
        var uriSuffix = @"compounds";

        await SetupApiKeyAndSecretKey();

        var ccRequest = CcRequest.Create(HttpMethod.Get, _uriVersion, uriSuffix, _apiKey, _secretKey);

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse.Compounds;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<List<string>> ImportCcSampleIds(string metrcManifestNr, Stream stream, ICcSampleCsvParser ccSampleCsvParser)
    {
        try
        {
            Guard.Against.NullOrWhiteSpace(metrcManifestNr, $"Null or empty MetrcManifestNr");
            Guard.Against.Null(stream, nameof(stream));

            ccSampleCsvParser.ParseToCsv(stream, metrcManifestNr);

            if (ccSampleCsvParser.Errors.Any())
            {
                _errors.AddRange(ccSampleCsvParser.Errors);
                return _errors;
            }

            var ccSamples = ccSampleCsvParser.Samples.ToList();
            if (!ccSamples.Any())
            {
                _errors.Add("Confident Cannabis Samples are empty.");
                return _errors;
            }

            await using var ctx = _ctxFactory.Create;

            var samples = await ctx.Samples.AsTracking()
                .Include(m => m.Manifest)
                .Where(m =>
                    m.Manifest.MetrcManifestId == metrcManifestNr
                    && m.LabId == _userDetailService.Lab.Id)
                .ToListAsync();

            _errors.AddRange(await ValidateImportCcSamples(metrcManifestNr, ccSamples, samples, ctx));

            if (_errors.Count > 0) return _errors;

            var ccManifestId = "";
            foreach (var ccSample in ccSampleCsvParser.Samples)
            {
                var sample = samples.Single(s => s.MetrcPackageNr == ccSample.RegulatorId);
                sample.ConfidentCannabisId = ccSample.SampleId;

                ccManifestId = ccSample.SampleId.Split(".")[0];
            }

            var manifest = await ctx.Manifests.AsTracking()
                .SingleAsync(m =>
                    m.MetrcManifestId == metrcManifestNr
                    && m.LabId == _userDetailService.Lab.Id);
            manifest.ConfidentCannabisId = ccManifestId;

            await ctx.SaveChangesAsync();

            return _errors;
        }
        catch (GuardException gex)
        {
            _errors.Add(gex.Message);
            return _errors;
        }
        catch (ValidationException vex)
        {
            _errors.Add(vex.Message);
            return _errors;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "ManifestService.ImportExcelManifest exception");
            throw;
        }
    }

    public async Task<CcLab> Lab()
    {
        await SetupApiKeyAndSecretKey();

        var uriSuffix = @"lab";

        await SetupApiKeyAndSecretKey();

        var ccRequest = CcRequest.Create(HttpMethod.Get, _uriVersion, uriSuffix, _apiKey, _secretKey);

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse.Lab;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    [Obsolete]
    public async Task<CcResponse> ManifestTestResults(int manifestId, bool publishData = false)
    {
        try
        {
            await using var ctx = _ctxFactory.Create;
            var manifest = await ctx.Manifests
                .Include(s => s.Samples)
                .SingleOrDefaultAsync(m => m.Id == manifestId);

            // test null

            var ccIds = manifest.Samples.Select(s => s.ConfidentCannabisId)
                .OrderBy(id => id)
                .ToList();

            if (ccIds.Any(id => id is null))
                throw new Exception(
                    $"Manifest: {manifest.MetrcManifestId} contains samples without Confident Cannabis Sample Ids");

            ccIds.ToList().ForEach(async ccId =>
            {
                var ccResponseSample = await SampleTestResults(ccId, publishData: publishData);
            });

            return new CcResponse { Success = true };
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<CcOrder> Order(string orderId)
    {
        var uriSuffix = $@"order/{orderId}";

        await SetupApiKeyAndSecretKey();

        var ccRequest = CcRequest.Create(HttpMethod.Get, _uriVersion, uriSuffix, _apiKey, _secretKey);

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse.Order;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<IEnumerable<CcOrder>> Orders(
        int? start = null,
        int? limit = null,
        int? statusId = null,
        DateTime? modifiedSinceTime = null,
        int? clientId = null)
    {
        var uriSuffix = @"orders";

        await SetupApiKeyAndSecretKey();

        var formParameters = new Dictionary<string, string>()
        {
            {"start", start is null ? null : Convert.ToString(start)},
            {"limit", limit is null ? null : Convert.ToString(limit)},
            {"statusId", statusId is null ? null : Convert.ToString(statusId)},
            {"modifiedSinceTime", modifiedSinceTime is null ? null : Convert.ToString(start)},
            {"clientId", clientId is null ? null : Convert.ToString(clientId)}
        };

        var ccRequest = CcRequest.Create(HttpMethod.Get, _uriVersion, uriSuffix, _apiKey, _secretKey,
            formParameters);

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse.Orders;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<IEnumerable<CcOrderStatus>> OrderStatuses()
    {
        var uriSuffix = @"orderstatuses";

        await SetupApiKeyAndSecretKey();

        var ccRequest = CcRequest.Create(HttpMethod.Get, _uriVersion, uriSuffix, _apiKey, _secretKey);

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse.OrderStatuses;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<CcResponse> OrderUnVerify(string orderId)
    {
        var uriSuffix = $@"order/{orderId}/status/unverify";

        await SetupApiKeyAndSecretKey();

        var ccRequest = CcRequest.Create(HttpMethod.Post, _uriVersion, uriSuffix, _apiKey, _secretKey);

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<CcResponse> OrderVerify(string orderId, string message = "", bool sendClientEmail = false)
    {
        var uriSuffix = $@"order/{orderId}/status/verify";

        await SetupApiKeyAndSecretKey();

        var formParameters = new Dictionary<string, string>
        {
            {"message", $"{message}"},
            {"send_client_email", sendClientEmail ? "y" : "n"}
        };

        var ccRequest = CcRequest.Create(HttpMethod.Post, _uriVersion, uriSuffix, _apiKey, _secretKey,
            formParameters: formParameters);

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<CcSample> Sample(string sampleId)
    {
        var uriSuffix = $@"sample/{sampleId}";

        await SetupApiKeyAndSecretKey();

        var ccRequest = CcRequest.Create(HttpMethod.Get, _uriVersion, uriSuffix, _apiKey, _secretKey);

        // Implement retries?

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse.Sample;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<IEnumerable<CcSampleCategory>> SampleCategories()
    {
        var uriSuffix = @"samplecategories";

        await SetupApiKeyAndSecretKey();

        var ccRequest = CcRequest.Create(HttpMethod.Get, _uriVersion, uriSuffix, _apiKey, _secretKey);

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse.SampleCategories;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<CcResponse> SampleCertificateOfAuthentication(string sampleId, string filename, byte[] fileBytes)
    {
        var uriSuffix = $@"sample/{sampleId}/coa";

        await SetupApiKeyAndSecretKey();

        var streamContent = new StreamContent(new MemoryStream(fileBytes));

        var ccRequest = CcRequest.Create(HttpMethod.Post, _uriVersion, uriSuffix, _apiKey, _secretKey, filename: filename, fileStreamContent: streamContent);

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<IEnumerable<CcSampleClassification>> SampleClassifications()
    {
        var uriSuffix = @"sampleclassifications";

        await SetupApiKeyAndSecretKey();

        var ccRequest = CcRequest.Create(HttpMethod.Get, _uriVersion, uriSuffix, _apiKey, _secretKey);

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse.SampleClassifications;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<CcSample> SampleImage(string sampleId, string filename, bool setAsCoverImage)
    {
        var uriSuffix = $@"sample/{sampleId}/image";

        var formParameters = new Dictionary<string, string> { { "set_cover_image", setAsCoverImage ? "y" : "n" } };

        await SetupApiKeyAndSecretKey();

        var ccRequest = CcRequest.Create(HttpMethod.Post, _uriVersion, uriSuffix, _apiKey, _secretKey,
            formParameters, filename);

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse.Sample;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<CcResponse> SampleImage(string sampleId, string filename, byte[] fileBytes, bool setAsCoverImage)
    {
        var uriSuffix = $@"sample/{sampleId}/image";

        var formParameters = new Dictionary<string, string> { { "set_cover_image", setAsCoverImage ? "y" : "n" } };

        await SetupApiKeyAndSecretKey();

        var streamContent = new StreamContent(new MemoryStream(fileBytes));

        var ccRequest = CcRequest.Create(HttpMethod.Post, _uriVersion, uriSuffix, _apiKey, _secretKey,
            formParameters, filename: filename, fileStreamContent: streamContent);

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<IEnumerable<CcSampleProductionMethod>> SampleProductionMethods()
    {
        var uriSuffix = @"sampleproductionmethods";

        await SetupApiKeyAndSecretKey();

        var ccRequest = CcRequest.Create(HttpMethod.Get, _uriVersion, uriSuffix, _apiKey, _secretKey);

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse.SampleProductionMethods;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // MIGRATED: samplePanelIds → sampleAssayIds
    public async Task<CcResponse> SampleTestResults(string ccSampleId, List<int> sampleAssayIds = null, bool publishData = false)
    {
        Guard.Against.NullOrWhiteSpace(ccSampleId, nameof(ccSampleId));

        var uriSuffix = $@"sample/{ccSampleId}/test_results";

        await SetupApiKeyAndSecretKey();

        // MIGRATED: samplePanelIds → sampleAssayIds
        var content = await BuildTestResults(ccSampleId, sampleAssayIds);

        var formParameters = new Dictionary<string, string>
        {
            {"publish_data", publishData ? "y" : "n"}
        };

        // Implement retries?

        try
        {
            var ccRequest = CcRequest.CreateFormData(HttpMethod.Post, _uriVersion, uriSuffix, _apiKey, _secretKey,
                formParameters: formParameters, content);

            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            if (ccResponse.Success)
            {
                await using var ctx = _ctxFactory.Create;

                var sample = await ctx.Samples.AsTracking().SingleAsync(s => s.ConfidentCannabisId == ccSampleId);
                sample.ResultsSentToConfidentCannabis = true;

                await ctx.SaveChangesAsync();
            }
            return ccResponse;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<IEnumerable<CcSampleType>> SampleTypes()
    {
        var uriSuffix = @"sampletypes";

        await SetupApiKeyAndSecretKey();

        var ccRequest = CcRequest.Create(HttpMethod.Get, _uriVersion, uriSuffix, _apiKey, _secretKey);

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse.SampleTypes;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // ========================================
    // REMAINING METHODS - Require SamplePanel→SampleAssay migration
    // The following methods are commented out because they require migration:
    // - SendManifestToCc (uses SamplePanels)
    // - SendSampleToCc (uses panelIds)
    // - BuildTestResults (uses SamplePanels, Panel.PanelType, SamplePanelAnalytes)
    // These need SampleGraph and other Panel-based classes to be migrated first
    // ========================================

    // MIGRATED: SamplePanels → SampleAssays, SamplePanelAnalytes → SampleAnalyteReportableResults
    public async Task<List<string>> SendManifestToCc(string metrcManifestId)
    {
        await SetupApiKeyAndSecretKey();

        try
        {
            await using var ctx = _ctxFactory.Create;
            var isDuplicate = await ctx.Manifests.AnyAsync(m => m.MetrcManifestId == metrcManifestId);
            var manifest = await ctx.Manifests
                .Include(s => s.Samples)
                // MIGRATED: SamplePanels → SampleAssays
                .ThenInclude(s => s.SampleAssays)
                // MIGRATED: SamplePanelAnalytes → SampleAnalyteReportableResults
                .ThenInclude(sa => sa.SampleAnalyteReportableResults)
                .Include(m => m.Samples)
                .ThenInclude(s => s.Images)
                .Include(cl => cl.ClientStateLicense.Client)
                .Include(lab => lab.Lab)
                .ThenInclude(lic => lic.LabLicenses)
                .SingleAsync(m =>
                    m.MetrcManifestId == metrcManifestId
                    && m.LabId == _userDetailService.Lab.Id);

            if (manifest is null)
            {
                _errors.Add($"Metrc ManifestId {metrcManifestId} is not in Lims");
            }
            else
            {
                var clientId = manifest.ClientStateLicense.Client.CcClientId.ToString();
                try
                {
                    var ccLab = await Lab();
                    Guard.Against.Null(ccLab, nameof(ccLab));
                    Guard.Against.Null(ccLab.Licenses, nameof(CcLicense));

                    var ccClient = await Client(clientId);
                    Guard.Against.Null(ccClient, nameof(ccClient));

                    var ccLicense =
                        ccClient.Licenses.FirstOrDefault(l => l.LicenseNumber == manifest.ClientStateLicense.LicenseNumber);
                    Guard.Against.Null(ccLicense, nameof(ccLicense));

                    var labLicense = manifest.Lab.LabLicenses.First();
                    Guard.Against.Null(labLicense, nameof(labLicense));

                    var ccOrderSamples = new List<CcSamplePost>();
                    foreach (var sample in manifest.Samples)
                    {
                        var ccSample = new CcSamplePost
                        {

                        };
                    }

                    var ccOrder = new CcOrderPost
                    {
                        AddressId = ccClient.PrimaryAddress.Id,
                        ClientId = ccClient.Id,
                        ClientLicenseId = ccLicense.Id,
                        LabLicenseId = ccLab.Licenses
                            .SingleOrDefault(lic => lic.LicenseNumber == labLicense.LicenseNumber).Id,
                        LimsId = manifest.Id.ToString()
                    };

                }
                catch (CcException ex)
                {
                    _errors.Add($"{ex.Error_Message} - {ex.Error_Code}");
                }
            }

            // Do private method GetManifestGraph
            // Call CcApiService to generate Order
            // Update graph with
            return _errors;

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // MIGRATED: panelIds → sampleAssayIds
    public async Task<CcResponse> SendSampleToCc(int sampleId, List<int> sampleAssayIds)
    {
        await using var ctx = _ctxFactory.Create;

        try
        {
            var sample = await ctx.Samples
                .Include(s => s.FileStorage)
                .SingleAsync(s => s.Id == sampleId);
            var ccSampleId = sample.ConfidentCannabisId;

            // MIGRATED: panelIds → sampleAssayIds
            var ccResponse = await SampleTestResults(ccSampleId, sampleAssayIds);

            if (!ccResponse.Success) return ccResponse;

            var fileStorage = sample.FileStorage;
            byte[] file;
            if (sample.FileStorage != null)
            {
                file = _fileStorageService.GetFile(fileStorage);
                ccResponse = await SampleImage(ccSampleId, fileStorage.FileName, file, false);

                if (!ccResponse.Success) return ccResponse;
            }

            // Get CoA
            var reportFile = ctx.ReportFiles.OrderByDescending((o => o.FiledOn)).Include(x => x.FileStorage)
                .FirstOrDefault(rf => rf.SampleId == sampleId && rf.FileName.ToLower().Contains(".pdf"));

            if (reportFile?.FileStorage == null) return ccResponse;

            file = _fileStorageService.GetFile(reportFile.FileStorage);
            ccResponse =
                await SampleCertificateOfAuthentication(ccSampleId, reportFile.FileStorage.FileName, file);

            return ccResponse;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<CcResponse> SigningTest(string testData)
    {
        var uriSuffix = @"signingtest";

        await SetupApiKeyAndSecretKey();

        var formParameters = new Dictionary<string, string> { { "example_field", testData } };

        var ccRequest = CcRequest.Create(HttpMethod.Post, _uriVersion, uriSuffix, _apiKey, _secretKey,
            formParameters);

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<IEnumerable<CcTestPackage>> TestPackages()
    {
        var uriSuffix = @"testpackages";

        await SetupApiKeyAndSecretKey();

        var ccRequest = CcRequest.Create(HttpMethod.Get, _uriVersion, uriSuffix, _apiKey, _secretKey);

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse.TestPackages;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<IEnumerable<CcTestType>> TestTypes()
    {
        var uriSuffix = @"testtypes";

        await SetupApiKeyAndSecretKey();

        var ccRequest = CcRequest.Create(HttpMethod.Get, _uriVersion, uriSuffix, _apiKey, _secretKey);

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse.TestTypes;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<CcOrder> PostOrder(string order)
    {
        var uriSuffix = @"labs/order";

        await SetupApiKeyAndSecretKey();

        var ccRequest = CcRequest.CreateFormData(HttpMethod.Post, _uriVersion, uriSuffix, _apiKey, _secretKey, formData:
            order, formDataName: "order");

        try
        {
            var response = await SendRequest(ccRequest);

            var ccResponse = await ProcessResponse(response);

            return ccResponse.Order;
        }
        catch (CcException ccEx)
        {
            throw ccEx;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public static bool CanSendSampleResults(
        IEnumerable<PassFailComplete> panelPassFailCompletes)
    {

        return false;
    }

    // STUB: BuildTestResults requires SamplePanel→SampleAssay migration
    private async Task<string> BuildTestResults(string sampleId, List<int> sampleAssayIds)
    {
        throw new NotImplementedException("BuildTestResults requires SamplePanel→SampleAssay and SampleGraph migration");
    }

    protected async Task<CcResponse> ProcessResponse(HttpResponseMessage response)
    {
        Guard.Against.Null(response, nameof(response));

        var content = await response.Content.ReadAsStringAsync();

        CcResponse ccResponse = new CcResponse();
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            ccResponse.Error_Code = response.StatusCode.ToString();
            ccResponse.Error_Message = content;
            ccResponse.Success = false;
        }
        else
        {
            try
            {
                ccResponse = System.Text.Json.JsonSerializer.Deserialize<CcResponse>(content, _jsonSerializerOptions);
            }
            catch
            {
                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    var ex = new CcException()
                    {
                        Error_Code = ccResponse.Error_Code,
                        Error_Message = content ?? ccResponse.Error_Code
                    };

                    throw ex;
                }
            }
        }

        if (ccResponse?.Success != null && (bool)ccResponse?.Success)
        {
            return ccResponse;
        }
        else
        {
            if (ccResponse is null)
            {
                throw new NullReferenceException($"CcResponse returned null");
                ;
            }

            var ex = new CcException()
            {
                Error_Code = ccResponse.Error_Code,
                Error_Message = ccResponse.Error_Message ?? ccResponse.Error_Code
            };

            throw ex;
        }
    }

    private async Task<HttpResponseMessage> SendRequest(CcRequest ccRequest)
    {
        ccRequest.ApiKey = _apiKey;
        ccRequest.SecretKey = _secretKey;

        try
        {
            var request = SignRequest(ccRequest);

            var cancellationToken = new CancellationToken();
            var response = await _httpClient.SendAsync(request, cancellationToken);

            // log to console of debugging
            Console.WriteLine("Response");
            Console.WriteLine($"\tresponseStatusCode: {response.StatusCode}");
            Console.WriteLine($"\tresponsePhrase: {response.ReasonPhrase}");
            Console.WriteLine($"\tresponseContent: {await response.Content.ReadAsStringAsync()}");

            return response;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    protected HttpRequestMessage SignRequest(CcRequest ccRequest)
    {
        var request = new HttpRequestMessage(
            ccRequest.RequestMethod,
            @$"{_uriPrefix}/{ccRequest.UriSuffix}{ccRequest.QueryString}");

        // Calculate UNIX time
        var epochStart = new DateTime(1970, 01, 01, 0, 0, 0, 0, DateTimeKind.Utc);
        var timeSpan = DateTime.UtcNow - epochStart;
        var requestTimeStamp = timeSpan.TotalSeconds.ToString(CultureInfo.InvariantCulture);

        // headers
        var headersList = "x-confidentcannabis-timestamp"; // step 4 of 11
        var headerString = $"x-confidentcannabis-timestamp={requestTimeStamp}"; // step 2 of 11; step 3 of 11

        // request Method and Path
        var requestHttpMethod = ccRequest.RequestMethod;

        var baseString = $@"{requestHttpMethod}/{ccRequest.UriVersion}/{ccRequest.UriSuffix}"; // step 1 of 11

        var encodedBaseString = Uri.EscapeDataString(baseString);

        // parameters
        var paramString = ccRequest.FormParametersList; //BuildParameterList(ccRequest); // step 5 of 11

        if (!string.IsNullOrEmpty(paramString))
        {
            paramString = $"&{paramString}";
        }

        paramString += $"&api_key={this._apiKey}"; // step 6 of 11

        // Creating the raw signature string
        var signingString = $"{encodedBaseString}&{headerString}{paramString}";

        var signatureHash = EncryptHashAsString(signingString, _secretKey);
        var finalSignature = $"CC0-HMAC-SHA256:{headersList}:{signatureHash}";

        request.Headers.Add("X-ConfidentCannabis-APIKey", _apiKey);
        request.Headers.Add("X-ConfidentCannabis-Signature", finalSignature);
        request.Headers.Add("X-ConfidentCannabis-Timestamp", requestTimeStamp);
        request.Headers.Add("X-Requested-With", "XMLHttpRequest");

        if (!string.IsNullOrEmpty(ccRequest.FormData) && !string.IsNullOrEmpty(ccRequest.FormDataName))
        {
            var formContent = new MultipartFormDataContent
            {
                {
                    new StringContent(
                    ccRequest.FormData,
                    Encoding.UTF8,
                    "application/json"),
                    ccRequest.FormDataName
                }
            };
            request.Content = formContent;
        }
        else
        {
            request.Content = ccRequest.Content;
        }

        // log to console of debugging
        var absoluteUri = request.RequestUri.AbsoluteUri;
        Console.WriteLine($@"Request URL: {absoluteUri}");
        Console.WriteLine($@"baseString: {baseString}");
        Console.WriteLine($@"encodedBaseString: {encodedBaseString}");
        Console.WriteLine($"headerString: {headerString}");
        Console.WriteLine($"paramString: {paramString}");
        Console.WriteLine($@"signingString: {signingString}");
        Console.WriteLine($@"finalSignature: {finalSignature}");
        Console.WriteLine("Headers");

        foreach (var item in request.Headers)
        {
            Console.WriteLine($"\t{item.Key}: {item.Value.FirstOrDefault()}");
        }

        return request;
    }

    protected virtual async Task<List<string>> ValidateImportCcSamples(string metrcManifestNr,
        List<CcSampleImport> ccSamples,
        List<Sample> samples,
        NCLimsContext ctx)
    {
        var errors = new List<string>();
        try
        {
            Guard.Against.NullOrWhiteSpace(metrcManifestNr, $"Null or empty {nameof(metrcManifestNr)}");
            Guard.Against.NullOrEmpty(ccSamples, $"Null or empty {nameof(ccSamples)}");
            Guard.Against.NullOrEmpty(samples, $"Null or empty {nameof(samples)}");
            Guard.Against.Null(ctx, nameof(ctx));

            var rgx = new Regex(Manifest.MetrcManifestIdRegex);
            if (!rgx.IsMatch(metrcManifestNr))
            {
                errors.Add($"nameof(MetrcManifestId) must be 10 numerical digits");
                return errors;
            }

            var manifestExists = await ctx.Manifests.AsNoTracking()
                .AnyAsync(m =>
                    m.MetrcManifestId == metrcManifestNr
                    && m.LabId == _userDetailService.Lab.Id);
            if (!manifestExists)
            {
                errors.Add($"Manifest Number {metrcManifestNr} does not exist");
                return errors;
            }

            errors.AddRange(await ValidateSamples(ccSamples, samples));
        }
        catch (Exception ex)
        {
            return errors;
        }

        return errors;
    }

    private static Task<List<string>> ValidateSamples(
        List<CcSampleImport> sampleImports,
        List<Sample> samples)
    {
        var errors = new List<string>();

        var samplesNotInCc = samples.Select(s => s.MetrcPackageNr)
            .Except(sampleImports.Select(si => si.RegulatorId)).ToList();

        foreach (var metrcPackageNr in samplesNotInCc)
        {
            var sample = samples.Single(s => s.MetrcPackageNr == metrcPackageNr);

            errors.Add(
                $"Sample {sample.Id} with Package Number {sample.MetrcPackageNr} is not in Confident Cannabis");
        }

        var csvNotInSamples = sampleImports.Select(si => si.RegulatorId)
            .Except(samples.Select(s => s.MetrcPackageNr)).ToList();

        foreach (var regulatorId in csvNotInSamples)
        {
            var ccSample = sampleImports.Single(s => s.RegulatorId == regulatorId);

            errors.Add(
                $"Confident Cannabis Sample {ccSample.SampleId} with Package Number {ccSample.RegulatorId} is not found");
        }

        return Task.FromResult(errors);
    }

    private static string BytesToString(byte[] b)
    {
        var sb = new StringBuilder();

        for (var i = 0; i < b.Length; i++)
        {
            sb.Append(b[i].ToString("x2"));
        }

        return sb.ToString();
    }

    private static string EncryptHashAsString(string message, string secret)
    {
        //https://www.jokecamp.com/blog/examples-of-creating-base64-hashes-using-hmac-sha256-in-different-languages/#csharp
        secret ??= "";
        var encoding = new System.Text.ASCIIEncoding();
        var keyByte = encoding.GetBytes(secret);
        var messageBytes = encoding.GetBytes(message);

        using var hmacsha256 = new HMACSHA256(keyByte);
        var hashmessage = hmacsha256.ComputeHash(messageBytes);

        var selfParse = BytesToString(hashmessage);

        return selfParse;
    }
}

// ========================================
// OLD COMMENTED CODE - Contains SamplePanel references that need migration
// ========================================

//    public async Task<List<string>> SendManifestToCc(string metrcManifestId)
//    {
//        await SetupApiKeyAndSecretKey();

//        try
//        {
//            await using var ctx = _ctxFactory.Create;
//            var isDuplicate = await ctx.Manifests.AnyAsync(m => m.MetrcManifestId == metrcManifestId);
//            var manifest = await ctx.Manifests
//                .Include(s => s.Samples)
//                .ThenInclude(sp => sp.SamplePanels)
//                .ThenInclude(x => x.SamplePanelAnalytes)
//                .Include(m => m.Samples)
//                .ThenInclude(s => s.Images)
//                .Include(cl => cl.ClientStateLicense.Client)
//                .Include(lab => lab.Lab)
//                .ThenInclude(lic => lic.LabLicenses)
//                .SingleAsync(m => 
//                    m.MetrcManifestId == metrcManifestId
//                    && m.LabId == _userDetailService.Lab.Id);

//            if (manifest is null)
//            {
//                _errors.Add($"Metrc ManifestId {metrcManifestId} is not in Lims");
//            }
//            else
//            {
//                var clientId = manifest.ClientStateLicense.Client.CcClientId.ToString();
//                try
//                {
//                    var ccLab = await Lab();
//                    Guard.Against.Null(ccLab, nameof(ccLab));
//                    Guard.Against.Null(ccLab.Licenses, nameof(CcLicense));

//                    var ccClient = await Client(clientId);
//                    Guard.Against.Null(ccClient, nameof(ccClient));

//                    var ccLicense =
//                        ccClient.Licenses.FirstOrDefault(l => l.LicenseNumber == manifest.ClientStateLicense.LicenseNumber);
//                    Guard.Against.Null(ccLicense, nameof(ccLicense));

//                    var labLicense = manifest.Lab.LabLicenses.First();
//                    Guard.Against.Null(labLicense, nameof(labLicense));

//                    var ccOrderSamples = new List<CcSamplePost>();
//                    foreach (var sample in manifest.Samples)
//                    {
//                        var ccSample = new CcSamplePost
//                        {

//                        };
//                    }

//                    var ccOrder = new CcOrderPost
//                    {
//                        AddressId = ccClient.PrimaryAddress.Id,
//                        ClientId = ccClient.Id,
//                        ClientLicenseId = ccLicense.Id,
//                        LabLicenseId = ccLab.Licenses
//                            .SingleOrDefault(lic => lic.LicenseNumber == labLicense.LicenseNumber).Id,
//                        LimsId = manifest.Id.ToString()
//                    };

//                }
//                catch (CcException ex)
//                {
//                    _errors.Add($"{ex.Error_Message} - {ex.Error_Code}");
//                }
//            }

//            // Do private method GetManifestGraph
//            // Call CcApiService to generate Order
//            // Update graph with 
//            return _errors;

//        }
//        catch (Exception e)
//        {
//            Console.WriteLine(e);
//            throw;
//        }
//    }

//    public async Task<CcResponse> SendSampleToCc(int sampleId, List<int> panelIds)
//    {
//        await using var ctx = _ctxFactory.Create;

//        try
//        {
//            var sample = await ctx.Samples
//                .Include(s => s.FileStorage)
//                .SingleAsync(s => s.Id == sampleId);
//            var ccSampleId = sample.ConfidentCannabisId;

//            var ccResponse = await SampleTestResults(ccSampleId, panelIds);

//            if (!ccResponse.Success) return ccResponse;

//            var fileStorage = sample.FileStorage;
//            byte[] file;
//            if (sample.FileStorage != null)
//            {
//                file = _fileStorageService.GetFile(fileStorage);
//                ccResponse = await SampleImage(ccSampleId, fileStorage.FileName, file, false);

//                if (!ccResponse.Success) return ccResponse;
//            }

//            // Get CoA
//            var reportFile = ctx.ReportFiles.OrderByDescending((o => o.FiledOn)).Include(x => x.FileStorage)
//                .FirstOrDefault(rf => rf.SampleId == sampleId && rf.FileName.ToLower().Contains(".pdf"));

//            if (reportFile?.FileStorage == null) return ccResponse;

//            file = _fileStorageService.GetFile(reportFile.FileStorage);
//            ccResponse =
//                await SampleCertificateOfAuthentication(ccSampleId, reportFile.FileStorage.FileName, file);

//            return ccResponse;
//        }
//        catch (CcException ccEx)
//        {
//            throw ccEx;
//        }
//        catch (Exception ex)
//        {
//            throw ex;
//        }
//    }

//    public async Task<CcResponse> SigningTest(string testData)
//    {
//        var uriSuffix = @"signingtest";

//        await SetupApiKeyAndSecretKey();

//        var formParameters = new Dictionary<string, string> { { "example_field", testData } };

//        var ccRequest = CcRequest.Create(HttpMethod.Post, _uriVersion, uriSuffix, _apiKey, _secretKey,
//            formParameters);

//        try
//        {
//            var response = await SendRequest(ccRequest);

//            var ccResponse = await ProcessResponse(response);

//            return ccResponse;
//        }
//        catch (CcException ccEx)
//        {
//            throw ccEx;
//        }
//        catch (Exception ex)
//        {
//            throw ex;
//        }
//    }

//    public async Task<IEnumerable<CcTestPackage>> TestPackages()
//    {
//        var uriSuffix = @"testpackages";

//        await SetupApiKeyAndSecretKey();

//        var ccRequest = CcRequest.Create(HttpMethod.Get, _uriVersion, uriSuffix, _apiKey, _secretKey);

//        try
//        {
//            var response = await SendRequest(ccRequest);

//            var ccResponse = await ProcessResponse(response);

//            return ccResponse.TestPackages;
//        }
//        catch (CcException ccEx)
//        {
//            throw ccEx;
//        }
//        catch (Exception ex)
//        {
//            throw ex;
//        }
//    }

//    public async Task<IEnumerable<CcTestType>> TestTypes()
//    {
//        var uriSuffix = @"testtypes";

//        await SetupApiKeyAndSecretKey();

//        var ccRequest = CcRequest.Create(HttpMethod.Get, _uriVersion, uriSuffix, _apiKey, _secretKey);

//        try
//        {
//            var response = await SendRequest(ccRequest);

//            var ccResponse = await ProcessResponse(response);

//            return ccResponse.TestTypes;
//        }
//        catch (CcException ccEx)
//        {
//            throw ccEx;
//        }
//        catch (Exception ex)
//        {
//            throw ex;
//        }
//    }

//    public async Task<CcOrder> PostOrder(string order)
//    {
//        var uriSuffix = @"labs/order";

//        await SetupApiKeyAndSecretKey();

//        var ccRequest = CcRequest.CreateFormData(HttpMethod.Post, _uriVersion, uriSuffix, _apiKey, _secretKey, formData:
//            order, formDataName: "order");

//        try
//        {
//            var response = await SendRequest(ccRequest);

//            var ccResponse = await ProcessResponse(response);

//            return ccResponse.Order;
//        }
//        catch (CcException ccEx)
//        {
//            throw ccEx;
//        }
//        catch (Exception ex)
//        {
//            throw ex;
//        }
//    }

//    public static bool CanSendSampleResults(
//        IEnumerable<PassFailComplete> panelPassFailCompletes)
//    {

//        return false;
//    }

//    private async Task<string> BuildTestResults(string sampleId, List<int> samplePanelIds)
//    {
//        var categories = new CcCategories();

//        await using var ctx = _ctxFactory.Create;
//        var sample = await ctx.Samples
//            .SingleAsync(s => s.ConfidentCannabisId == sampleId);

//        await using var ctx2 = _ctxFactory.Create;
//        var sampleGraph = new SampleGraph(_userDetailService);
//        await sampleGraph.GetSample(sample.Id, ctx2);
//        await sampleGraph.GetReportingBranch(ctx2);

//        ICollection<SamplePanel> samplePanels;

//        if (samplePanelIds is null)
//            samplePanels = sampleGraph.Sample.SamplePanels;
//        else
//            samplePanels = sampleGraph.Sample.SamplePanels
//                .Where(sp => samplePanelIds.Contains(sp.Id)).ToList();

//        foreach (var sp in samplePanels)
//        {
//            var samplePanelType = sp.Panel.PanelType;

//            var reportAsPercentage = samplePanelType == Panel.PanelTypes.Homogeneity ||
//                                     (sampleGraph.ItemType.Name == "Plant" &&
//                                      (samplePanelType == Panel.PanelTypes.Cannabinoid) ||
//                                      samplePanelType == Panel.PanelTypes.Terpenes);

//            var units = reportAsPercentage ? "%" : sp.Units?.Trim().ToLower() ?? "%";

//            var infoFields = new CcInfoFields
//            {
//                DateTested = $"{sp.AcquiredOn:yyyy-MM-dd}",
//                Digits = sp.Panel.SignificantDigits,
//                InputUnits = units,
//                ReportUnits = units,
//                Status = (int)sp.PanelPassFail
//            };

//            var compounds = new List<CcCompoundTestResult>();

//            // ReSharper disable once LoopCanBeConvertedToQuery
//            foreach (var a in sp.SamplePanelAnalytes)
//            {
//                var value = string.Empty;

//                if (samplePanelType == Panel.PanelTypes.Homogeneity)
//                    value = a.Rsd.FormatDouble(sp.Panel.SignificantDigits, sp.Panel.DecimalFormatType);
//                else
//                    value = reportAsPercentage
//                        ? a.AveragePc.FormatDouble(sp.Panel.SignificantDigits, sp.Panel.DecimalFormatType)
//                        : a.AverageResult.FormatDouble(sp.Panel.SignificantDigits, sp.Panel.DecimalFormatType);

//                if (value is null) continue; // Analyte was not tested

//                var compound = new CcCompoundTestResult
//                {
//                    // Test for Percent for AveragePc and LoqPc
//                    Name = a.Analyte.CcCompoundName,
//                    Value = value,
//                    //Lod = "", // Not used yet
//                    Loq = reportAsPercentage ?
//                        a.LLoqPc.FormatDouble(sp.Panel.SignificantDigits, sp.Panel.DecimalFormatType) :
//                        a.LLoq.FormatDouble(sp.Panel.SignificantDigits, sp.Panel.DecimalFormatType),
//                    // Todo: ULOQ
//                    Limit = a.Limit.ToString(),
//                    Max = "", // Will need to add for MI
//                    StDev = a.Stdev.FormatDouble(sp.Panel.SignificantDigits, sp.Panel.DecimalFormatType),
//                    //RegulatorNotes = "", // Not used yet
//                    Rsd = a.Rsd.FormatDouble(sp.Panel.SignificantDigits, sp.Panel.DecimalFormatType),
//                    //Rpd = "", // Not used yet
//                    //LimitRangeHigh = "9", // ?
//                    //LimitRangeLow = "0"   // ?
//                };

//                // Only add analytes with matching CC compound definition
//                if (!string.IsNullOrWhiteSpace(a.Analyte.CcCompoundName))
//                    compounds.Add(compound);
//            }

//            // Assign to appropriate property (e.g. Metals, Cannabinoids, Microbials, etc.) 
//            if (categories.GetPropertyValue(sp.Panel.CcCategoryName) is CcCategory existingValues)
//                existingValues.Compounds.AddRange(compounds);
//            else
//            {
//                var category = new CcCategory
//                {
//                    Compounds = compounds,
//                    InfoFields = infoFields,
//                };
//                categories.SetPropertyValue(sp.Panel.CcCategoryName, category);
//            }

//        }

//        return categories.ContentAsJson;
//    }

//    protected async Task<CcResponse> ProcessResponse(HttpResponseMessage response)
//    {
//        Guard.Against.Null(response, nameof(response));

//        var content = await response.Content.ReadAsStringAsync();

//        CcResponse ccResponse = new CcResponse();
//        if (response.StatusCode == HttpStatusCode.NotFound)
//        {
//            ccResponse.Error_Code = response.StatusCode.ToString();
//            ccResponse.Error_Message = content;
//            ccResponse.Success = false;
//        }
//        else
//        {
//            try
//            {
//                ccResponse = JsonSerializer.Deserialize<CcResponse>(content, _jsonSerializerOptions);
//            }
//            catch
//            {
//                if (response.StatusCode == HttpStatusCode.BadRequest)
//                {
//                    var ex = new CcException()
//                    {
//                        Error_Code = ccResponse.Error_Code,
//                        Error_Message = content ?? ccResponse.Error_Code
//                    };

//                    throw ex;
//                }
//            }
//        }

//        if (ccResponse?.Success != null && (bool)ccResponse?.Success)
//        {
//            return ccResponse;
//        }
//        else
//        {
//            if (ccResponse is null)
//            {
//                throw new NullReferenceException($"CcResponse returned null");
//                ;
//            }

//            var ex = new CcException()
//            {
//                Error_Code = ccResponse.Error_Code,
//                Error_Message = ccResponse.Error_Message ?? ccResponse.Error_Code
//            };

//            throw ex;
//        }
//    }

//    private async Task<HttpResponseMessage> SendRequest(CcRequest ccRequest)
//    {
//        ccRequest.ApiKey = _apiKey;
//        ccRequest.SecretKey = _secretKey;

//        try
//        {
//            var request = SignRequest(ccRequest);

//            var cancellationToken = new CancellationToken();
//            var response = await _httpClient.SendAsync(request, cancellationToken);

//            // log to console of debugging
//            Console.WriteLine("Response");
//            Console.WriteLine($"\tresponseStatusCode: {response.StatusCode}");
//            Console.WriteLine($"\tresponsePhrase: {response.ReasonPhrase}");
//            Console.WriteLine($"\tresponseContent: {await response.Content.ReadAsStringAsync()}");

//            return response;
//        }
//        catch (Exception ex)
//        {
//            throw ex;
//        }
//    }

//    protected HttpRequestMessage SignRequest(CcRequest ccRequest)
//    {
//        var request = new HttpRequestMessage(
//            ccRequest.RequestMethod,
//            @$"{_uriPrefix}/{ccRequest.UriSuffix}{ccRequest.QueryString}");

//        // Calculate UNIX time
//        var epochStart = new DateTime(1970, 01, 01, 0, 0, 0, 0, DateTimeKind.Utc);
//        var timeSpan = DateTime.UtcNow - epochStart;
//        var requestTimeStamp = timeSpan.TotalSeconds.ToString(CultureInfo.InvariantCulture);

//        // headers
//        var headersList = "x-confidentcannabis-timestamp"; // step 4 of 11
//        var headerString = $"x-confidentcannabis-timestamp={requestTimeStamp}"; // step 2 of 11; step 3 of 11

//        // request Method and Path
//        var requestHttpMethod = ccRequest.RequestMethod;

//        var baseString = $@"{requestHttpMethod}/{ccRequest.UriVersion}/{ccRequest.UriSuffix}"; // step 1 of 11

//        var encodedBaseString = Uri.EscapeDataString(baseString);

//        // parameters
//        var paramString = ccRequest.FormParametersList; //BuildParameterList(ccRequest); // step 5 of 11

//        if (!string.IsNullOrEmpty(paramString))
//        {
//            paramString = $"&{paramString}";
//        }

//        paramString += $"&api_key={this._apiKey}"; // step 6 of 11

//        // Creating the raw signature string
//        var signingString = $"{encodedBaseString}&{headerString}{paramString}";

//        var signatureHash = EncryptHashAsString(signingString, _secretKey);
//        var finalSignature = $"CC0-HMAC-SHA256:{headersList}:{signatureHash}";

//        request.Headers.Add("X-ConfidentCannabis-APIKey", _apiKey);
//        request.Headers.Add("X-ConfidentCannabis-Signature", finalSignature);
//        request.Headers.Add("X-ConfidentCannabis-Timestamp", requestTimeStamp);
//        request.Headers.Add("X-Requested-With", "XMLHttpRequest");

//        if (!string.IsNullOrEmpty(ccRequest.FormData) && !string.IsNullOrEmpty(ccRequest.FormDataName))
//        {
//            var content = new MultipartFormDataContent
//            {
//                {
//                    new StringContent(
//                    ccRequest.FormData,
//                    Encoding.UTF8,
//                    "application/json"),
//                    ccRequest.FormDataName
//                }
//            };
//            request.Content = content;
//        }
//        else
//        {
//            request.Content = ccRequest.Content;
//        }

//        // log to console of debugging
//        var absoluteUri = request.RequestUri.AbsoluteUri;
//        Console.WriteLine($@"Request URL: {absoluteUri}");
//        Console.WriteLine($@"baseString: {baseString}");
//        Console.WriteLine($@"encodedBaseString: {encodedBaseString}");
//        Console.WriteLine($"headerString: {headerString}");
//        Console.WriteLine($"paramString: {paramString}");
//        Console.WriteLine($@"signingString: {signingString}");
//        Console.WriteLine($@"finalSignature: {finalSignature}");
//        Console.WriteLine("Headers");

//        foreach (var item in request.Headers)
//        {
//            Console.WriteLine($"\t{item.Key}: {item.Value.FirstOrDefault()}");
//        }

//        return request;
//    }

//    protected virtual async Task<List<string>> ValidateImportCcSamples(string metrcManifestNr,
//        List<CcSampleImport> ccSamples,
//        List<Sample> samples,
//        NCLimsContext ctx)
//    {
//        var errors = new List<string>();
//        try
//        {
//            Guard.Against.NullOrWhiteSpace(metrcManifestNr, $"Null or empty {nameof(metrcManifestNr)}");
//            Guard.Against.NullOrEmpty(ccSamples, $"Null or empty {nameof(ccSamples)}");
//            Guard.Against.NullOrEmpty(samples, $"Null or empty {nameof(samples)}");
//            Guard.Against.Null(ctx, nameof(ctx));

//            var rgx = new Regex(Manifest.MetrcManifestIdRegex);
//            if (!rgx.IsMatch(metrcManifestNr))
//            {
//                errors.Add($"nameof(MetrcManifestId) must be 10 numerical digits");
//                return errors;
//            }

//            var manifestExists = await ctx.Manifests.AsNoTracking()
//                .AnyAsync(m => 
//                    m.MetrcManifestId == metrcManifestNr
//                    && m.LabId == _userDetailService.Lab.Id);
//            if (!manifestExists)
//            {
//                errors.Add($"Manifest Number {metrcManifestNr} does not exist");
//                return errors;
//            }

//            errors.AddRange(await ValidateSamples(ccSamples, samples));
//        }
//        catch (Exception ex)
//        {
//            return errors;
//        }

//        return errors;
//    }

//    private static Task<List<string>> ValidateSamples(
//        List<CcSampleImport> sampleImports,
//        List<Sample> samples)
//    {
//        var errors = new List<string>();

//        var samplesNotInCc = samples.Select(s => s.MetrcPackageNr)
//            .Except(sampleImports.Select(si => si.RegulatorId)).ToList();

//        foreach (var metrcPackageNr in samplesNotInCc)
//        {
//            var sample = samples.Single(s => s.MetrcPackageNr == metrcPackageNr);

//            errors.Add(
//                $"Sample {sample.Id} with Package Number {sample.MetrcPackageNr} is not in Confident Cannabis");
//        }

//        var csvNotInSamples = sampleImports.Select(si => si.RegulatorId)
//            .Except(samples.Select(s => s.MetrcPackageNr)).ToList();

//        foreach (var regulatorId in csvNotInSamples)
//        {
//            var ccSample = sampleImports.Single(s => s.RegulatorId == regulatorId);

//            errors.Add(
//                $"Confident Cannabis Sample {ccSample.SampleId} with Package Number {ccSample.RegulatorId} is not found");
//        }

//        return Task.FromResult(errors);
//    }

//    private static string BytesToString(byte[] b)
//    {
//        var sb = new StringBuilder();

//        for (var i = 0; i < b.Length; i++)
//        {
//            sb.Append(b[i].ToString("x2"));
//        }

//        return sb.ToString();
//    }

//    private static string EncryptHashAsString(string message, string secret)
//    {
//        //https://www.jokecamp.com/blog/examples-of-creating-base64-hashes-using-hmac-sha256-in-different-languages/#csharp
//        secret ??= "";
//        var encoding = new System.Text.ASCIIEncoding();
//        var keyByte = encoding.GetBytes(secret);
//        var messageBytes = encoding.GetBytes(message);

//        using var hmacsha256 = new HMACSHA256(keyByte);
//        var hashmessage = hmacsha256.ComputeHash(messageBytes);

//        var selfParse = BytesToString(hashmessage);

//        return selfParse;
//    }
//}