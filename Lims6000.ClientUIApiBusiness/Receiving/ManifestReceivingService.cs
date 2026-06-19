using Lims6000.ClientUIApiBusiness.Admin;
using Lims6000.ClientUIApiBusiness.Helper;
using Lims6000.ClientUIApiBusiness.Receiving.Requests;
using Lims6000.ClientUIApiBusiness.Receiving.Responses;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using EntityState = Microsoft.EntityFrameworkCore.EntityState;
using System.Linq;
using NCLims.Business;
using NCLims.ConfidentCannabisApi;
using NCLims.Data;
using NCLims.Models;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using static NCLims.Models.Sample;
using TestCategory = NCLims.Models.TestCategory;

namespace Lims6000.ClientUIApiBusiness.Receiving
{
    public interface IManifestReceivingService
    {
        Task<List<MetrcManifestListRs>> GetActiveManifests(int labId);
        Task<PagedResult<MetrcManifestListRs>> GetActiveManifestsPaged(int labId, int page, int pageSize);
        Task<List<MetrcManifestListRs>> GetHistoryManifests(int labId);
        Task<PagedResult<MetrcManifestListRs>> GetHistoryManifestsPaged(int labId, int page, int pageSize);
        Task<ManifestSamplesRs> GetManifestSamples(int manifestId, int labId);
        Task<SaveManifestRs> SaveManifest(SaveManifestRq request);
        Task<List<AssayAnalyteRs>> GetAssayAnalytes(int assayId);
        Task<List<TestCategoryRs>> GetTestCategories(int labId);
        Task<List<AssayBasicRs>> GetAssaysByTestCategory(int testCategoryId, int labId);
        Task<ManifestNumberValidationRs> ValidateManifestNumber(int? manifestId, string metrcManifestId, int labId);
        Task<PackageNumberValidationRs> ValidatePackageNumber(int? sampleId, string metrcPackageNr, int labId);
        Task<List<SampleTypeRs>> GetSampleTypes(int labId);
        Task<DateTime> CalculateDeadline(int? testCategoryId, List<int?> assayIds, int labId, bool hasAdditionalTests);
        Task<List<ItemCategoryRs>> GetItemCategories(int labId);
        Task<string> ProcessCcOrder(int id);
    }

    public class ManifestReceivingService : IManifestReceivingService
    {
        private readonly INCLimsContextFactory _ctxFactory;
        private readonly ILabTimeService _labTimeService;
        private readonly ICcApiServiceV2 _ccApiServiceV2;
        private readonly IWebHostEnvironment _env;


        public ManifestReceivingService(INCLimsContextFactory ctxFactory, ILabTimeService labTimeService, ICcApiServiceV2 ccApiServiceV2, IWebHostEnvironment env)
        {
            _ctxFactory = ctxFactory;
            _labTimeService = labTimeService;
            _ccApiServiceV2 = ccApiServiceV2;
            _env = env;
        }

        public async Task<List<MetrcManifestListRs>> GetActiveManifests(int labId)
        {
            await using var ctx = _ctxFactory.Create;

            // Active manifests: Received within past 30 days
            var thirtyDaysAgo = DateTime.Now.AddDays(-30);
            var manifestQuery = ctx.Manifests
                .Where(m => m.LabId == labId
                         && m.ReceivedOn >= thirtyDaysAgo)
                .AsNoTracking();

            return await MetrcManifestListRs.FetchFromManifests(manifestQuery);
        }

        public async Task<PagedResult<MetrcManifestListRs>> GetActiveManifestsPaged(int labId, int page, int pageSize)
        {
            await using var ctx = _ctxFactory.Create;

            // Active manifests: Received within past 30 days
            var thirtyDaysAgo = DateTime.Now.AddDays(-30);
            var query = ctx.Manifests
                .Where(m => m.LabId == labId
                         && m.ReceivedOn >= thirtyDaysAgo)
                .AsNoTracking();

            var totalCount = await query.CountAsync();

            var manifestQuery = query
                .OrderByDescending(m => m.ReceivedOn)
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            var items = await MetrcManifestListRs.FetchFromManifests(manifestQuery);

            return new PagedResult<MetrcManifestListRs>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<List<MetrcManifestListRs>> GetHistoryManifests(int labId)
        {
            await using var ctx = _ctxFactory.Create;

            // Manifest Archive: Received more than 30 days ago
            var thirtyDaysAgo = DateTime.Now.AddDays(-30);
            var manifestQuery = ctx.Manifests
                .Where(m => m.LabId == labId
                         && m.ReceivedOn < thirtyDaysAgo)
                .AsNoTracking();

            return await MetrcManifestListRs.FetchFromManifests(manifestQuery);
        }

        public async Task<PagedResult<MetrcManifestListRs>> GetHistoryManifestsPaged(int labId, int page, int pageSize)
        {
            await using var ctx = _ctxFactory.Create;

            // Manifest Archive: Received more than 30 days ago
            var thirtyDaysAgo = DateTime.Now.AddDays(-30);
            var query = ctx.Manifests
                .Where(m => m.LabId == labId
                         && m.ReceivedOn < thirtyDaysAgo)
                .AsNoTracking();

            var totalCount = await query.CountAsync();

            var manifestQuery = query
                .OrderByDescending(m => m.ReceivedOn)
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            var items = await MetrcManifestListRs.FetchFromManifests(manifestQuery);

            return new PagedResult<MetrcManifestListRs>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<ManifestSamplesRs> GetManifestSamples(int manifestId, int labId)
        {
            try
            {
                await using var ctx = _ctxFactory.Create;

                // Check if manifest exists first
                var manifestExists = await ctx.Manifests
                    .Where(m => m.Id == manifestId && m.LabId == labId)
                    .AnyAsync();

                if (!manifestExists)
                    return null;

                return await ManifestSamplesRs.FetchManifestSamples(ctx, manifestId, labId);
            }
            catch (Exception ex)
            {
                throw; // Re-throw to see the actual error
            }
        }

        public async Task<SaveManifestRs> SaveManifest(SaveManifestRq request)
        {
            try
            {
                await using var ctx = _ctxFactory.Create;

                // Pre-transaction validation
                if (!request.ManifestId.HasValue)
                {
                    return new SaveManifestRs
                    {
                        Success = false,
                        Message = "ManifestId is required for updating manifests"
                    };
                }

                // Validate request - only check if we have samples to update
                if (request.Samples == null || !request.Samples.Any())
                {
                    return new SaveManifestRs
                    {
                        Success = false,
                        Message = "At least one sample must be provided for updating"
                    };
                }

                // Get manifest for validation
                var manifestForValidation = await ctx.Manifests
                    .Include(m => m.Lab) // Include Lab for StateId
                    .Where(m => m.Id == request.ManifestId.Value)
                    .FirstOrDefaultAsync();

                if (manifestForValidation == null)
                {
                    return new SaveManifestRs
                    {
                        Success = false,
                        Message = "Manifest not found"
                    };
                }

                // Start transaction  
                await using var transaction = await ctx.Database.BeginTransactionAsync();

                // Get existing manifest with complete entity graph (same as manifest editor)
                var manifest = await ctx.Manifests
                    .Include(m => m.Lab) // Include Lab for StateId
                    .Include(m => m.Samples)
                        .ThenInclude(s => s.SampleAssays)
                            .ThenInclude(sa => sa.Assay)
                    .Include(m => m.Samples)
                        .ThenInclude(s => s.SampleAssays)
                            .ThenInclude(sa => sa.SampleAnalyteReportableResults)
                    .Include(m => m.Samples)
                        .ThenInclude(s => s.SampleAssays)
                            .ThenInclude(sa => sa.AssayRequests)
                    .Where(m => m.Id == request.ManifestId.Value)
                    .FirstOrDefaultAsync();

                if (manifest == null)
                {
                    // This should not happen since we validated earlier, but safety check
                    await transaction.RollbackAsync();
                    return new SaveManifestRs
                    {
                        Success = false,
                        Message = "Manifest not found"
                    };
                }

                // Update manifest-level fields if provided
                if (!string.IsNullOrEmpty(request.ManifestNumber))
                {
                    manifest.MetrcManifestId = request.ManifestNumber;
                }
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

                if (!string.IsNullOrEmpty(request.ConfidentCannabisId))
                {
                    manifest.ConfidentCannabisId = request.ConfidentCannabisId;

                    // Combine manifest CC ID with sample CC IDs
                    foreach (var sampleRequest in request.Samples)
                    {
                        if (!string.IsNullOrEmpty(sampleRequest.ConfidentCannabisId))
                        {
                            sampleRequest.ConfidentCannabisId = $"{request.ConfidentCannabisId}.{sampleRequest.ConfidentCannabisId}";
                        }
                    }
                }

                // Update samples and collect warnings
                var allWarnings = new List<string>();
                foreach (var sampleRequest in request.Samples)
                {
                    if (sampleRequest.SampleId.HasValue)
                    {
                        // Find the sample directly in the database to ensure we're working with the correct entity
                        var sample = await ctx.Samples
                            .Include(s => s.SampleAssays)
                                .ThenInclude(sa => sa.SampleAnalyteReportableResults)
                            .Include(s => s.SampleAssays)
                                .ThenInclude(sa => sa.AssayRequests)
                            .Where(s => s.Id == sampleRequest.SampleId.Value && s.ManifestId == manifest.Id)
                            .FirstOrDefaultAsync();

                        if (sample != null)
                        {
                            var warnings = await UpdateSampleFromRequest(sample, sampleRequest, ctx);
                            allWarnings.AddRange(warnings);
                        }
                        else
                        {
                            return new SaveManifestRs
                            {
                                Success = false,
                                Message = $"Sample with ID {sampleRequest.SampleId.Value} not found in manifest {request.ManifestId.Value}",
                                ValidationErrors = new List<string> { $"Sample ID {sampleRequest.SampleId.Value} does not exist in manifest {request.ManifestId.Value}" }
                            };
                        }
                    }
                }

                // Validate AFTER making changes but BEFORE saving
                var validationErrors = await ValidateManifestRequest(request, manifest, ctx, ignoreRequiredValidation: false);
                if (validationErrors.Any())
                {
                    return new SaveManifestRs
                    {
                        Success = false,
                        Message = "Validation failed",
                        ValidationErrors = validationErrors
                    };
                }

                try
                {
                    await ctx.SaveChangesAsync();

                    // Commit transaction on success
                    await transaction.CommitAsync();
                }
                catch (DbUpdateException ex) when (ex.InnerException?.Message?.Contains("FK_Sample_ManifestSampleType") == true)
                {
                    await transaction.RollbackAsync();
                    return new SaveManifestRs
                    {
                        Success = false,
                        Message = "Invalid sample type selected. Please select a valid sample type for all samples.",
                        ValidationErrors = new List<string>
                        {
                            "One or more samples have an invalid sample type. Please check and update the sample types."
                        }
                    };
                }
                catch (DbUpdateException ex)
                {
                    await transaction.RollbackAsync();
                    var friendlyMessage = "An error occurred while saving the manifest. Please try again.";

                    return new SaveManifestRs
                    {
                        Success = false,
                        Message = friendlyMessage,
                        ValidationErrors = new List<string>()
                    };
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();

                    return new SaveManifestRs
                    {
                        Success = false,
                        Message = "An unexpected error occurred. Please try again or contact support.",
                        ValidationErrors = new List<string>()
                    };
                }

                // Build response message based on warnings
                string message;
                if (allWarnings.Any())
                {
                    message = $"Manifest updated successfully with {allWarnings.Count} warning(s). " +
                        "Some assays could not be created due to missing SOPs.";
                }
                else
                {
                    message = "Manifest updated successfully";
                }

                return new SaveManifestRs
                {
                    Success = true,
                    Message = message,
                    ManifestId = manifest.Id,
                    Warnings = allWarnings
                };
            }
            catch (Exception ex)
            {
                // Transaction will be automatically rolled back when disposed
                return new SaveManifestRs
                {
                    Success = false,
                    Message = $"Error: {ex.Message}. Inner: {ex.InnerException?.Message}",
                    ValidationErrors = new List<string> { ex.ToString() }
                };
            }
        }

        private async Task<List<string>> UpdateSampleFromRequest(Sample sample, SaveManifestSampleRq request, NCLimsContext ctx)
        {
            // Update basic sample properties only if provided, preserve existing values otherwise
            sample.MetrcPackageNr = request.MetrcPackageNr ?? sample.MetrcPackageNr;
            sample.Strain = request.Strain ?? sample.Strain;
            sample.Notes = request.Notes ?? sample.Notes;
            sample.ConfidentCannabisId = request.ConfidentCannabisId ?? sample.ConfidentCannabisId;
            sample.SourcePackageNr = request.SourcePackage ?? sample.SourcePackageNr;
            sample.ItemBrand = request.ProductName;

            // Update ItemCategoryId if provided
            if (request.ItemCategoryId > 0)
            {
                sample.ItemCategoryId = request.ItemCategoryId;
            }

            // Update SampleTypeId if provided
            if (request.SampleTypeId.HasValue && request.SampleTypeId.Value > 0)
            {
                // Validate that the sample type exists
                var sampleTypeExists = await ctx.ManifestSampleTypes
                    .AnyAsync(mst => mst.Id == request.SampleTypeId.Value && mst.Active && !mst.Deleted);

                if (sampleTypeExists)
                {
                    var oldValue = sample.ManifestSampleTypeId;
                    sample.ManifestSampleTypeId = request.SampleTypeId.Value;

                    // Force Entity Framework to recognize the change
                    ctx.Entry(sample).Property(s => s.ManifestSampleTypeId).IsModified = true;
                }
            }

            // Boolean values are always set since they have defaults
            sample.Retest = request.Retest;
            sample.Inhaled = request.Inhaled;
            sample.Solvent = request.Solvent;
            sample.LimitedAnalytes = request.LimitedAnalytes;
            sample.EarlyStartDeferred = request.DpmEarlyStart; // Map DPM early start to EarlyStartDeferred

            // Update quantities and weights with type conversion
            sample.ShippedQty = request.ShippedQuantity.HasValue ? (double?)request.ShippedQuantity.Value : null;
            sample.OriginalPackageQuantity = request.SourcePackageQuantity.HasValue ? (double?)request.SourcePackageQuantity.Value : null;
            sample.GrossWeightG = request.GrossWeight.HasValue ? (double?)request.GrossWeight.Value : null;

            // Update weight and shipping unit enums if provided
            if (!string.IsNullOrEmpty(request.ShippedUnit) && Enum.TryParse<SampleWeightUnit>(request.ShippedUnit, out var shippedUnit))
            {
                sample.ShippedUnit = shippedUnit;
            }

            if (!string.IsNullOrEmpty(request.SourcePackageUnit) && Enum.TryParse<SampleWeightUnit>(request.SourcePackageUnit, out var sourceUnit))
            {
                sample.SourcePackageUnit = sourceUnit;
            }

            if (!string.IsNullOrEmpty(request.GrossWeightUnit) && Enum.TryParse<SampleWeightUnit>(request.GrossWeightUnit, out var grossUnit))
            {
                sample.GrossWeightUnit = grossUnit;
            }

            // Update serving unit if provided (keeping existing logic for backwards compatibility)
            if (!string.IsNullOrEmpty(request.ShippedUnit) && Enum.TryParse<SampleServingUnit>(request.ShippedUnit, out var servingUnit))
            {
                sample.ServingUnit = servingUnit;
            }

            // Update potency target unit if provided
            if (!string.IsNullOrEmpty(request.PotencyTargetUnit) && Enum.TryParse<PotencyTargetUnitEnum>(request.PotencyTargetUnit, out var potencyUnit))
            {
                sample.PotencyTargetUnit = potencyUnit;
            }

            if (request.PotencyCategoryId.HasValue)
            {
                sample.PotencyCategoryId = request.PotencyCategoryId.Value;
            }

            // Update TestCategoryId for all SampleAssays if provided
            // Update TestCategoryId - handle both setting and clearing
            // Load existing SampleAssays if not already loaded
            if (!ctx.Entry(sample).Collection(s => s.SampleAssays).IsLoaded)
            {
                await ctx.Entry(sample).Collection(s => s.SampleAssays).LoadAsync();
            }

            // Get active sample assays
            var activeSampleAssays = sample.SampleAssays.Where(sp => sp.Active && !sp.Deleted).ToList();

            // If we have a TestCategoryId but no SampleAssays, we need to handle this specially
            // For now, we'll just store it in any existing SampleAssays
            // Note: TestCategory is designed to be stored on SampleAssay level, not Sample level
            if (request.TestCategoryId.HasValue)
            {
                if (activeSampleAssays.Any())
                {
                    // Update TestCategoryId for all active SampleAssays
                    foreach (var sampleAssay in activeSampleAssays)
                    {
                        var oldValue = sampleAssay.TestCategoryId;
                        sampleAssay.TestCategoryId = request.TestCategoryId;
                    }
                }
                else
                {
                    // No active SampleAssays to store TestCategoryId
                }
                // If no SampleAssays exist, the TestCategoryId will be lost
                // This is a limitation of the current data model where TestCategory is on SampleAssay not Sample
            }
            else
            {
                // Clear TestCategoryId from all active SampleAssays
                foreach (var sampleAssay in activeSampleAssays)
                {
                    sampleAssay.TestCategoryId = null;
                }
            }

            // Update selected panels - pass the sample-level TestCategoryId
            var warnings = await UpdateSampleAssays(sample, request.Assays ?? new List<SaveAssayRq>(), ctx, request.TestCategoryId);
            return warnings;
        }

        private async Task<List<string>> UpdateSampleAssays(Sample sample, List<SaveAssayRq> assays, NCLimsContext ctx, int? sampleLevelTestCategoryId = null)
        {
            var warnings = new List<string>();

            // Skip assay updates if no assays are provided (partial update)
            if (assays == null || !assays.Any())
            {
                return warnings;
            }

            // Get all panels for the lab
            var allAssays = await ctx.Assays
                .Where(p => p.LabId == sample.LabId && p.Active && !p.Deleted)
                .ToListAsync();

            // Process only the panels mentioned in the request
            foreach (var assayItem in assays)
            {
                var repoSampleAssay = sample.SampleAssays.SingleOrDefault(sa => sa.AssayId == assayItem.AssayId);

                if (assayItem.IsSelected)
                {
                    // Update existing SampleAssay or create new one
                    if (repoSampleAssay != null)
                    {
                        // Update existing SampleAssay
                        repoSampleAssay.Active = true;
                        repoSampleAssay.Deleted = false;

                        // Update TestCategoryId - use assayItem's TestCategoryId if provided, otherwise use sample-level
                        var testCategoryIdToUse = assayItem.TestCategoryId ?? sampleLevelTestCategoryId;
                        if (testCategoryIdToUse.HasValue)
                        {
                            repoSampleAssay.TestCategoryId = testCategoryIdToUse.Value;
                        }
                        else if (repoSampleAssay.TestCategoryId.HasValue)
                        {
                            // Clear if both are null
                            repoSampleAssay.TestCategoryId = null;
                        }

                        // Update or create AssayRequest for deadline tracking
                        var assayRequest = repoSampleAssay.AssayRequests.FirstOrDefault(ar => ar.Active && !ar.Deleted);
                        if (assayRequest == null && (assayItem.Rush || assayItem.FinalReportingDue.HasValue || assayItem.GoalDue.HasValue))
                        {
                            // Ensure sample has a ManifestSampleTypeId - default to "Other" (8) if not set
                            if (!sample.ManifestSampleTypeId.HasValue)
                            {
                                sample.ManifestSampleTypeId = 8; // "Other"
                            }

                            assayRequest = new AssayRequest
                            {
                                SampleAssayId = repoSampleAssay.Id,
                                SampleAssay = repoSampleAssay,
                                ManifestSampleTypeId = sample.ManifestSampleTypeId.Value,
                                Rush = assayItem.Rush,
                                NeededBy = assayItem.FinalReportingDue ?? DateTime.Now.AddDays(3),
                                GoalDue = assayItem.GoalDue,
                                NumberOfReplicates = 1,
                                FromManifest = true,
                                RequestedOn = DateTime.Now,
                                Active = true,
                                Deleted = false
                            };
                            repoSampleAssay.AssayRequests.Add(assayRequest);
                        }
                        else if (assayRequest != null)
                        {
                            assayRequest.Rush = assayItem.Rush;
                            if (assayItem.FinalReportingDue.HasValue)
                            {
                                assayRequest.NeededBy = assayItem.FinalReportingDue.Value;
                            }
                            // Update GoalDue
                            if (assayItem.GoalDue.HasValue)
                            {
                                assayRequest.GoalDue = assayItem.GoalDue.Value;
                            }
                        }

                        // Update potency analytes for existing assay
                        await UpdatePotencyAnalytes(repoSampleAssay, assayItem.PotencyAnalytes, ctx);
                    }
                    else
                    {
                        // Create new SampleAssay
                        var assay = allAssays.Single(a => a.Id == assayItem.AssayId);
                        ctx.Attach(assay);

                        // Get default SOPs if not provided
                        int? prepBatchSopId = assayItem.PrepBatchSopId;
                        int? analyticalBatchSopId = assayItem.AnalyticalBatchSopId;

                        if (!prepBatchSopId.HasValue || !analyticalBatchSopId.HasValue)
                        {
                            // Try to find default SOPs for this assay
                            var defaultSops = await GetDefaultSopsForAssay(assay.Id, sample.LabId, ctx);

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
                                warnings.Add($"Sample {sample.LabSampleNr}: {assay.Name} was not added - missing required SOPs. " +
                                    "Please configure default SOPs for this assay or contact your administrator.");
                                continue; // Skip this assay
                            }
                        }

                        var testCategoryIdToUse = assayItem.TestCategoryId ?? sampleLevelTestCategoryId;

                        var sampleAssay = new SampleAssay()
                        {
                            SampleId = sample.Id,  // Required: Link to Sample
                            Sample = sample,
                            Assay = assay,
                            AssayId = assay.Id,
                            // Use the TestCategoryId from the assay item if provided, otherwise use the sample-level one
                            TestCategoryId = testCategoryIdToUse,
                            PrepBatchSopId = prepBatchSopId.Value, // Use variable which may have default
                            AnalyticalBatchSopId = analyticalBatchSopId.Value, // Use variable which may have default
                            Active = true,
                            Deleted = false
                        };

                        // Create AssayRequest if rush or deadlines are specified
                        if (assayItem.Rush || assayItem.FinalReportingDue.HasValue || assayItem.GoalDue.HasValue)
                        {
                            // Ensure sample has a ManifestSampleTypeId - default to "Other" (8) if not set
                            if (!sample.ManifestSampleTypeId.HasValue)
                            {
                                sample.ManifestSampleTypeId = 8; // "Other"
                            }

                            var assayRequest = new AssayRequest
                            {
                                SampleAssay = sampleAssay,
                                ManifestSampleTypeId = sample.ManifestSampleTypeId.Value,
                                Rush = assayItem.Rush,
                                NeededBy = assayItem.FinalReportingDue ?? DateTime.Now.AddDays(3),
                                GoalDue = assayItem.GoalDue,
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
                                Analyte = sopAnalyte.Analyte,
                                SampleAssayId = sampleAssay.Id,
                                SampleAssay = sampleAssay,
                                DisplayOrder = sopAnalyte.AnalystDisplayOrder,
                                Active = true,
                                Deleted = false
                            };
                            sampleAssay.SampleAnalyteReportableResults.Add(sampleAnalyteResult);
                        }

                        sample.SampleAssays.Add(sampleAssay);

                        // Update potency analytes for new assay
                        await UpdatePotencyAnalytes(sampleAssay, assayItem.PotencyAnalytes, ctx);
                    }
                }
                else
                {

                    if (repoSampleAssay != null)
                    {
                        // Use soft deletion instead of hard deletion
                        repoSampleAssay.Active = false;
                        repoSampleAssay.Deleted = true;

                        // Also soft delete related entities
                        foreach (var spa in repoSampleAssay.SampleAnalyteReportableResults)
                        {
                            spa.Active = false;
                            spa.Deleted = true;
                        }

                        foreach (var ar in repoSampleAssay.AssayRequests)
                        {
                            ar.Active = false;
                            ar.Deleted = true;
                        }
                    }
                }
            }

            return warnings;
        }

        public async Task<List<AssayAnalyteRs>> GetAssayAnalytes(int assayId)
        {
            await using var ctx = _ctxFactory.Create;

            // Get the assay to determine which analytes to return
            var assay = await ctx.Assays
                .Where(a => a.Id == assayId)
                .FirstOrDefaultAsync();

            if (assay == null)
                return new List<AssayAnalyteRs>();

            // For now, we need to find a way to determine which analytes belong to an assay
            // This could be based on:
            // 1. A default AnalyticalBatchSop for the assay
            // 2. The most commonly used AnalyticalBatchSop for this assay
            // 3. All unique analytes across all SOPs for this assay

            // For now, let's return analytes from the first AnalyticalBatchSop we can find
            // that's commonly used with this assay type (based on slug)

            // Special handling for known assay types
            if (assay.Slug != null && (assay.Slug.StartsWith("POT") || assay.Slug.Contains("CANNAB")))
            {
                // Return common potency analytes (THC, CBD, etc.)
                var potencyAnalytes = await ctx.Analytes
                    .Where(a => a.Name.Contains("THC") || a.Name.Contains("CBD") ||
                               a.Name.Contains("CBG") || a.Name.Contains("CBN"))
                    .Select(a => new AssayAnalyteRs
                    {
                        AnalyteId = a.Id,
                        AnalyteName = a.Name,
                        AnalyteCas = a.Cas
                    })
                    .OrderBy(a => a.AnalyteName)
                    .ToListAsync();

                return potencyAnalytes;
            }

            // For other assays, return empty list for now
            // In a real implementation, you'd need a way to map assays to their typical analytes
            return new List<AssayAnalyteRs>();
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

                if (sampleAnalyteResult != null)
                {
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
                else
                {
                    // Create new SampleAnalyteReportableResult if it doesn't exist
                    var newResult = new SampleAnalyteReportableResult
                    {
                        SampleAssayId = sampleAssay.Id,
                        SampleAssay = sampleAssay,
                        AnalyteId = potencyAnalyte.AnalyteId,
                        Active = true,
                        Deleted = false
                    };

                    // Set potency targets
                    if (potencyAnalyte.Target.HasValue)
                    {
                        newResult.PotencyTargetLow = (float)potencyAnalyte.Target.Value;
                        newResult.PotencyTargetHigh = (float)potencyAnalyte.Target.Value;
                    }
                    else if (potencyAnalyte.Low.HasValue && potencyAnalyte.High.HasValue)
                    {
                        newResult.PotencyTargetLow = (float)potencyAnalyte.Low.Value;
                        newResult.PotencyTargetHigh = (float)potencyAnalyte.High.Value;
                    }

                    // Update difference (if needed for calculations)
                    if (newResult.PotencyTargetLow.HasValue && newResult.PotencyTargetHigh.HasValue)
                    {
                        newResult.PotencyTargetDifference = (float)Math.Abs(newResult.PotencyTargetHigh.Value - newResult.PotencyTargetLow.Value);
                    }

                    // Set off-target flag
                    newResult.PotencyOffTarget = potencyAnalyte.PotencyOffTarget;

                    // Add to the SampleAssay
                    sampleAssay.SampleAnalyteReportableResults.Add(newResult);
                }
            }
        }

        private async Task<List<string>> ValidateManifestRequest(SaveManifestRq request, Manifest manifest, NCLimsContext ctx, bool ignoreRequiredValidation = false)
        {
            ResetValidation(request);

            var requiredFieldErrors = ignoreRequiredValidation ? new List<string>() : ValidateRequiredFields(request);
            var manifestErrors = await ValidateManifest(request, manifest, ctx);
            var sampleErrors = await ValidateUniquePackageNumbers(request, manifest, ctx);
            var ccIdsErrors = ValidateCcIds(request);
            var potencyErrors = await ValidatePotencyCategory(request, ctx);
            var itemcategoryErrors = await ValidateItemCategory(request, manifest, ctx);
            var potencyTargetErrors = ValidatePotencyTarget(request);
            var shippedQtyErrors = ValidateSampleShippedQty(request);
            var esMicrobialErrors = await ValidateEarlyStartRequiresMicrobials(request, manifest, ctx);

            return requiredFieldErrors
                .Union(manifestErrors)
                .Union(sampleErrors)
                .Union(ccIdsErrors)
                .Union(potencyErrors)
                .Union(itemcategoryErrors)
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
                        errors.Add($"Sample {sample.SampleId ?? 0} - ItemCategoryId is required");
                    }

                    // TestCategoryId is optional for active manifests since they may have been
                    // received before test categories were properly set
                    // Only validate for new samples (no SampleId)
                    if (!sample.TestCategoryId.HasValue && !sample.SampleId.HasValue)
                    {
                        errors.Add($"Sample {sample.SampleId ?? 0} - TestCategoryId is required for new samples");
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
                                errors.Add($"Sample {sample.SampleId ?? 0} - {error.ErrorMessage}");
                            }
                        }
                    }
                }
            }

            return errors;
        }

        private async Task<List<string>> ValidateManifest(SaveManifestRq request, Manifest manifest, NCLimsContext ctx)
        {
            // Implement original ManifestService.ValidateManifest logic directly for API context
            // Original validates: METRC Manifest ID uniqueness and Confident Cannabis Order ID uniqueness

            var errors = new List<string>();

            // Get StateId value to avoid EF translation issues
            var stateId = manifest.Lab.StateId;
            var manifestId = manifest.Id;
            var metrcManifestId = manifest.MetrcManifestId;
            var confidentCannabisId = manifest.ConfidentCannabisId;

            // Check for duplicate METRC Manifest ID (excluding current manifest)
            if (!string.IsNullOrEmpty(metrcManifestId))
            {
                var duplicateMetrcManifestId = await ctx.Manifests
                    .Where(m => m.Id != manifestId
                             && m.MetrcManifestId == metrcManifestId
                             && m.Lab.StateId == stateId)
                    .FirstOrDefaultAsync();

                if (duplicateMetrcManifestId != null)
                {
                    errors.Add($"Metrc Manifest Id {metrcManifestId} already assigned to other manifest");
                }
            }

            // Check for duplicate Confident Cannabis Order ID (if provided)
            if (!string.IsNullOrEmpty(confidentCannabisId))
            {
                var duplicateManifest = await ctx.Manifests
                    .Where(m => m.Id != manifestId
                             && m.ConfidentCannabisId == confidentCannabisId)
                    .FirstOrDefaultAsync();

                if (duplicateManifest != null)
                {
                    errors.Add($"Confident Cannabis Order Id {confidentCannabisId} already exists in Metric Manifest #{duplicateManifest.MetrcManifestId}");
                }
            }

            return errors;
        }

        private async Task<List<string>> ValidateUniquePackageNumbers(SaveManifestRq request, Manifest manifest, NCLimsContext ctx)
        {
            var errors = new List<string>();

            if (request.Samples?.Any() != true)
                return errors;

            // Find duplicate package numbers within the request
            var groupsWithDuplicatePackageNumbers = request.Samples
                .Where(s => !string.IsNullOrEmpty(s.MetrcPackageNr))
                .GroupBy(s => s.MetrcPackageNr)
                .Where(s => s.Skip(1).Any())
                .ToArray();

            var messagesForSamplesWithDuplicatePackageNumbers = groupsWithDuplicatePackageNumbers
                .SelectMany(sg => sg.Select(s => $"Sample {s.SampleId ?? 0} has a duplicate MetrcPackageNr {s.MetrcPackageNr}"))
                .Take(10)
                .ToList();

            if (messagesForSamplesWithDuplicatePackageNumbers.Any())
                return messagesForSamplesWithDuplicatePackageNumbers;

            // Check for package numbers already existing in other manifests
            var packageNumbersToBeCommitted = request.Samples
                .Where(s => !string.IsNullOrEmpty(s.MetrcPackageNr))
                .Select(s => s.MetrcPackageNr).ToArray();

            // Check for duplicates in the SAME manifest (which should not be allowed)
            var duplicatesInSameManifest = await ctx.Samples
                .Where(s => packageNumbersToBeCommitted.Contains(s.MetrcPackageNr)
                         && s.ManifestId == manifest.Id // Same manifest
                         && s.Active && !s.Deleted) // Only active samples
                .Select(s => new { s.MetrcPackageNr, s.LabSampleNr, s.Id })
                .ToListAsync();

            // Check for duplicates where the sample ID is different from what we're updating
            var sameManifestDuplicates = new List<string>();
            foreach (var requestSample in request.Samples.Where(rs => rs.SampleId.HasValue))
            {
                var duplicateInSameManifest = duplicatesInSameManifest
                    .Where(d => d.MetrcPackageNr == requestSample.MetrcPackageNr && d.Id != requestSample.SampleId.Value)
                    .FirstOrDefault();

                if (duplicateInSameManifest != null)
                {
                    sameManifestDuplicates.Add($"MetrcPackageNr '{requestSample.MetrcPackageNr}' already exists in sample {duplicateInSameManifest.LabSampleNr} within the same manifest");
                }
            }

            if (sameManifestDuplicates.Any())
                return sameManifestDuplicates;

            // Check for duplicates in OTHER manifests
            var foreignSamplesInDbUsingPackageNumbersToBeCommitted = await ctx.Samples
                .Where(s => packageNumbersToBeCommitted.Contains(s.MetrcPackageNr)
                         && s.ManifestId != manifest.Id // Exclude current manifest
                         && s.LabId == manifest.LabId // Same lab only
                         && s.Active && !s.Deleted) // Only active, non-deleted samples
                .Select(s => new { s.Manifest.MetrcManifestId, s.MetrcPackageNr, s.LabSampleNr, s.ManifestId })
                .ToListAsync();

            var duplicatePackageNumberWithExistingMessages = (from proposedSample in request.Samples
                                                              join foreignSample in foreignSamplesInDbUsingPackageNumbersToBeCommitted
                                                              on proposedSample.MetrcPackageNr equals foreignSample.MetrcPackageNr
                                                              select $"MetrcPackageNr in sample {proposedSample.SampleId ?? 0} has same Metrc Package Id as existing sample {foreignSample.LabSampleNr} in manifest {foreignSample.MetrcManifestId}")
                .ToList();

            return duplicatePackageNumberWithExistingMessages;
        }

        private List<string> ValidateCcIds(SaveManifestRq request)
        {
            var errors = new List<string>();

            if (request.Samples?.Any() != true)
                return errors;

            var groupsWithCcIds = request.Samples
                .Where(s => !string.IsNullOrEmpty(s.ConfidentCannabisId))
                .GroupBy(s => s.ConfidentCannabisId)
                .Where(s => s.Skip(1).Any())
                .ToArray();

            var messagesForDuplicateCcIds = groupsWithCcIds
                .SelectMany(sg => sg.Select(s => $"Confident Cannabis Id {s.ConfidentCannabisId} already exists in sample {s.SampleId ?? 0}"))
                .Take(10)
                .ToList();

            return messagesForDuplicateCcIds;
        }

        private async Task<List<string>> ValidatePotencyCategory(SaveManifestRq request, NCLimsContext ctx)
        {
            var errors = new List<string>();

            if (request.Samples?.Any() != true)
                return errors;

            foreach (var sample in request.Samples)
            {
                // Safely get item category
                var itemCategory = await ctx.ItemCategories
                    .Where(ic => ic.Id == sample.ItemCategoryId)
                    .FirstOrDefaultAsync();

                // Check if item category contains "Infused"
                bool isInfusedProduct = (itemCategory != null && !string.IsNullOrEmpty(itemCategory.Name) && itemCategory.Name.Contains("Infused"));

                if (isInfusedProduct && !sample.PotencyCategoryId.HasValue)
                {
                    errors.Add($"Sample {sample.SampleId ?? 0} must have Potency category selected");
                }
            }

            return errors;
        }
        private async Task<List<string>> ValidateItemCategory(SaveManifestRq request, Manifest manifest, NCLimsContext ctx)
        {
            var errors = new List<string>();

            if (request.Samples?.Any() != true)
                return errors;

            // Get valid item categories for the lab's state
            var labStateId = await ctx.Labs
                .Where(l => l.Id == manifest.LabId)
                .Select(l => l.StateId)
                .FirstOrDefaultAsync();

            var validItemCategories = await ctx.ItemCategories
                .Where(ic => ic.ItemType.StateId == labStateId)
                .Select(ic => ic.Id)
                .ToListAsync();

            foreach (var sample in request.Samples)
            {
                if (sample.ItemCategoryId > 0 && !validItemCategories.Contains(sample.ItemCategoryId))
                {
                    errors.Add($"Sample {sample.SampleId ?? 0} has invalid item category'.");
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
                                    errors.Add($"Either {analyteDisplay} Potency Target or Range can be entered in sample {sample.SampleId ?? 0}");
                                }

                                // Validate range: Low cannot be higher than High
                                if (!potencyAnalyte.Target.HasValue && potencyAnalyte.Low.HasValue && potencyAnalyte.High.HasValue && potencyAnalyte.Low > potencyAnalyte.High)
                                {
                                    var analyteDisplay = !string.IsNullOrEmpty(potencyAnalyte.AnalyteCas) ? potencyAnalyte.AnalyteCas : $"Analyte {potencyAnalyte.AnalyteId}";
                                    errors.Add($"{analyteDisplay} Potency Target Low cannot be higher than High in sample {sample.SampleId ?? 0}");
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
                        errors.Add($"Sample {sample.SampleId ?? 0} - Shipped Qty must be at least 0.5% of Original Package Quantity.");
                    }
                }
            }

            return errors;
        }

        private async Task<List<string>> ValidateEarlyStartRequiresMicrobials(SaveManifestRq request, Manifest manifest, NCLimsContext ctx)
        {
            var errors = new List<string>();

            if (request.Samples?.Any() != true)
                return errors;

            // This validation is only for Ohio - check lab's state
            var labState = await ctx.Labs
                .Where(l => l.Id == manifest.LabId)
                .Select(l => l.State.Abbreviation)
                .FirstOrDefaultAsync();

            if (labState != SlugConstants.States.OHIO)
                return errors;

            // Get Microbials assay ID for this lab
            var microbialsAssayId = await ctx.Assays
               .Where(p => p.Slug == SlugConstants.Assays.MICROBIALS && p.LabId == manifest.LabId)
                .Select(p => p.Id)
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
            // Note: Placeholder - implement based on actual early start property if needed
            return false;
        }

        public async Task<List<TestCategoryRs>> GetTestCategories(int labId)
        {
            await using var ctx = _ctxFactory.Create;

            var lab = await ctx.Labs.Include(l => l.State)
                .FirstOrDefaultAsync(l => l.Id == labId);

            if (lab == null)
                return new List<TestCategoryRs>();

            var testCategories = await ctx.TestCategory
                .Where(tc => tc.Active && tc.StateId == lab.StateId)
                .Select(tc => new TestCategoryRs
                {
                    TestCategoryId = tc.Id,
                    Name = tc.Name
                })
                .AsNoTracking()
                .ToListAsync();

            return testCategories;
        }

        public async Task<List<AssayBasicRs>> GetAssaysByTestCategory(int testCategoryId, int labId)
        {
            await using var ctx = _ctxFactory.Create;

            // Get AssayBundle for this test category
            var assayBundle = await ctx.AssayBundles
                .Include(ab => ab.Assays)
                .Where(ab => ab.TestCategoryId == testCategoryId && ab.LabId == labId)
                .FirstOrDefaultAsync();

            // Get selected assay IDs from the bundle
            var selectedAssayIds = assayBundle?.Assays?.Select(a => a.Id).ToList() ?? new List<int>();

            // Get ALL assays for this lab and mark those in the bundle as selected
            var allAssays = await ctx.Assays
                .Where(a => a.LabId == labId && a.Active && !a.Deleted)
                .Select(a => new AssayBasicRs
                {
                    AssayId = a.Id,
                    Name = a.Name,
                    IsSelected = selectedAssayIds.Contains(a.Id)
                })
                .AsNoTracking()
                .ToListAsync();

            return allAssays;
        }

        public async Task<ManifestNumberValidationRs> ValidateManifestNumber(int? manifestId, string metrcManifestId, int labId)
        {
            await using var ctx = _ctxFactory.Create;

            // Check for duplicate MetrcManifestId within the same lab
            var duplicateQuery = ctx.Manifests
                .Where(m => m.MetrcManifestId == metrcManifestId && m.ClientStateLicense.Client.LabId == labId);

            // Exclude current manifest when editing
            if (manifestId.HasValue)
            {
                duplicateQuery = duplicateQuery.Where(m => m.Id != manifestId.Value);
            }

            var duplicateExists = await duplicateQuery.AnyAsync();

            if (duplicateExists)
            {
                return new ManifestNumberValidationRs
                {
                    IsValid = false,
                    ErrorMessage = $"Metrc Manifest Id {metrcManifestId} already assigned to another manifest"
                };
            }

            // Format validation (10 numerical digits) like in ValidateManifestNumbersFormAndUnique
            if (!System.Text.RegularExpressions.Regex.IsMatch(metrcManifestId, @"^\d{10}$"))
            {
                return new ManifestNumberValidationRs
                {
                    IsValid = false,
                    ErrorMessage = "MetrcManifestId must be 10 numerical digits"
                };
            }

            return new ManifestNumberValidationRs
            {
                IsValid = true,
                ErrorMessage = null
            };
        }

        public async Task<PackageNumberValidationRs> ValidatePackageNumber(int? sampleId, string metrcPackageNr, int labId)
        {
            await using var ctx = _ctxFactory.Create;

            // Check for duplicate MetrcPackageNr within the same lab
            var duplicateQuery = ctx.Samples
                .Where(s => s.MetrcPackageNr == metrcPackageNr && s.LabId == labId);

            // Exclude current sample when editing
            if (sampleId.HasValue)
            {
                duplicateQuery = duplicateQuery.Where(s => s.Id != sampleId.Value);
            }

            var duplicateExists = await duplicateQuery.AnyAsync();

            if (duplicateExists)
            {
                return new PackageNumberValidationRs
                {
                    IsValid = false,
                    ErrorMessage = $"Metrc Package Number {metrcPackageNr} already assigned to another sample"
                };
            }

            return new PackageNumberValidationRs
            {
                IsValid = true,
                ErrorMessage = null
            };
        }

        public async Task<List<SampleTypeRs>> GetSampleTypes(int labId)
        {
            await using var ctx = _ctxFactory.Create;

            // Get all active ManifestSampleTypes (not ItemCategories!)
            var sampleTypes = await ctx.ManifestSampleTypes
                .Where(mst => mst.Active && !mst.Deleted)
                .Select(mst => new SampleTypeRs
                {
                    Id = mst.Id,
                    Name = mst.Name
                })
                .OrderBy(st => st.Name)
                .AsNoTracking()
                .ToListAsync();

            return sampleTypes;
        }

        public async Task<DateTime> CalculateDeadline(int? testCategoryId, List<int?> assayIds, int labId, bool hasAdditionalTests)
        {
            // This mimics the SetNeededBy logic from TransferPackageMetrcVm
            return await _labTimeService.GetTAT(testCategoryId, assayIds, labId, hasAdditionalTests);
        }

        public async Task<List<ItemCategoryRs>> GetItemCategories(int labId)
        {
            await using var ctx = _ctxFactory.Create;

            // Get the lab and its associated state
            var lab = await ctx.Labs.Include(l => l.State)
                .FirstOrDefaultAsync(l => l.Id == labId);

            if (lab == null)
                return new List<ItemCategoryRs>();

            // Get all active ItemCategories for this state
            var itemCategories = await ctx.ItemCategories
                .Where(ic => ic.Active && ic.StateId == lab.StateId)
                .Select(ic => new ItemCategoryRs
                {
                    Id = ic.Id,
                    Name = ic.Name
                })
                .OrderBy(ic => ic.Name)
                .AsNoTracking()
                .ToListAsync();

            return itemCategories;
        }

        public async Task<string> ProcessCcOrder(int id)
        {
            await using var ctx = _ctxFactory.Create;

            // Get the manifest/transfer based on the id
            var manifest = await ctx.Manifests
                .Where(m => m.Id == id)
                .FirstOrDefaultAsync();

            if (manifest == null)
            {
                throw new Exception("Manifest not found");
            }

            var labId = manifest.LabId;

            var license = await GetLicense(ctx, manifest);

            if (!_env.IsProduction() && license.Client.Name != "Rope-A-Dope" && license.Client.CcClientId != 23665) // ensuring no CC generation for real client
            {
                throw new Exception("This client is not allowed to process CC orders");
            }

            var itemCategories = await GetItemCategoriesForCcOrder(ctx, labId);
            var assays = await GetAssaysForCcOrder(ctx, labId);
            var testCategories = await GetTestCategoriesForCcOrder(ctx, labId);

            var errors = await ValidateDataForCCOrder(ctx, manifest, license, itemCategories, assays, testCategories);
            if (errors.Count > 0)
            {
                var error = string.Join(", ", errors);
                throw new Exception(error);
            }

            var order = await CreateCCOrder(ctx, manifest, license, assays, itemCategories, testCategories);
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
                .Where(p => p.LabId == labId)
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

        private async Task<List<string>> ValidateDataForCCOrder(NCLimsContext ctx, Manifest manifest, ClientStateLicense license, List<ItemCategory> itemCategories, List<Assay> assays, List<TestCategory> testCategories)
        {
            var errors = new List<string>();

            var ccLicenseIdError = license.CCLicenseId == null ? "CC License Id is missing for this client." : "";
            errors.Add(ccLicenseIdError);

            var ccClientIdError = license.Client.CcClientId == null ? "CC Client Id is missing for this client." : "";
            errors.Add(ccClientIdError);

            var ccClientPrimaryAddressIdError = license.Client.CcPrimaryAddressId == null ? "CC Client Primary Address Id is missing for this client." : "";
            errors.Add(ccClientPrimaryAddressIdError);

            // Get samples with their panels
            var samples = await ctx.Samples
                .Where(s => s.ManifestId == manifest.Id && s.Active && !s.Deleted)
                .Include(s => s.SampleAssays.Where(sp => sp.Active))
                .ThenInclude(sa => sa.Assay)
                .ToListAsync();

            foreach (var sample in samples)
            {
                var selectedAssays = sample.SampleAssays.Where(sp => sp.Active).ToList();

                foreach (var sampleAssay in selectedAssays)
                {
                    var testCategoryName = sampleAssay.TestCategory?.Name ?? "";

                    // Always use TestCategory for CC Test Package Id validation
                    var testCategory = testCategories.FirstOrDefault(tc => tc.Name == testCategoryName);
                    var testPackageIdError = testCategory?.CcTestPackageId == null ? $"CC Test Package Id is missing for test category: {testCategoryName}" : "";
                    errors.Add(testPackageIdError);
                }

                var itemCategory = itemCategories.FirstOrDefault(c => c.Id == sample.ItemCategoryId);
                var sampleTypeError = itemCategory?.SampleType == null ? $"CC Sample Type Id is missing for Sample {sample.LabSampleNr}" : "";
                errors.Add(sampleTypeError);
            }

            return errors.Where(error => !string.IsNullOrEmpty(error)).ToList();
        }

        private async Task<string> CreateCCOrder(NCLimsContext ctx, Manifest manifest, ClientStateLicense license, List<Assay> assays, List<ItemCategory> itemCategories, List<TestCategory> testCategories)
        {
            // Get the manifest packages/samples
            var packages = await ctx.Samples
                .Where(s => s.ManifestId == manifest.Id)
                .Include(s => s.ItemCategory)
                .Include(s => s.SampleAssays)
                .ThenInclude(sa => sa.Assay)
                .ToListAsync();

            // Create request model using factory method
            var ccOrderRequest = CcOrderRq.FromManifest(manifest, license, packages, assays, itemCategories, testCategories);

            // Convert to external API format and call CC API
            var ccLabOrder = ccOrderRequest.ToCcLabOrder();

            // Call actual CC API
            var ccOrder = await _ccApiServiceV2.PostOrder(JsonConvert.SerializeObject(ccLabOrder), manifest.LabId);

            // Check if CC API call was successful
            if (ccOrder == null || string.IsNullOrEmpty(ccOrder.Id))
            {
                throw new Exception("CC API call failed - no order ID returned");
            }

            // Return just the CC Order ID
            return ccOrder.Id;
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

        private async Task<(int? PrepBatchSopId, int? AnalyticalBatchSopId)> GetDefaultSopsForAssay(int assayId, int labId, NCLimsContext ctx)
        {
            // Try to find the most commonly used SOPs for this assay within the same lab
            // by looking at existing SampleAssays for this assay
            var mostCommonSops = await ctx.SampleAssays
                .Where(sa => sa.AssayId == assayId &&
                             sa.Active && !sa.Deleted &&
                             sa.Sample.Manifest.LabId == labId)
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

            // If no existing samples, try to find default SOPs for the lab
            // This could be expanded to look for lab-specific default configurations
            // For now, return null values indicating no defaults available
            return (null, null);
        }
    }
}