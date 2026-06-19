using Ardalis.GuardClauses;
using Lims6000.ClientUIApiBusiness.Helper;
using Lims6000.ClientUIApiBusiness.Receiving.Requests;
using Lims6000.ClientUIApiBusiness.Receiving.Responses;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NCLims.Business;
using NCLims.Business.Lims6000;
using NCLims.ConfidentCannabisApi;
using NCLims.Data;
using NCLims.MetrcApi;
using NCLims.Models;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;
using NCLims.Utilities;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Threading.Tasks;
using Telerik.DataSource.Extensions;


namespace Lims6000.ClientUIApiBusiness.Receiving;

public class PackageFlags
{
    public bool Retest { get; set; } = false;
    public bool IsRDTest { get; set; } = false;
}

public interface IMetrcReceivingService
{
    Task<List<MetrcManifestListRs>> GetPendingMetrcManifests(int labId);
    Task<PagedResult<MetrcManifestListRs>> GetPendingMetrcManifestsPaged(int labId, int page, int pageSize);
    Task<MetrcManifestRefreshResult> RefreshMetrcManifests(int labId);
    Task<ManifestSamplesRs> GetMetrcManifestSamples(int transferMetrcId);
    Task<SaveManifestRs> SaveMetrcManifest(SaveManifestRq request);
    Task<ManifestSamplesRs> RefreshMetrcManifest(int transferMetrcId);
    Task<string> ProcessCcOrder(int id);
}

public class MetrcReceivingService : IMetrcReceivingService
{
    private readonly INCLimsContextFactory _ctxFactory;
    private readonly IMetrcApiServiceJwt _metrcApiService;
    private readonly ILabCounterService _counterService;
    private readonly ISodokuService _sodokuService;
    private readonly ICcApiServiceV2 _ccApiServiceV2;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<MetrcReceivingService> _logger;


    public MetrcReceivingService(
        INCLimsContextFactory ctxFactory,
        IMetrcApiServiceJwt metrcApiService,
        ILabCounterService counterService,
        ISodokuService sodokuService,
        ICcApiServiceV2 ccApiServiceV2,
        IWebHostEnvironment env,
        ILogger<MetrcReceivingService> logger)
    {
        _ctxFactory = ctxFactory;
        _metrcApiService = metrcApiService;
        _counterService = counterService;
        _sodokuService = sodokuService;
        _ccApiServiceV2 = ccApiServiceV2;
        _env = env;
        _logger = logger;
    }

    public async Task<List<MetrcManifestListRs>> GetPendingMetrcManifests(int labId)
    {
        await using var ctx = _ctxFactory.Create;

        // Pending manifests: All METRC manifests that are not received yet
        var transferQuery = ctx.TransferMetrc
            .Where(tm => tm.Lab.Id == labId && tm.Status != TransferMetrcStatusEnum.Received)
            .AsNoTracking();

        return await MetrcManifestListRs.FetchMetrcManifestListRs(transferQuery);
    }

    public async Task<PagedResult<MetrcManifestListRs>> GetPendingMetrcManifestsPaged(int labId, int page, int pageSize)
    {
        await using var ctx = _ctxFactory.Create;

        // Pending manifests: All METRC manifests that are not received yet
        var query = ctx.TransferMetrc
            .Where(tm => tm.Lab.Id == labId && tm.Status != TransferMetrcStatusEnum.Received)
            .AsNoTracking();

        var totalCount = await query.CountAsync();

        var transferQuery = query
            .OrderByDescending(tm => tm.CreatedOn)
            .Skip((page - 1) * pageSize)
            .Take(pageSize);

        var items = await MetrcManifestListRs.FetchMetrcManifestListRs(transferQuery);

        return new PagedResult<MetrcManifestListRs>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<MetrcManifestRefreshResult> RefreshMetrcManifests(int labId)
    {
        try
        {
            var response = await _metrcApiService.ProcessTransferData(labId);

            return new MetrcManifestRefreshResult
            {
                Success = response.Success,
                LastRefreshTime = DateTime.Now,
                Message = response.Success
                    ? (response.RecordsCount == 0
                        ? "There are no manifests to receive."
                        : $"{response.RecordsCount} manifests are received.")
                    : string.Join(" ", response.Errors.Select(x => x.Message))
            };
        }
        catch (Exception ex)
        {
            return new MetrcManifestRefreshResult
            {
                Success = false,
                LastRefreshTime = DateTime.Now,
                Message = ex.Message
            };
        }
    }

    public async Task<SaveManifestRs> SaveMetrcManifest(SaveManifestRq request)
    {
        try
        {
            await using var ctx = _ctxFactory.Create;

            // Pre-transaction validation
            if (request.TransferMetrcId <= 0)
            {
                return new SaveManifestRs
                {
                    Success = false,
                    Message = "TransferMetrcId is required",
                    ValidationErrors = new List<string>
                        { "METRC manifest ID must be provided and must be greater than 0" }
                };
            }

            var transferMetrcId = request.TransferMetrcId;
            var transferMetrc = await ctx.TransferMetrc
                .Include(tm => tm.Lab) // Include Lab for StateId
                .Where(tm => tm.Id == transferMetrcId)
                .FirstOrDefaultAsync();

            if (transferMetrc == null)
            {
                return new SaveManifestRs
                {
                    Success = false,
                    Message = "METRC transfer not found",
                    ValidationErrors = new List<string> { "Transfer not found" }
                };
            }

            if (transferMetrc.Status == TransferMetrcStatusEnum.Received)
            {
                return new SaveManifestRs
                {
                    Success = false,
                    Message = "METRC transfer has already been received",
                    ValidationErrors = new List<string> { "Transfer already received" }
                };
            }

            // Check if manifest already exists
            var existingManifest = await ctx.Manifests
                .Where(m => m.MetrcManifestId == request.ManifestNumber && m.LabId == transferMetrc.LabId)
                .FirstOrDefaultAsync();

            if (existingManifest != null)
            {
                return new SaveManifestRs
                {
                    Success = false,
                    Message = "METRC manifest already exists and cannot be created again",
                    ValidationErrors = new List<string>
                        { $"Manifest with METRC ID {transferMetrc.ManifestNumber} already exists" }
                };
            }

            // Validate request data before starting transaction
            var validationErrors =
                await ValidateManifestRequest(request, transferMetrc, ctx, ignoreRequiredValidation: false);
            if (validationErrors.Any())
            {
                return new SaveManifestRs
                {
                    Success = false,
                    Message = "Validation failed",
                    ValidationErrors = validationErrors
                };
            }

            // Start transaction only after all validation passes
            await using var transaction = await ctx.Database.BeginTransactionAsync();
            // Get lab's StateId for manifest creation
            var labStateId = await ctx.Labs
                .Where(l => l.Id == transferMetrc.LabId)
                .Select(l => l.StateId)
                .FirstOrDefaultAsync();

            // Generate unique lab manifest number using counter service
            var labManifestId = _counterService.IncrementAndReturnNewValue(
                transferMetrc.LabId,
                LabCounterService.LabCounters.ManifestNr,
                1);

            // Handle CC ID padding for all samples
            foreach (var sampleRequest in request.Samples)
            {
                if (!string.IsNullOrEmpty(sampleRequest.ConfidentCannabisId) &&
                    sampleRequest.ConfidentCannabisId.Length > 0 &&
                    sampleRequest.ConfidentCannabisId.Length < 4)
                {
                    sampleRequest.ConfidentCannabisId = sampleRequest.ConfidentCannabisId.PadLeft(4, '0');
                }
            }

            // Create new manifest from METRC transfer data
            var manifest = request.ProjectToManifest(transferMetrc, labManifestId, labStateId);

            // Set manifest CC ID if provided
            if (!string.IsNullOrEmpty(request.ConfidentCannabisId))
            {
                manifest.ConfidentCannabisId = request.ConfidentCannabisId;

                // Combine manifest CC ID with sample CC IDs
                foreach (var sampleRequest in request.Samples)
                {
                    if (!string.IsNullOrEmpty(sampleRequest.ConfidentCannabisId))
                    {
                        sampleRequest.ConfidentCannabisId =
                            $"{request.ConfidentCannabisId}.{sampleRequest.ConfidentCannabisId}";
                    }
                }
            }

            // Find ClientStateLicense based on shipper license number
            var clientLicense = await ctx.ClientStateLicenses
                .Where(csl => csl.LicenseNumber == transferMetrc.ShipperFacilityLicenseNumber)
                .FirstOrDefaultAsync();

            if (clientLicense != null)
            {
                manifest.ClientStateLicenseId = clientLicense.Id;
            }

            // Add manifest to context
            ctx.Manifests.Add(manifest);
            await ctx.SaveChangesAsync(); // Save to get manifest ID

            // Create samples from request data
            var warnings = await ProcessMetrcPackages(ctx, manifest, request, transferMetrc);

            // Mark transfer as received
            transferMetrc.Status = TransferMetrcStatusEnum.Received;
            transferMetrc.ManifestId = manifest.Id;

            await ctx.SaveChangesAsync();

            // Commit transaction on success
            await transaction.CommitAsync();

            // Build response message based on warnings
            string message;
            if (warnings.Any())
            {
                message = $"METRC manifest created successfully with {warnings.Count} warning(s). " +
                    "Some assays could not be created due to missing SOPs.";
            }
            else
            {
                message = "METRC manifest created and received successfully";
            }

            return new SaveManifestRs
            {
                Success = true,
                ManifestId = manifest.Id,
                Message = message,
                Warnings = warnings
            };
        }
        catch (Exception ex)
        {
            // Transaction will be automatically rolled back when disposed
            _logger.LogError(ex, "Failed to save METRC manifest. TransferMetrcId: {TransferMetrcId}, ManifestNumber: {ManifestNumber}",
                request.TransferMetrcId, request.ManifestNumber);

            return new SaveManifestRs
            {
                Success = false,
                Message = "Failed to save manifest. Please check your data and try again. If the problem persists, contact support.",
                ValidationErrors = new List<string> { "An unexpected error occurred while saving the manifest. Please try again or contact support if the issue continues." }
            };
        }
    }

    private async Task<List<string>> ProcessMetrcPackages(NCLimsContext ctx, Manifest manifest, SaveManifestRq request,
        TransferMetrc transferMetrc)
    {
        var allWarnings = new List<string>();

        if (request.Samples == null || !request.Samples.Any())
            return allWarnings;

        foreach (var requestSample in request.Samples)
        {
            var sample = await CreateSample(manifest, requestSample, transferMetrc, ctx);
            ctx.Samples.Add(sample);

            var warnings = await CreateSampleAssays(ctx, sample, requestSample, transferMetrc);
            allWarnings.AddRange(warnings);
        }

        return allWarnings;
    }

    private async Task<Sample> CreateSample(Manifest manifest, SaveManifestSampleRq requestSample,
        TransferMetrc transferMetrc, NCLimsContext ctx)
    {
        var sample = requestSample.ProjectToSample(manifest, transferMetrc);

        var manifestSampleTypeId = await RetrieveManifestSampleTypeIdNew(requestSample, manifest, ctx);
        if (manifestSampleTypeId <= 0)
            throw new InvalidOperationException("ManifestSampleTypeId cannot be null");

        sample.ManifestSampleTypeId = manifestSampleTypeId;
        // Generate unique lab sample number
        sample.LabSampleNr = _counterService.IncrementAndReturnNewValue(
            transferMetrc.LabId,
            LabCounterService.LabCounters.SampleNr,
            1);

        return sample;
    }

    public async Task<int> RetrieveManifestSampleTypeIdNew(SaveManifestSampleRq sample, Manifest manifest,
        NCLimsContext ctx)
    {
        Guard.Against.Null(ctx, $"Missing ( '{nameof(NCLimsContext)}'");

        // If the user already selected a Sample Type, use it
        if (sample.SampleTypeId.HasValue && sample.SampleTypeId.Value > 0)
        {
            return sample.SampleTypeId.Value;
        }

        // Otherwise, try to look up the default from Sodoku configuration
        var itemType = await ctx.ItemCategories
            .Where(i =>
                i.Id == sample.ItemCategoryId)
            .Select(l => l.ItemType)
            .SingleOrDefaultAsync();

        var clientStateLicense = await ctx.ClientStateLicenses
            .Where(i =>
                i.Id == manifest.ClientStateLicenseId)
            .Include(csl => csl.ClientLicenseType)
            .SingleAsync();

        Guard.Against.Null(itemType, $"Missing ItemType");

        var testCategoryId = sample.TestCategoryId;

        var query = ctx.DefaultManifestSampleTypes.AsNoTracking().Where(dmst => dmst.LabId == manifest.LabId);
        var defaultManifestSampleType = _sodokuService.DynamicRowsQuery(query, itemType.Id, sample.ItemCategoryId,
            testCategoryId, clientStateLicense.ClientLicenseTypeId,
            clientStateLicense.ClientLicenseType.ClientLicenseCategoryId, sample.PotencyCategoryId, sample.Inhaled,
            sample.Solvent, sample.Retest, null, DateTime.UtcNow).FirstOrDefault();

        Guard.Against.Null(defaultManifestSampleType, $"Missing Default Sample Type");

        return defaultManifestSampleType.Id;
    }

    private async Task<List<string>> CreateSampleAssays(NCLimsContext ctx, Sample sample, SaveManifestSampleRq requestSample,
        TransferMetrc transferMetrc)
    {
        var warnings = new List<string>();

        if (requestSample.Assays == null || !requestSample.Assays.Any(a => a.IsSelected))
            return warnings;

        foreach (var assayRq in requestSample.Assays.Where(a => a.IsSelected))
        {
            var assay = await ctx.Assays
                .Where(a => a.Id == assayRq.AssayId && a.LabId == transferMetrc.LabId)
                .FirstOrDefaultAsync();

            if (assay != null)
            {
                ctx.Attach(assay);

                // Get SOPs from request or query defaults
                int? prepBatchSopId = assayRq.PrepBatchSopId;
                int? analyticalBatchSopId = assayRq.AnalyticalBatchSopId;

                // If SOPs not provided in request, try to find defaults
                if (!prepBatchSopId.HasValue || !analyticalBatchSopId.HasValue)
                {
                    var defaultSops = await GetDefaultSopsForAssay(assay.Id, ctx);

                    if (!prepBatchSopId.HasValue)
                    {
                        prepBatchSopId = defaultSops.PrepBatchSopId;
                    }

                    if (!analyticalBatchSopId.HasValue)
                    {
                        analyticalBatchSopId = defaultSops.AnalyticalBatchSopId;
                    }

                    // If still no SOPs available, add warning and skip this assay
                    if (!prepBatchSopId.HasValue || !analyticalBatchSopId.HasValue)
                    {
                        warnings.Add($"Sample {requestSample.MetrcPackageNr}: {assay.Name} was not added - missing required SOPs. " +
                            "Please configure default SOPs for this assay or contact your administrator.");
                        continue;
                    }
                }

                var sampleAssay = CreateSampleAssay(sample, assay, assayRq, requestSample.TestCategoryId, prepBatchSopId.Value,
                    analyticalBatchSopId.Value);

                // Create AssayRequest if rush or deadlines are specified
                if (assayRq.Rush || assayRq.FinalReportingDue.HasValue || assayRq.GoalDue.HasValue)
                {
                    var assayRequest = new AssayRequest
                    {
                        SampleAssay = sampleAssay,
                        Rush = assayRq.Rush,
                        NeededBy = assayRq.FinalReportingDue ?? DateTime.Now.AddDays(3),
                        GoalDue = assayRq.GoalDue,
                        ManifestSampleTypeId = sample.ManifestSampleTypeId.Value,
                        NumberOfReplicates = 1,
                        FromManifest = true,
                        RequestedOn = DateTime.Now,
                        Active = true,
                        Deleted = false
                    };
                    sampleAssay.AssayRequests.Add(assayRequest);
                }

                // Create analytes for the assay based on the AnalyticalBatchSop
                var analyticalBatchSopAnalytes = await ctx.AnalyticalBatchSopAnalytes
                    .Where(absa => absa.AnalyticalBatchSopId == sampleAssay.AnalyticalBatchSopId)
                    .Include(absa => absa.Analyte)
                    .OrderBy(absa => absa.AnalystDisplayOrder ?? 999)
                    .ThenBy(absa => absa.Analyte.Name)
                    .ToListAsync();

                // Create SampleAnalyteReportableResult for each analyte in the SOP
                foreach (var sopAnalyte in analyticalBatchSopAnalytes)
                {
                    var sampleAnalyteResult = new SampleAnalyteReportableResult
                    {
                        AnalyteId = sopAnalyte.AnalyteId,
                        SampleAssay = sampleAssay,
                        DisplayOrder = sopAnalyte.AnalystDisplayOrder,
                        Active = true,
                        Deleted = false
                    };
                    sampleAssay.SampleAnalyteReportableResults.Add(sampleAnalyteResult);
                }

                sample.SampleAssays.Add(sampleAssay);

                // Update potency analytes for new assay
                await UpdatePotencyAnalytes(sampleAssay, assayRq.PotencyAnalytes, ctx);
            }
        }

        return warnings;
    }

    private SampleAssay CreateSampleAssay(Sample sample, Assay assay, SaveAssayRq assayRq, int? testCategoryId, int prepBatchSopId,
        int analyticalBatchSopId)
    {
        return new SampleAssay
        {
            SampleId = sample.Id,
            Sample = sample,
            AssayId = assay.Id,
            Assay = assay,
            PrepBatchSopId = prepBatchSopId,
            AnalyticalBatchSopId = analyticalBatchSopId,
            TestCategoryId = testCategoryId,
            Active = true,
            Deleted = false
        };
    }

    private async Task UpdatePotencyAnalytes(SampleAssay sampleAssay, List<SavePotencyAnalyteRq> potencyAnalytes, NCLimsContext ctx)
    {
        // Skip potency updates if no potency analytes are provided
        if (potencyAnalytes == null || !potencyAnalytes.Any())
        {
            return;
        }

        // Only update potency for POT assays (POTF for Flower, POTP for PP, etc.)
        var assay = await ctx.Assays.Where(a => a.Id == sampleAssay.AssayId).FirstOrDefaultAsync();
        if (assay?.Slug == null || (!assay.Slug.StartsWith("POT") && !assay.Slug.Contains("CANNAB")))
        {
            return;
        }

        // First, clear all existing potency targets for this assay (to handle deletions)
        foreach (var existingResult in sampleAssay.SampleAnalyteReportableResults.Where(r => r.Active && !r.Deleted))
        {
            existingResult.PotencyTargetLow = null;
            existingResult.PotencyTargetHigh = null;
            existingResult.PotencyTargetDifference = null;
        }

        // Now set the potency targets that are provided
        foreach (var potencyAnalyte in potencyAnalytes)
        {
            var sampleAnalyteResult = sampleAssay.SampleAnalyteReportableResults
                .FirstOrDefault(spa => spa.AnalyteId == potencyAnalyte.AnalyteId && spa.Active && !spa.Deleted);

            // Create new SampleAnalyteReportableResult if it doesn't exist
            if (sampleAnalyteResult == null)
            {
                sampleAnalyteResult = new SampleAnalyteReportableResult
                {
                    SampleAssay = sampleAssay, // Use navigation property instead of ID (ID may be 0 for new entities)
                    AnalyteId = potencyAnalyte.AnalyteId,
                    Active = true,
                    Deleted = false
                };
                sampleAssay.SampleAnalyteReportableResults.Add(sampleAnalyteResult);
            }

            // Convert Target/Range pattern to database values (same logic as existing manifest system)
            if (potencyAnalyte.Target.HasValue)
            {
                // Target mode: both Low and High get the same value
                sampleAnalyteResult.PotencyTargetLow = (float)potencyAnalyte.Target.Value;
                sampleAnalyteResult.PotencyTargetHigh = (float)potencyAnalyte.Target.Value;
            }
            else if (potencyAnalyte.Low.HasValue && potencyAnalyte.High.HasValue)
            {
                // Range mode: Low and High get different values
                sampleAnalyteResult.PotencyTargetLow = (float)potencyAnalyte.Low.Value;
                sampleAnalyteResult.PotencyTargetHigh = (float)potencyAnalyte.High.Value;
            }
            else
            {
                // Clear values if neither Target nor Range is provided
                sampleAnalyteResult.PotencyTargetLow = null;
                sampleAnalyteResult.PotencyTargetHigh = null;
            }

            // Update difference (if needed for calculations)
            if (sampleAnalyteResult.PotencyTargetLow.HasValue && sampleAnalyteResult.PotencyTargetHigh.HasValue)
            {
                sampleAnalyteResult.PotencyTargetDifference = (float)Math.Abs(sampleAnalyteResult.PotencyTargetHigh.Value - sampleAnalyteResult.PotencyTargetLow.Value);
            }
            else
            {
                sampleAnalyteResult.PotencyTargetDifference = null;
            }

            // Update off-target flag
            sampleAnalyteResult.PotencyOffTarget = potencyAnalyte.PotencyOffTarget;
        }
    }

    /// <summary>
    /// Normalizes METRC weight unit names to match our frontend dropdown values
    /// </summary>
    private static string NormalizeWeightUnit(string metrcUnit)
    {
        if (string.IsNullOrEmpty(metrcUnit))
            return null;

        return metrcUnit.ToLower() switch
        {
            "grams" or "gram" => "g",
            "milligrams" or "milligram" => "mg",
            "kilograms" or "kilogram" => "kg",
            "ounces" or "ounce" => "oz",
            "pounds" or "pound" => "lb",
            "each" => "each",
            // Already normalized
            "g" or "mg" or "kg" or "oz" or "lb" => metrcUnit.ToLower(),
            _ => metrcUnit // Return as-is if unknown
        };
    }

    private async Task<(int? PrepBatchSopId, int? AnalyticalBatchSopId)> GetDefaultSopsForAssay(int assayId,
        NCLimsContext ctx)
    {
        // Try to find the most commonly used SOPs for this assay
        // by looking at existing SampleAssays for this assay
        var mostCommonSops = await ctx.SampleAssays
            .Where(sa => sa.AssayId == assayId && sa.Active && !sa.Deleted)
            .GroupBy(sa => new { sa.PrepBatchSopId, sa.AnalyticalBatchSopId })
            .Select(g => new
            {
                g.Key.PrepBatchSopId,
                g.Key.AnalyticalBatchSopId,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .FirstOrDefaultAsync();

        if (mostCommonSops != null)
        {
            return (mostCommonSops.PrepBatchSopId, mostCommonSops.AnalyticalBatchSopId);
        }

        // If no existing samples, no defaults available
        return (null, null);
    }

//        public async Task<ManifestSamplesRs> GetMetrcManifestSamples(int transferMetrcId)
//        {
//            try
//            {
//                await using var ctx = _ctxFactory.Create;

//                // Get transfer with NoTracking projection
//                var transferMetrc = await ctx.TransferMetrc
//                    .Include(tm => tm.Lab) // Include Lab for StateId
//                    .Where(tm => tm.Id == transferMetrcId)
//                    .AsNoTracking()
//                    .FirstOrDefaultAsync();

//                if (transferMetrc == null)
//                    return null;

//                // Get packages using projection pattern
//                var packages = await ctx.TransferPackagesMetrc
//                    .Include(tp => tp.RequiredLabTestBatches)
//                    .Where(tp => tp.TransferMetrcId == transferMetrc.Id)
//                    .OrderBy(tp => tp.SortOrder)
//                    .ProjectToTransferPackageInfoRs()
//                    .AsNoTracking()
//                    .ToListAsync();

//                // Get client information using projection
//                var clientLicense = await ctx.ClientStateLicenses
//                    .Where(c => c.LicenseNumber == transferMetrc.ShipperFacilityLicenseNumber)
//                    .Select(c => new
//                    {
//                        ClientName = c.Client.Name,
//                        c.LicenseNumber
//                    })
//                    .AsNoTracking()
//                    .FirstOrDefaultAsync();

//                var clientName = clientLicense?.ClientName ?? transferMetrc.ShipperFacilityName;

//                // Get available panels using base Panel model
//                var allPanels = await ctx.Panels
//                    .Where(p => p.LabId == transferMetrc.LabId && p.Active && !p.Deleted && p.PanelType != Panel.PanelTypes.Composite)
//                    .AsNoTracking()
//                    .ToListAsync();

//                var result = transferMetrc.ProjectToManifestSamplesRs(clientName);

//                // Populate samples with processing logic
//                for (int index = 0; index < packages.Count; index++)
//                {
//                    var package = packages[index];

//                    // Create a mutable object to track flags that get modified during processing
//                    var packageFlags = new PackageFlags();
//                    var assays = await GetSelectedPanels(allPanels, package.LabTests, transferMetrc.LabId, package.ProductCategoryName, packageFlags, ctx);

//                    // Process METRC test name to get proper test category
//                    var metrcTestName = package.LabTests.FirstOrDefault()?.LabTestBatchName;
//                    var processedTestCategory = await ProcessMetrcTestNameToTestCategory(metrcTestName, package.ProductCategoryName, transferMetrc.LabId, ctx);

//                    // Get the TestCategoryId from database if we have a test category name
//                    int testCategoryId = 0;
//                    if (!string.IsNullOrEmpty(processedTestCategory))
//                    {
//                        testCategoryId = await ctx.TestCategory
//                            .Where(tc => tc.Name == processedTestCategory && tc.StateId == transferMetrc.Lab.StateId)
//                            .Select(tc => tc.Id)
//                            .FirstOrDefaultAsync();
//                    }

//                    // Get the ItemCategoryId from database 
//                    int itemCategoryId = 0;
//                    if (!string.IsNullOrEmpty(package.ProductCategoryName))
//                    {
//                        itemCategoryId = await ctx.ItemCategories
//                            .Where(ic => ic.Name == package.ProductCategoryName && ic.ItemType.StateId == transferMetrc.Lab.StateId)
//                            .Select(ic => ic.Id)
//                            .FirstOrDefaultAsync();
//                    }

//                    var sample = new ManifestSampleRs
//                    {
//                        SampleId = package.PackageId,
//                        SampleNumber = index + 1,
//                        DisplayName = $"#{index + 1} Package - {package.PackageLabel}",
//                        MetrcPackageNr = package.PackageLabel,
//                        ProductName = package.ProductName,
//                        ItemCategory = package.ProductCategoryName,
//                        ItemCategoryId = itemCategoryId,
//                        Strain = package.ItemStrainName,
//                        Notes = null,
//                        ValidationError = null,
//                        HasError = false,
//                        IsSelected = index == 0,

//                        ConfidentCannabisId = null,
//                        SourcePackage = package.SourcePackageLabels,
//                        TestCategory = processedTestCategory,
//                        TestCategoryId = testCategoryId,

//                        Retest = packageFlags.Retest,
//                        Rush = false,

//                        // Shipping and weight information from METRC package data
//                        ShippedQuantity = !string.IsNullOrEmpty(package.ShippedQuantity) && decimal.TryParse(package.ShippedQuantity, out var shipped) ? shipped : (decimal?)null,
//                        ShippedUnit = package.ShippedUnitOfMeasureName,
//                        SourcePackageQuantity = package.OriginalPackageQuantity.HasValue ? (decimal?)package.OriginalPackageQuantity.Value : null,
//                        SourcePackageUnit = package.ReceivedUnitOfMeasureName,
//                        GrossWeight = !string.IsNullOrEmpty(package.ItemUnitWeight) && decimal.TryParse(package.ItemUnitWeight, out var weight) ? weight : (decimal?)null,
//                        GrossWeightUnit = package.ShippedUnitOfMeasureName,
//                        Assays = assays
//                    };

//                    result.Samples.Add(sample);
//                }

//                return result;
//            }
//            catch (Exception)
//            {
//                return null;
//            }
//        }

//        private async Task<List<AssayDeadlineInfo>> GetSelectedPanels(
//            List<Panel> allPanels,
//            List<RequiredLabTestBatch> labTests,
//            int labId,
//            string productCategoryName,
//            PackageFlags packageData,
//            NCLimsContext ctx)
//        {
//            var selectedPanelIds = new HashSet<int>();

//            // Process each METRC required test
//            foreach (var labTest in labTests)
//            {
//                if (string.IsNullOrEmpty(labTest.LabTestBatchName))
//                    continue;

//                await MarkTestsAsSelected(labTest.LabTestBatchName, productCategoryName, ctx, labId, selectedPanelIds, packageData);
//            }

//            // Create AssayDeadlineInfo objects with proper selection status
//            return allPanels.Select(panel =>
//            {
//                bool isSelected = selectedPanelIds.Contains(panel.Id);
//                return panel.ProjectToAssayDeadlineInfo(isSelected);
//            }).ToList();
//        }

//        private async Task MarkTestsAsSelected(string labTestBatchName, string productCategoryName, NCLimsContext ctx, int labId, HashSet<int> selectedPanelIds, dynamic packageData)
//        {
//            // Follow the exact same logic as SetTestsAndPanelsAsPerMetrc method
//            string testName = "";
//            string testCategoryName = "";
//            bool isRDTests = false;
//            bool isAdditionalTests = false;

//            // Handle all METRC test prefixes (same as lines 383-411 in MetrcSamples)
//            if (labTestBatchName.Contains("Additional Tests"))
//            {
//                isAdditionalTests = true;
//                var data = labTestBatchName.Split("-");
//                testName = data.Length > 1 ? data[1].Trim() : labTestBatchName.Trim();
//                testCategoryName = "Additional Tests";
//            }
//            else if (labTestBatchName.Contains("R&D Testing"))
//            {
//                isRDTests = true;
//                testName = labTestBatchName.Split("R&D Testing")[1].Replace("-", "").Trim();
//                testCategoryName = "Research/Development";
//            }
//            else if (labTestBatchName == "Retest Batch")
//            {
//                // Set retest flag and skip panel selection
//                packageData.Retest = true;
//                return;
//            }
//            else if (labTestBatchName.Contains("Retest -"))
//            {
//                packageData.Retest = true;
//                testName = labTestBatchName.Split("Retest")[1].Replace("-", "").Trim();
//                isAdditionalTests = true;
//            }
//            else
//            {
//                testName = labTestBatchName.Trim();
//                testCategoryName = testName;
//            }

//            // Set IsRDTest flag
//            packageData.IsRDTest = isRDTests;

//            // Apply exact same mappings as MetrcSamples
//            if (testName == "Metals")
//            {
//                testName = "Heavy Metals";
//            }
//            else if (testName == "Potency" || testName.Contains("Potency"))
//            {
//                // Get state info for ItemCategory lookup
//                var stateId = await ctx.Labs
//                    .Where(l => l.Id == labId)
//                    .Select(l => l.StateId)
//                    .FirstOrDefaultAsync();

//                var itemType = await ctx.ItemCategories
//                    .Include(x => x.ItemType)
//                    .Where(x => x.Name == productCategoryName && x.ItemType.StateId == stateId)
//                    .Select(x => x.ItemType.Name)
//                    .FirstOrDefaultAsync();

//                if (itemType == "Plant")
//                    testName = "Cannabinoids Flower";
//                else if (itemType == "Non-Plant")
//                    testName = "Cannabinoids PP";
//            }

//            // Find the panel and select it
//            var parentPanel = await ctx.Panels
//                .Where(p => p.Name == testName && p.LabId == labId)
//                .FirstOrDefaultAsync();

//            if (parentPanel != null)
//            {
//                // Add parent panel
//                selectedPanelIds.Add(parentPanel.Id);

//                // Get child panel IDs
//                var childPanelIds = await ctx.PanelPanels
//                    .Where(p => p.ParentPanelId == parentPanel.Id)
//                    .Select(x => x.ChildPanelId)
//                    .ToListAsync();

//                // Add child panels
//                foreach (var childId in childPanelIds)
//                {
//                    selectedPanelIds.Add(childId);
//                }

//                // Special Ohio DPM logic
//                var stateAbbr = await ctx.Labs
//                    .Where(l => l.Id == labId)
//                    .Select(l => l.State.Abbreviation)
//                    .FirstOrDefaultAsync();

//                if (stateAbbr == SlugConstants.States.OHIO)
//                {
//                    // Check if this test corresponds to "Dispensary Plant Material" test category
//                    var dpmTestCategory = SlugConstants.TestCategories.DPM;
//                    var isDpmTest = string.Equals(labTestBatchName?.Trim(), dpmTestCategory.Trim(), StringComparison.OrdinalIgnoreCase);

//                    if (isDpmTest)
//                    {
//                        // Auto-select Terpenes panel for Ohio DPM
//                        var terpsPanel = await ctx.Panels
//                            .Where(p => p.Slug == SlugConstants.Panels.TERPENES && p.LabId == labId)
//                            .FirstOrDefaultAsync();

//                        if (terpsPanel != null)
//                        {
//                            selectedPanelIds.Add(terpsPanel.Id);
//                        }
//                    }
//                }
//            }
//        }
//        private async Task<string> ProcessMetrcTestNameToTestCategory(string metrcTestName, string productCategoryName, int labId, NCLimsContext ctx)
//        {
//            if (string.IsNullOrEmpty(metrcTestName))
//                return null;

//            string testName = "";
//            string testCategoryName = "";
//            bool isRDTests = false;
//            bool isAdditionalTests = false;

//            // Process METRC test name using EXACT same logic as MetrcSamplesCb (lines 383-424)
//            if (metrcTestName.Contains("Additional Tests"))
//            {
//                isAdditionalTests = true;
//                var data = metrcTestName.Split("-");
//                testName = data.Length > 1 ? data[1].Trim() : metrcTestName.Trim();
//                testCategoryName = "Additional Tests";
//            }
//            else if (metrcTestName.Contains("R&D Testing"))
//            {
//                isRDTests = true;
//                testName = metrcTestName.Split("R&D Testing")[1].Replace("-", "").Trim();
//                testCategoryName = "Research/Development";
//            }
//            else if (metrcTestName == "Retest Batch")
//            {
//                // Handle retest case - return null (no test category)
//                return null;
//            }
//            else if (metrcTestName.Contains("Retest -"))
//            {
//                // Note: This sets retest flag but still processes the test name
//                testName = metrcTestName.Split("Retest")[1].Replace("-", "").Trim();
//                isAdditionalTests = true;
//            }
//            else
//            {
//                testName = metrcTestName.Trim();
//                testCategoryName = testName; // KEY: testCategoryName = testName (line 410 in original)
//            }

//            // Apply test name mappings (same as MetrcSamplesCb lines 413-424)
//            if (testName == "Metals")
//            {
//                testName = "Heavy Metals";
//            }
//            else if (testName == "Potency" || testName.Contains("Potency"))
//            {
//                // Get state info for ItemCategory lookup (EXACT same logic as original)
//                var stateId = await ctx.Labs
//                    .Where(l => l.Id == labId)
//                    .Select(l => l.StateId)
//                    .FirstOrDefaultAsync();

//                var itemType = await ctx.ItemCategories
//                    .Include(x => x.ItemType)
//                    .Where(x => x.Name == productCategoryName && x.ItemType.StateId == stateId)
//                    .Select(x => x.ItemType.Name)
//                    .FirstOrDefaultAsync();

//                if (itemType == "Plant")
//                {
//                    testName = "Cannabinoids Flower";
//                }
//                else if (itemType == "Non-Plant")
//                {
//                    testName = "Cannabinoids PP";
//                    // Same here - testCategoryName stays as "Potency"
//                }
//                // If neither Plant nor Non-Plant, testCategoryName stays as "Potency"
//            }

//            if (isAdditionalTests)
//                return null;

//            return testCategoryName;
//        }

    private async Task<List<string>> ValidateManifestRequest(SaveManifestRq request, TransferMetrc transferMetrc, NCLimsContext ctx, bool ignoreRequiredValidation = false)
    {
        ResetValidation(request);

        var requiredFieldErrors = ignoreRequiredValidation ? new List<string>() : ValidateRequiredFields(request);
        var manifestErrors = await ValidateManifest(request, transferMetrc);
        var sampleErrors = await ValidateUniquePackageNumbers(request, transferMetrc, ctx);
        var ccIdsErrors = ValidateCcIds(request);
        var potencyErrors = await ValidatePotencyCategory(request, transferMetrc, ctx);
        var itemcategoryErrors = await ValidateItemCategory(request, transferMetrc, ctx);
        var testCategoryErrors = await ValidateTestCategory(request, transferMetrc, ctx);
        var potencyTargetErrors = ValidatePotencyTarget(request);
        var shippedQtyErrors = ValidateSampleShippedQty(request);
        var esMicrobialErrors = await ValidateEarlyStartRequiresMicrobials(request, transferMetrc, ctx);

        return requiredFieldErrors
            .Union(sampleErrors)
            .Union(ccIdsErrors)
            .Union(potencyErrors)
            .Union(itemcategoryErrors)
            .Union(testCategoryErrors)
            .Union(potencyTargetErrors)
            .Union(shippedQtyErrors)
            .Union(esMicrobialErrors)
            .Where(x => !string.IsNullOrEmpty(x))
            .ToList();
    }

    private void ResetValidation(SaveManifestRq request)
    {
        if (request?.Samples != null)
        {
            foreach (var sample in request.Samples)
            {
                // Reset validation errors (equivalent to original ValidationError = "")
                // In API, validation errors are collected and returned rather than stored
            }
        }
    }
    private async Task<List<string>> ValidateManifest(SaveManifestRq request, TransferMetrc transferMetrc)
    {
        await using var ctx = _ctxFactory.Create;

        var errors = new List<string>();

        var duplicateMetrcManifestId = await ctx.Manifests
            .SingleOrDefaultAsync(m =>
                m.Id != 0 // For new manifests, use 0 as the ID since they don't exist yet
                && m.MetrcManifestId == request.ManifestNumber
                && m.StateId == transferMetrc.Lab.StateId);
        if (duplicateMetrcManifestId != null)
            errors.Add($"Metrc Manifest Id {request.ManifestNumber} already assigned to other manifest");

        var duplicateManifest = await ctx.Manifests
            .SingleOrDefaultAsync(m =>
                m.Id != 0 // For new manifests, use 0 as the ID since they don't exist yet
                && (!string.IsNullOrEmpty(request.ConfidentCannabisId)
                    && m.ConfidentCannabisId == request.ConfidentCannabisId));

        if (duplicateManifest != null)
            errors.Add($"Confident Cannabis Order Id {request.ConfidentCannabisId} already exists in Metric Manifest #{duplicateManifest.MetrcManifestId}");

        return errors;
    }

    private List<string> ValidateRequiredFields(SaveManifestRq request)
    {
        var errors = new List<string>();

        if (request.Samples?.Any() == true)
        {
            foreach (var sample in request.Samples)
            {
                // Custom validation for required fields
                if (sample.ItemCategoryId <= 0)
                {
                    errors.Add($"#{sample.MetrcPackageNr} Sample - ItemCategoryId is required");
                }

                if (!sample.TestCategoryId.HasValue)
                {
                    errors.Add($"#{sample.MetrcPackageNr} Sample - TestCategoryId is required");
                }

                // Run standard validation for other fields
                var validationResults = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
                var context = new System.ComponentModel.DataAnnotations.ValidationContext(sample);
                var isValid = System.ComponentModel.DataAnnotations.Validator.TryValidateObject(sample, context, validationResults, validateAllProperties: true);

                if (!isValid)
                {
                    foreach (var error in validationResults)
                    {
                        // Skip the Required attribute errors we're handling manually
                        if (!error.ErrorMessage.Contains("ItemCategoryId is required") &&
                            !error.ErrorMessage.Contains("TestCategoryId is required"))
                        {
                            errors.Add($"#{sample.MetrcPackageNr} Sample - {error.ErrorMessage}");
                        }
                    }
                }
            }
        }

        return errors;
    }

    private async Task<List<string>> ValidateUniquePackageNumbers(SaveManifestRq request, TransferMetrc transferMetrc, NCLimsContext ctx)
    {
        var errors = new List<string>();

        if (request.Samples?.Any() != true)
            return errors;

        // Find cases in what we are committing where package numbers are duplicated
        var groupsWithDuplicatePackageNumbers = request.Samples
            .GroupBy(s => s.MetrcPackageNr)
            .Where(s => s.Skip(1).Any())
            .ToArray();

        var messagesForSamplesWithDuplicatePackageNumbers = groupsWithDuplicatePackageNumbers
            .SelectMany(sg => sg.Select(s => $"Sample #{s.MetrcPackageNr} has a duplicate MetrcPackageNr {s.MetrcPackageNr}"))
            .Take(10)
            .ToList();

        if (messagesForSamplesWithDuplicatePackageNumbers.Any())
            return messagesForSamplesWithDuplicatePackageNumbers;

        // Find cases where some package numbers in what we are committing are already used in other manifests
        var packageNumbersToBeCommitted = request.Samples.Select(s => s.MetrcPackageNr).ToArray();
        var foreignSamplesInDbUsingPackageNumbersToBeCommitted = await ctx.Samples
            .Where(s => packageNumbersToBeCommitted.Contains(s.MetrcPackageNr)
                     && s.LabId == transferMetrc.LabId
                     && s.Active && !s.Deleted) // Only active, non-deleted samples
            .Select(s => new { s.Manifest.MetrcManifestId, s.MetrcPackageNr, s.LabSampleNr })
            .ToListAsync();

        var duplicatePackageNumberWithExistingMessages = (from proposedSample in request.Samples
                                                          join foreignSample in foreignSamplesInDbUsingPackageNumbersToBeCommitted
                                                          on proposedSample.MetrcPackageNr equals foreignSample.MetrcPackageNr
                                                          select $"MetrcPackageNr in sample {proposedSample.MetrcPackageNr} has same Metrc Package Id as existing sample {foreignSample.LabSampleNr} in manifest {foreignSample.MetrcManifestId}")
            .ToList();

        return duplicatePackageNumberWithExistingMessages;
    }

    private List<string> ValidateCcIds(SaveManifestRq request)
    {
        var errors = new List<string>();

        if (request.Samples?.Any() != true)
            return errors;

        var groupsWithCcIds = request.Samples
            .Where(s => s.ConfidentCannabisId != "" && s.ConfidentCannabisId != null)
            .GroupBy(s => s.ConfidentCannabisId)
            .Where(s => s.Skip(1).Any())
            .ToArray();

        var messagesForDuplicateCcIds = groupsWithCcIds
            .SelectMany(sg => sg.Select(s => $"Confident Cannabis Id {s.ConfidentCannabisId} already exists in sample #{s.MetrcPackageNr}"))
            .Take(10)
            .ToList();

        return messagesForDuplicateCcIds;
    }

    private async Task<List<string>> ValidatePotencyCategory(SaveManifestRq request, TransferMetrc transferMetrc, NCLimsContext ctx)
    {
        var errors = new List<string>();

        if (request.Samples?.Any() != true)
            return errors;

        // Get valid item categories that contain "Infused" for this validation
        var infusedItemCategoryIds = await ctx.ItemCategories
            .Where(ic => ic.Name.Contains("Infused"))
            .Select(ic => ic.Id)
            .ToListAsync();

        foreach (var sample in request.Samples)
        {
            // Check if sample's item category is an infused product
            bool isInfusedProduct = sample.ItemCategoryId > 0 && infusedItemCategoryIds.Contains(sample.ItemCategoryId);

            if (isInfusedProduct && !sample.PotencyCategoryId.HasValue)
            {
                errors.Add($"#{sample.MetrcPackageNr} Sample must have Potency category selected");
            }
        }

        return errors;
    }

    private async Task<List<string>> ValidateItemCategory(SaveManifestRq request, TransferMetrc transferMetrc, NCLimsContext ctx)
    {
        var errors = new List<string>();

        if (request.Samples?.Any() != true)
            return errors;

        // Get valid item categories for the lab's state
        var labStateId = await ctx.Labs
            .Where(l => l.Id == transferMetrc.LabId)
            .Select(l => l.StateId)
            .FirstOrDefaultAsync();

        var validItemCategoryIds = await ctx.ItemCategories
            .Where(ic => ic.ItemType.StateId == labStateId)
            .Select(ic => ic.Id)
            .ToListAsync();

        foreach (var sample in request.Samples)
        {
            // Validate ItemCategoryId 
            if (sample.ItemCategoryId > 0 && !validItemCategoryIds.Contains(sample.ItemCategoryId))
            {
                errors.Add($"#{sample.MetrcPackageNr} Sample has invalid item category ID '{sample.ItemCategoryId}'.");
            }
        }

        return errors;
    }

    private async Task<List<string>> ValidateTestCategory(SaveManifestRq request, TransferMetrc transferMetrc, NCLimsContext ctx)
    {
        var errors = new List<string>();

        if (request.Samples?.Any() != true)
            return errors;

        // Get valid test categories for the lab's state
        var labStateId = await ctx.Labs
            .Where(l => l.Id == transferMetrc.LabId)
            .Select(l => l.StateId)
            .FirstOrDefaultAsync();

        var validTestCategoryIds = await ctx.TestCategory
            .Where(tc => tc.StateId == labStateId)
            .Select(tc => tc.Id)
            .ToListAsync();

        foreach (var sample in request.Samples)
        {
            // Validate TestCategoryId if provided
            if (sample.TestCategoryId.HasValue && !validTestCategoryIds.Contains(sample.TestCategoryId.Value))
            {
                errors.Add($"#{sample.MetrcPackageNr} Sample has invalid test category ID '{sample.TestCategoryId.Value}'.");
            }
        }

        return errors;
    }

    private List<string> ValidatePotencyTarget(SaveManifestRq request)
    {
        var errors = new List<string>();

        if (request.Samples?.Any() != true)
            return errors;

        foreach (var sample in request.Samples)
        {
            if (sample.Assays?.Any() == true)
            {
                foreach (var assay in sample.Assays.Where(a => a.IsSelected))
                {
                    if (assay.PotencyAnalytes?.Any() == true)
                    {
                        foreach (var potencyAnalyte in assay.PotencyAnalytes)
                        {
                            // Either target or range can be entered, not both
                            if (potencyAnalyte.Target.HasValue && (potencyAnalyte.Low.HasValue || potencyAnalyte.High.HasValue))
                            {
                                var analyteDisplay = !string.IsNullOrEmpty(potencyAnalyte.AnalyteCas) ? potencyAnalyte.AnalyteCas : $"Analyte {potencyAnalyte.AnalyteId}";
                                errors.Add($"Either {analyteDisplay} Potency Target or Range can be entered in sample #{sample.MetrcPackageNr}");
                            }

                            // Validate range: Low cannot be higher than High
                            if (!potencyAnalyte.Target.HasValue && potencyAnalyte.Low.HasValue && potencyAnalyte.High.HasValue && potencyAnalyte.Low > potencyAnalyte.High)
                            {
                                var analyteDisplay = !string.IsNullOrEmpty(potencyAnalyte.AnalyteCas) ? potencyAnalyte.AnalyteCas : $"Analyte {potencyAnalyte.AnalyteId}";
                                errors.Add($"{analyteDisplay} Potency Target Low cannot be higher than High in sample #{sample.MetrcPackageNr}");
                            }
                        }
                    }
                }
            }
        }

        return errors;
    }

    private List<string> ValidateSampleShippedQty(SaveManifestRq request)
    {
        var errors = new List<string>();

        if (request.Samples?.Any() != true)
            return errors;

        foreach (var sample in request.Samples)
        {
            var shippedQty = sample.ShippedQuantity;
            var originalQty = sample.SourcePackageQuantity;

            if (originalQty.HasValue && shippedQty.HasValue)
            {
                var minAllowed = 0.005m * originalQty.Value; // 0.5% of original quantity

                if (shippedQty.Value < minAllowed)
                {
                    errors.Add($"#{sample.MetrcPackageNr} Sample - Shipped Qty must be at least 0.5% of Original Package Quantity.");
                }
            }
        }

        return errors;
    }

    private async Task<List<string>> ValidateEarlyStartRequiresMicrobials(SaveManifestRq request, TransferMetrc transferMetrc, NCLimsContext ctx)
    {
        var errors = new List<string>();

        if (request.Samples?.Any() != true)
            return errors;

        // This validation is only for Ohio - check lab's state
        var labState = await ctx.Labs
            .Where(l => l.Id == transferMetrc.LabId)
            .Select(l => l.State.Abbreviation)
            .FirstOrDefaultAsync();

        if (labState != SlugConstants.States.OHIO)
            return errors;

        // Get Microbials assay ID for this lab
        var microbialsAssayId = await ctx.Assays
            .Where(a => a.Slug == SlugConstants.Assays.MICROBIALS && a.LabId == transferMetrc.LabId)
            .Select(a => a.Id)
            .FirstOrDefaultAsync();

        foreach (var sample in request.Samples)
        {
            if (sample.Assays?.Any() == true)
            {
                bool anyEarlyStartSelected = sample.Assays.Any(a => a.IsSelected && HasEarlyStartProperty(a));

                var microbialsAssay = sample.Assays.FirstOrDefault(a =>
                    a.IsSelected && a.AssayId == microbialsAssayId);

                bool microbialsEarlyStartChecked = microbialsAssay != null && HasEarlyStartProperty(microbialsAssay);

                if (anyEarlyStartSelected && !microbialsEarlyStartChecked)
                {
                    var errorMsg = "If Early Start is enabled, Microbials must also have Early Start selected.";
                    errors.Add(errorMsg);
                }
            }
        }

        return errors;
    }

    private bool HasEarlyStartProperty(SaveAssayRq assay)
    {
        return false; // Placeholder - implement based on actual early start property
    }

    public async Task<ManifestSamplesRs> GetMetrcManifestSamples(int transferMetrcId)
    {
        try
        {
            await using var ctx = _ctxFactory.Create;

            // Get transfer with NoTracking projection
            var transferMetrc = await ctx.TransferMetrc
                .Include(tm => tm.Lab) // Include Lab for StateId
                .Where(tm => tm.Id == transferMetrcId)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (transferMetrc == null)
                return null;

            // Get packages using projection pattern
            var packages = await ctx.TransferPackagesMetrc
                .Include(tp => tp.RequiredLabTestBatches)
                .Where(tp => tp.TransferMetrcId == transferMetrc.Id)
                .OrderBy(tp => tp.SortOrder)
                .ProjectToTransferPackageInfoRs()
                .AsNoTracking()
                .ToListAsync();

            // Get client information using projection
            var clientLicense = await ctx.ClientStateLicenses
                .Where(c => c.LicenseNumber == transferMetrc.ShipperFacilityLicenseNumber)
                .Select(c => new
                {
                    ClientName = c.Client.Name,
                    c.LicenseNumber
                })
                .AsNoTracking()
                .FirstOrDefaultAsync();

            var clientName = clientLicense?.ClientName ?? transferMetrc.ShipperFacilityName;

            // Get available assays (converted from panels)
            var allAssays = await ctx.Assays
                .Where(a => a.LabId == transferMetrc.LabId && a.Active && !a.Deleted)
                .AsNoTracking()
                .ToListAsync();

            var result = transferMetrc.ProjectToManifestSamplesRs(clientName);

            // Populate samples with processing logic
            for (int index = 0; index < packages.Count; index++)
            {
                var package = packages[index];

                // Create a mutable object to track flags that get modified during processing
                var packageFlags = new PackageFlags();
                var assays = await GetSelectedAssays(allAssays, package.LabTests, transferMetrc.LabId, package.ProductCategoryName, packageFlags, ctx);

                // Process METRC test name to get proper test category
                var metrcTestName = package.LabTests.FirstOrDefault()?.LabTestBatchName;
                var processedTestCategory = await ProcessMetrcTestNameToTestCategory(metrcTestName, package.ProductCategoryName, transferMetrc.LabId, ctx);

                // Get the TestCategoryId from database if we have a test category name
                int testCategoryId = 0;
                if (!string.IsNullOrEmpty(processedTestCategory))
                {
                    testCategoryId = await ctx.TestCategory
                        .Where(tc => tc.Name == processedTestCategory && tc.StateId == transferMetrc.Lab.StateId)
                        .Select(tc => tc.Id)
                        .FirstOrDefaultAsync();
                }

                // Get the ItemCategoryId from database
                int itemCategoryId = 0;
                if (!string.IsNullOrEmpty(package.ProductCategoryName))
                {
                    itemCategoryId = await ctx.ItemCategories
                        .Where(ic => ic.Name == package.ProductCategoryName && ic.ItemType.StateId == transferMetrc.Lab.StateId)
                        .Select(ic => ic.Id)
                        .FirstOrDefaultAsync();
                }

                var sample = new ManifestSampleRs
                {
                    SampleId = package.PackageId,
                    SampleNumber = index + 1,
                    DisplayName = $"#{index + 1} Package - {package.PackageLabel}",
                    MetrcPackageNr = package.PackageLabel,
                    ProductName = package.ProductName,
                    ItemCategory = package.ProductCategoryName,
                    ItemCategoryId = itemCategoryId,
                    Strain = package.ItemStrainName,
                    Notes = null,
                    ValidationError = null,
                    HasError = false,
                    IsSelected = index == 0,

                    ConfidentCannabisId = null,
                    SourcePackage = package.SourcePackageLabels,
                    TestCategory = processedTestCategory,
                    TestCategoryId = testCategoryId,

                    Retest = packageFlags.Retest,
                    Rush = false,

                    // Shipping and weight information from METRC package data
                    ShippedQuantity = !string.IsNullOrEmpty(package.ShippedQuantity) && decimal.TryParse(package.ShippedQuantity, out var shipped) ? shipped : (decimal?)null,
                    ShippedUnit = NormalizeWeightUnit(package.ShippedUnitOfMeasureName),
                    SourcePackageQuantity = package.OriginalPackageQuantity.HasValue ? (decimal?)package.OriginalPackageQuantity.Value : null,
                    SourcePackageUnit = NormalizeWeightUnit(package.ReceivedUnitOfMeasureName),
                    GrossWeight = !string.IsNullOrEmpty(package.ItemUnitWeight) && decimal.TryParse(package.ItemUnitWeight, out var weight) ? weight : (decimal?)null,
                    GrossWeightUnit = NormalizeWeightUnit(package.ShippedUnitOfMeasureName),
                    Assays = assays
                };

                result.Samples.Add(sample);
            }

            return result;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private async Task<List<AssayDeadlineInfo>> GetSelectedAssays(
        List<Assay> allAssays,
        List<RequiredLabTestBatch> labTests,
        int labId,
        string productCategoryName,
        PackageFlags packageData,
        NCLimsContext ctx)
    {
        var selectedAssayIds = new HashSet<int>();

        // Process each METRC required test
        foreach (var labTest in labTests)
        {
            if (string.IsNullOrEmpty(labTest.LabTestBatchName))
                continue;

            await MarkTestsAsSelected(labTest.LabTestBatchName, productCategoryName, ctx, labId, selectedAssayIds, packageData);
        }

        // Create AssayDeadlineInfo objects with proper selection status
        return allAssays.Select(assay =>
        {
            bool isSelected = selectedAssayIds.Contains(assay.Id);
            return assay.ProjectToAssayDeadlineInfo(isSelected);
        }).ToList();
    }

    private async Task MarkTestsAsSelected(string labTestBatchName, string productCategoryName, NCLimsContext ctx, int labId, HashSet<int> selectedAssayIds, dynamic packageData)
    {
        // Follow the exact same logic as SetTestsAndPanelsAsPerMetrc method
        string testName = "";
        string testCategoryName = "";
        bool isRDTests = false;
        bool isAdditionalTests = false;

        // Handle all METRC test prefixes (same as lines 383-411 in MetrcSamples)
        if (labTestBatchName.Contains("Additional Tests"))
        {
            isAdditionalTests = true;
            var data = labTestBatchName.Split("-");
            testName = data.Length > 1 ? data[1].Trim() : labTestBatchName.Trim();
            testCategoryName = "Additional Tests";
        }
        else if (labTestBatchName.Contains("R&D Testing"))
        {
            isRDTests = true;
            testName = labTestBatchName.Split("R&D Testing")[1].Replace("-", "").Trim();
            testCategoryName = "Research/Development";
        }
        else if (labTestBatchName == "Retest Batch")
        {
            // Set retest flag and skip assay selection
            packageData.Retest = true;
            return;
        }
        else if (labTestBatchName.Contains("Retest -"))
        {
            packageData.Retest = true;
            testName = labTestBatchName.Split("Retest")[1].Replace("-", "").Trim();
            isAdditionalTests = true;
        }
        else
        {
            testName = labTestBatchName.Trim();
            testCategoryName = testName;
        }

        // Set IsRDTest flag
        packageData.IsRDTest = isRDTests;

        // Apply exact same mappings as MetrcSamples
        if (testName == "Metals")
        {
            testName = "Heavy Metals";
        }
        else if (testName == "Potency" || testName.Contains("Potency"))
        {
            // Get state info for ItemCategory lookup
            var stateId = await ctx.Labs
                .Where(l => l.Id == labId)
                .Select(l => l.StateId)
                .FirstOrDefaultAsync();

            var itemType = await ctx.ItemCategories
                .Include(x => x.ItemType)
                .Where(x => x.Name == productCategoryName && x.ItemType.StateId == stateId)
                .Select(x => x.ItemType.Name)
                .FirstOrDefaultAsync();

            if (itemType == "Plant")
                testName = "Cannabinoids Flower";
            else if (itemType == "Non-Plant")
                testName = "Cannabinoids PP";
        }

        // Find the assay and select it (converted from panel logic)
        var parentAssay = await ctx.Assays
            .Where(a => a.Name == testName && a.LabId == labId)
            .FirstOrDefaultAsync();

        if (parentAssay != null)
        {
            // Add parent assay
            selectedAssayIds.Add(parentAssay.Id);

            // Note: Assay model doesn't have parent-child relationships like Panel did
            // If composite assays are needed, that logic would go here

            // Special Ohio DPM logic
            var stateAbbr = await ctx.Labs
                .Where(l => l.Id == labId)
                .Select(l => l.State.Abbreviation)
                .FirstOrDefaultAsync();

            if (stateAbbr == SlugConstants.States.OHIO)
            {
                // Check if this test corresponds to "Dispensary Plant Material" test category
                var dpmTestCategory = SlugConstants.TestCategories.DPM;
                var isDpmTest = string.Equals(labTestBatchName?.Trim(), dpmTestCategory.Trim(), StringComparison.OrdinalIgnoreCase);

                if (isDpmTest)
                {
                    // Auto-select Terpenes assay for Ohio DPM
                    var terpsAssay = await ctx.Assays
                        .Where(a => a.Slug == SlugConstants.Assays.TERPENES && a.LabId == labId)
                        .FirstOrDefaultAsync();

                    if (terpsAssay != null)
                    {
                        selectedAssayIds.Add(terpsAssay.Id);
                    }
                }
            }
        }
    }

    private async Task<string> ProcessMetrcTestNameToTestCategory(string metrcTestName, string productCategoryName, int labId, NCLimsContext ctx)
    {
        if (string.IsNullOrEmpty(metrcTestName))
            return null;

        string testName = "";
        string testCategoryName = "";
        bool isRDTests = false;
        bool isAdditionalTests = false;

        // Process METRC test name using EXACT same logic as MetrcSamplesCb (lines 383-424)
        if (metrcTestName.Contains("Additional Tests"))
        {
            isAdditionalTests = true;
            var data = metrcTestName.Split("-");
            testName = data.Length > 1 ? data[1].Trim() : metrcTestName.Trim();
            testCategoryName = "Additional Tests";
        }
        else if (metrcTestName.Contains("R&D Testing"))
        {
            isRDTests = true;
            testName = metrcTestName.Split("R&D Testing")[1].Replace("-", "").Trim();
            testCategoryName = "Research/Development";
        }
        else if (metrcTestName == "Retest Batch")
        {
            // Handle retest case - return null (no test category)
            return null;
        }
        else if (metrcTestName.Contains("Retest -"))
        {
            // Note: This sets retest flag but still processes the test name
            testName = metrcTestName.Split("Retest")[1].Replace("-", "").Trim();
            isAdditionalTests = true;
        }
        else
        {
            testName = metrcTestName.Trim();
            testCategoryName = testName; // KEY: testCategoryName = testName (line 410 in original)
        }

        // Apply test name mappings (same as MetrcSamplesCb lines 413-424)
        if (testName == "Metals")
        {
            testName = "Heavy Metals";
        }
        else if (testName == "Potency" || testName.Contains("Potency"))
        {
            // Get state info for ItemCategory lookup (EXACT same logic as original)
            var stateId = await ctx.Labs
                .Where(l => l.Id == labId)
                .Select(l => l.StateId)
                .FirstOrDefaultAsync();

            var itemType = await ctx.ItemCategories
                .Include(x => x.ItemType)
                .Where(x => x.Name == productCategoryName && x.ItemType.StateId == stateId)
                .Select(x => x.ItemType.Name)
                .FirstOrDefaultAsync();

            if (itemType == "Plant")
            {
                testName = "Cannabinoids Flower";
            }
            else if (itemType == "Non-Plant")
            {
                testName = "Cannabinoids PP";
                // Same here - testCategoryName stays as "Potency"
            }
            // If neither Plant nor Non-Plant, testCategoryName stays as "Potency"
        }

        if (isAdditionalTests)
            return null;

        return testCategoryName;
    }

    public async Task<ManifestSamplesRs> RefreshMetrcManifest(int transferMetrcId)
    {
        var response = await _metrcApiService.RefreshManifest(transferMetrcId);

        if (response.Success)
        {
            // After successful refresh, return the updated manifest samples data
            return await GetMetrcManifestSamples(transferMetrcId);
        }
        else
        {
            // Throw exception with error details for controller to handle
            var errorMessage = response.Errors?.Any() == true
                ? string.Join("; ", response.Errors.Select(e => e.Message))
                : "Failed to refresh manifest";
            throw new InvalidOperationException(errorMessage);
        }
    }

    public async Task<string> ProcessCcOrder(int id)
    {
        await using var ctx = _ctxFactory.Create;

        // Get the TransferMetrc data
        var transferMetrc = await ctx.TransferMetrc
            .Include(tm => tm.Lab)
            .ThenInclude(l => l.LabLicenses)
            .Where(tm => tm.Id == id)
            .FirstOrDefaultAsync();

        if (transferMetrc == null)
        {
            throw new Exception("TransferMetrc not found");
        }

        var labId = transferMetrc.LabId;
        var license = await GetLicense(ctx, transferMetrc);

        if (!_env.IsProduction() && license.Client.Name != "Rope-A-Dope" && license.Client.CcClientId != 23665) // ensuring no CC generation for real client
        {
            throw new Exception("This client is not allowed to process CC orders");
        }

        var itemCategories = await GetItemCategoriesForCcOrder(ctx, labId);
        var assays = await GetAssaysForCcOrder(ctx, labId);
        var testCategories = await GetTestCategoriesForCcOrder(ctx, labId);

        var errors = await ValidateDataForCCOrder(ctx, transferMetrc, license, itemCategories, assays, testCategories);
        if (errors.Count > 0)
        {
            var error = string.Join(", ", errors);
            throw new Exception(error);
        }

        var order = await CreateCCOrder(ctx, transferMetrc, license, assays, itemCategories, testCategories);
        return order;
    }

    private async Task<List<ItemCategory>> GetItemCategoriesForCcOrder(NCLimsContext ctx, int labId)
    {
        // Get the lab to find its state
        var lab = await ctx.Labs.FirstOrDefaultAsync(l => l.Id == labId);
        if (lab == null) return new List<ItemCategory>();

        return await ctx.ItemCategories
            .Include(ic => ic.SampleType)
            .ThenInclude(st => st.SampleCategory)
            .Where(ic => ic.StateId == lab.StateId)
            .ToListAsync();
    }

    private async Task<List<Assay>> GetAssaysForCcOrder(NCLimsContext ctx, int labId)
    {
        return await ctx.Assays
            .Where(a => a.LabId == labId)
            .ToListAsync();
    }

    private async Task<List<TestCategory>> GetTestCategoriesForCcOrder(NCLimsContext ctx, int labId)
    {
        // Get the lab to find its state
        var lab = await ctx.Labs.FirstOrDefaultAsync(l => l.Id == labId);
        if (lab == null) return new List<TestCategory>();

        return await ctx.TestCategory
            .Where(tc => tc.StateId == lab.StateId)
            .ToListAsync();
    }

    private async Task<List<string>> ValidateDataForCCOrder(NCLimsContext ctx, TransferMetrc transferMetrc, ClientStateLicense license, List<ItemCategory> itemCategories, List<Assay> assays, List<TestCategory> testCategories)
    {
        var errors = new List<string>();

        var ccLicenseIdError = license?.CCLicenseId == null ? "CC License Id is missing for this client." : "";
        errors.Add(ccLicenseIdError);

        var ccClientIdError = license?.Client?.CcClientId == null ? "CC Client Id is missing for this client." : "";
        errors.Add(ccClientIdError);

        var ccClientPrimaryAddressIdError = license?.Client?.CcPrimaryAddressId == null ? "CC Client Primary Address Id is missing for this client." : "";
        errors.Add(ccClientPrimaryAddressIdError);

        // Get packages with required test batches
        var packages = await ctx.TransferPackagesMetrc
            .Include(tp => tp.RequiredLabTestBatches)
            .Where(tp => tp.TransferMetrcId == transferMetrc.Id)
            .ToListAsync();

        foreach (var package in packages)
        {
            // Get the selected test category equivalent for the package (non-voluntary, selected)
            var selectedTestCategory = GetSelectedTestCategoryForPackage(package);

            // Iterate through RequiredLabTestBatches (equivalent to package.Tests.Where(t => t.IsSelected))
            foreach (var labTestBatch in package.RequiredLabTestBatches)
            {
                var assay = assays.FirstOrDefault(a => a.Name == labTestBatch.LabTestBatchName);
                if (assay != null)
                {
                    // For METRC transfers, check test category has CC test package ID
                    if (selectedTestCategory != null && selectedTestCategory.Name != "Research/Development")
                    {
                        var testPackageIdError = testCategories.Where(tc => tc.Name == selectedTestCategory.Name && tc.CcTestPackageId == null).Select(tc => $"CC Test Package Id is missing for {tc.Name}").SingleOrDefault();
                        errors.Add(testPackageIdError);
                    }
                }
            }

            var itemCategory = itemCategories.FirstOrDefault(c => c.Name == package.ProductCategoryName);
            var sampleTypeError = itemCategory?.SampleType == null ? $"CC Sample Type Id is missing for Sample {package.PackageLabel}" : "";
            errors.Add(sampleTypeError);
        }

        return errors.Where(error => !string.IsNullOrEmpty(error)).ToList();
    }

    private TestCategory GetSelectedTestCategoryForPackage(TransferPackageMetrc package)
    {
        // Equivalent to: package.TestCategories.SingleOrDefault(t => !VoluntaryTestCategories.Contains(t.Name) && t.IsSelected)
        // For METRC packages, find non-voluntary test categories from the required lab test batches
        var voluntaryTestCategories = new List<string> { "Voluntary Testing - Terpenes (Plant Material)", "Voluntary Testing - Terpenes (Processed Products)" };

        foreach (var labTestBatch in package.RequiredLabTestBatches)
        {
            var testCategoryName = GetTestCategoryForAssay(labTestBatch.LabTestBatchName);
            if (!voluntaryTestCategories.Contains(testCategoryName))
            {
                return new TestCategory { Name = testCategoryName };
            }
        }
        return null;
    }

    private string GetTestCategoryForAssay(string labTestBatchName)
    {
        // Handle special prefixes to determine test category
        if (labTestBatchName.Contains("R&D Testing"))
        {
            return "Research/Development";
        }
        else if (labTestBatchName.Contains("Additional Tests"))
        {
            var parts = labTestBatchName.Split('-');
            return parts.Length > 1 ? parts[1].Trim() : labTestBatchName;
        }
        else
        {
            return labTestBatchName.Trim();
        }
    }

    private async Task<string> CreateCCOrder(NCLimsContext ctx, TransferMetrc transferMetrc, ClientStateLicense license, List<Assay> assays, List<ItemCategory> itemCategories, List<TestCategory> testCategories)
    {
        // Get the transfer packages with RequiredLabTestBatches
        var packages = await ctx.TransferPackagesMetrc
            .Include(tp => tp.RequiredLabTestBatches)
            .Where(tp => tp.TransferMetrcId == transferMetrc.Id)
            .ToListAsync();

        // Create request model using factory method
        var ccOrderRequest = CcOrderRq.FromTransferMetrc(transferMetrc, license, packages, assays, itemCategories, testCategories);

        // Convert to external API format and call CC API
        var ccLabOrder = ccOrderRequest.ToCcLabOrder();

        var ccOrder = await _ccApiServiceV2.PostOrder(JsonConvert.SerializeObject(ccLabOrder), transferMetrc.LabId);

        if (ccOrder == null || string.IsNullOrEmpty(ccOrder.Id))
        {
            throw new Exception("CC API call failed - no order ID returned");
        }

        return ccOrder.Id;
    }

//        public async Task<ManifestSamplesRs> RefreshMetrcManifest(int transferMetrcId)
//        {
//            var response = await _metrcApiService.RefreshManifest(transferMetrcId);

//            if (response.Success)
//            {
//                // After successful refresh, return the updated manifest samples data
//                return await GetMetrcManifestSamples(transferMetrcId);
//            }
//            else
//            {
//                // Throw exception with error details for controller to handle
//                var errorMessage = response.Errors?.Any() == true
//                    ? string.Join("; ", response.Errors.Select(e => e.Message))
//                    : "Failed to refresh manifest";
//                throw new InvalidOperationException(errorMessage);
//            }
//        }

//        public async Task<string> ProcessCcOrder(int id)
//        {
//            await using var ctx = _ctxFactory.Create;

//            // Get the TransferMetrc data
//            var transferMetrc = await ctx.TransferMetrc
//                .Include(tm => tm.Lab)
//                .ThenInclude(l => l.LabLicenses)
//                .Where(tm => tm.Id == id)
//                .FirstOrDefaultAsync();

//            if (transferMetrc == null)
//            {
//                throw new Exception("TransferMetrc not found");
//            }

//            var labId = transferMetrc.LabId;
//            var license = await GetLicense(ctx, transferMetrc);

//            if (!_env.IsProduction() && license.Client.Name != "Rope-A-Dope" && license.Client.CcClientId != 23665) // ensuring no CC generation for real client
//            {
//                throw new Exception("This client is not allowed to process CC orders");
//            }

//            var itemCategories = await GetItemCategoriesForCcOrder(ctx, labId);
//            var panels = await GetPanelsForCcOrder(ctx, labId);
//            var testCategories = await GetTestCategoriesForCcOrder(ctx, labId);

//            var errors = await ValidateDataForCCOrder(ctx, transferMetrc, license, itemCategories, panels, testCategories);
//            if (errors.Count > 0)
//            {
//                var error = string.Join(", ", errors);
//                throw new Exception(error);
//            }

//            var order = await CreateCCOrder(ctx, transferMetrc, license, panels, itemCategories, testCategories);
//            return order;
//        }

//        private async Task<List<ItemCategory>> GetItemCategoriesForCcOrder(NCLimsContext ctx, int labId)
//        {
//            // Get the lab to find its state
//            var lab = await ctx.Labs.FirstOrDefaultAsync(l => l.Id == labId);
//            if (lab == null) return new List<ItemCategory>();

//            return await ctx.ItemCategories
//                .Include(ic => ic.SampleType)
//                .ThenInclude(st => st.SampleCategory)
//                .Where(ic => ic.StateId == lab.StateId)
//                .ToListAsync();
//        }

//        private async Task<List<Panel>> GetPanelsForCcOrder(NCLimsContext ctx, int labId)
//        {
//            return await ctx.Panels
//                .Where(p => p.LabId == labId)
//                .ToListAsync();
//        }

//        private async Task<List<TestCategory>> GetTestCategoriesForCcOrder(NCLimsContext ctx, int labId)
//        {
//            // Get the lab to find its state
//            var lab = await ctx.Labs.FirstOrDefaultAsync(l => l.Id == labId);
//            if (lab == null) return new List<TestCategory>();

//            return await ctx.TestCategory
//                .Where(tc => tc.StateId == lab.StateId)
//                .ToListAsync();
//        }

//        private async Task<List<string>> ValidateDataForCCOrder(NCLimsContext ctx, TransferMetrc transferMetrc, ClientStateLicense license, List<ItemCategory> itemCategories, List<Panel> panels, List<TestCategory> testCategories)
//        {
//            var errors = new List<string>();

//            var ccLicenseIdError = license?.CCLicenseId == null ? "CC License Id is missing for this client." : "";
//            errors.Add(ccLicenseIdError);

//            var ccClientIdError = license?.Client?.CcClientId == null ? "CC Client Id is missing for this client." : "";
//            errors.Add(ccClientIdError);

//            var ccClientPrimaryAddressIdError = license?.Client?.CcPrimaryAddressId == null ? "CC Client Primary Address Id is missing for this client." : "";
//            errors.Add(ccClientPrimaryAddressIdError);

//            // Get packages with required test batches
//            var packages = await ctx.TransferPackagesMetrc
//                .Include(tp => tp.RequiredLabTestBatches)
//                .Where(tp => tp.TransferMetrcId == transferMetrc.Id)
//                .ToListAsync();

//            foreach (var package in packages)
//            {
//                // Get the selected test category equivalent for the package (non-voluntary, selected)
//                var selectedTestCategory = GetSelectedTestCategoryForPackage(package);

//                // Iterate through RequiredLabTestBatches (equivalent to package.Tests.Where(t => t.IsSelected))
//                foreach (var labTestBatch in package.RequiredLabTestBatches)
//                {
//                    var panel = panels.FirstOrDefault(p => p.Name == labTestBatch.LabTestBatchName);
//                    if (panel != null)
//                    {
//                        // For METRC transfers, panels in RequiredLabTestBatches are not disabled (equivalent to !panel.IsDisabled)
//                        if (selectedTestCategory == null || selectedTestCategory?.Name == "Research/Development" || true)
//                        {
//                            var testPackageIdError = panels.Where(p => p.Id == panel.Id && p.CcTestPackageId == null).Select(p => $"CC Test Package Id is missing for {p.Name}").SingleOrDefault();
//                            errors.Add(testPackageIdError);
//                        }
//                        else
//                        {
//                            var testPackageIdError = testCategories.Where(p => p.Name == selectedTestCategory.Name && p.CcTestPackageId == null).Select(p => $"CC Test Package Id is missing for {p.Name}").SingleOrDefault();
//                            errors.Add(testPackageIdError);
//                        }
//                    }
//                }

//                var itemCategory = itemCategories.FirstOrDefault(c => c.Name == package.ProductCategoryName);
//                var sampleTypeError = itemCategory?.SampleType == null ? $"CC Sample Type Id is missing for Sample {package.PackageLabel}" : "";
//                errors.Add(sampleTypeError);
//            }

//            return errors.Where(error => !string.IsNullOrEmpty(error)).ToList();
//        }

//        private TestCategory GetSelectedTestCategoryForPackage(TransferPackageMetrc package)
//        {
//            // Equivalent to: package.TestCategories.SingleOrDefault(t => !VoluntaryTestCategories.Contains(t.Name) && t.IsSelected)
//            // For METRC packages, find non-voluntary test categories from the required lab test batches
//            var voluntaryTestCategories = new List<string> { "Voluntary Testing - Terpenes (Plant Material)", "Voluntary Testing - Terpenes (Processed Products)" };

//            foreach (var labTestBatch in package.RequiredLabTestBatches)
//            {
//                var testCategoryName = GetTestCategoryForPanel(labTestBatch.LabTestBatchName);
//                if (!voluntaryTestCategories.Contains(testCategoryName))
//                {
//                    return new TestCategory { Name = testCategoryName };
//                }
//            }
//            return null;
//        }


//        private string GetTestCategoryForPanel(string labTestBatchName)
//        {
//            // Handle special prefixes to determine test category
//            if (labTestBatchName.Contains("R&D Testing"))
//            {
//                return "Research/Development";
//            }
//            else if (labTestBatchName.Contains("Additional Tests"))
//            {
//                var parts = labTestBatchName.Split('-');
//                return parts.Length > 1 ? parts[1].Trim() : labTestBatchName;
//            }
//            else
//            {
//                return labTestBatchName.Trim();
//            }
//        }

//        private async Task<string> CreateCCOrder(NCLimsContext ctx, TransferMetrc transferMetrc, ClientStateLicense license, List<Panel> panels, List<ItemCategory> itemCategories, List<TestCategory> testCategories)
//        {

//            // Get the transfer packages with RequiredLabTestBatches
//            var packages = await ctx.TransferPackagesMetrc
//                .Include(tp => tp.RequiredLabTestBatches)
//                .Where(tp => tp.TransferMetrcId == transferMetrc.Id)
//                .ToListAsync();

//            // Create request model using factory method
//            var ccOrderRequest = CcOrderRq.FromTransferMetrc(transferMetrc, license, packages, panels, itemCategories, testCategories);

//            // Convert to external API format and call CC API
//            var ccLabOrder = ccOrderRequest.ToCcLabOrder();

//            var ccOrder = await _ccApiServiceV2.PostOrder(JsonConvert.SerializeObject(ccLabOrder), transferMetrc.LabId);

//            if (ccOrder == null || string.IsNullOrEmpty(ccOrder.Id))
//            {
//                throw new Exception("CC API call failed - no order ID returned");
//            }

//            // Return just the CC Order ID
//            return ccOrder.Id;
//        }


    private async Task<ClientStateLicense> GetLicense(NCLimsContext ctx, TransferMetrc transferMetrc)
    {
        var license = await ctx.ClientStateLicenses
            .Include(c => c.Client)
            .ThenInclude(c => c.Lab)
            .ThenInclude(c => c.LabLicenses)
            .Include(c => c.ClientLicenseType)
            .ThenInclude(clt => clt.ClientLicenseCategory)
            .Where(c => c.LicenseNumber == transferMetrc.ShipperFacilityLicenseNumber)
            .FirstOrDefaultAsync();

        return license;
    }

//    }
}
