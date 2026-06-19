using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models;
using NCLims.Models.Enums;
using NCLims.Models.Lims6000;
using NCLims.Utilities;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    public class ManifestSamplesRs
    {
        public int ManifestId { get; set; }
        public string ClientName { get; set; }
        public string ClientLicenseNumber { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public string ConfidentCannabisId { get; set; }
        public List<ManifestSampleRs> Samples { get; set; } = new List<ManifestSampleRs>();

        public static async Task<ManifestSamplesRs> FetchManifestSamples(NCLimsContext ctx, int manifestId, int labId)
        {
            // Load basic manifest data first
            var manifestData = await ctx.Manifests
                .Where(m => m.Id == manifestId && m.LabId == labId)
                .Select(m => new
                {
                    m.Id,
                    m.MetrcManifestId,
                    m.ReceivedOn,
                    m.LabId,
                    m.ConfidentCannabisId,
                    ClientName = m.ClientStateLicense != null ? m.ClientStateLicense.Client.Name : "",
                    ClientLicenseNumber = m.ClientStateLicense != null ? m.ClientStateLicense.LicenseNumber : "",
                    Samples = m.Samples
                        .Where(s => s.Active && !s.Deleted)
                        .Select(s => new
                        {
                            s.Id,
                            s.LabSampleNr,
                            s.MetrcPackageNr,
                            s.ItemBrand,
                            s.Strain,
                            s.Notes,
                            s.ConfidentCannabisId,
                            s.SourcePackageNr,
                            s.Retest,
                            s.EarlyStartDeferred,
                            s.ShippedQty,
                            s.OriginalPackageQuantity,
                            s.ReceivedQty,
                            s.GrossWeightG,
                            s.PotencyTargetUnit,
                            s.PotencyTargetType,
                            s.PotencyCategoryId,
                            s.ServingUnit,
                            s.Inhaled,
                            s.Solvent,
                            s.LimitedAnalytes,
                            s.GrossWeightUnit,
                            s.ShippedUnit,
                            s.SourcePackageUnit,
                            s.ItemCategoryId,
                            ItemCategoryName = s.ItemCategory != null ? s.ItemCategory.Name : "",
                            SampleTypeName = s.ManifestSampleType != null ? s.ManifestSampleType.Name : "",
                            SampleTypeId = s.ManifestSampleTypeId,
                            SampleAssays = s.SampleAssays
                                .Where(sa => sa.Active && !sa.Deleted)
                                .Select(sa => new
                                {
                                    sa.Id,
                                    sa.AssayId,
                                    AssayName = sa.Assay != null ? sa.Assay.Name : "",
                                    AssaySlug = sa.Assay != null ? sa.Assay.Slug : "",
                                    TestCategoryName = sa.TestCategory != null ? sa.TestCategory.Name : "",
                                    TestCategoryId = sa.TestCategoryId,
                                    AssayRequests = sa.AssayRequests
                                        .Where(ar => ar.Active && !ar.Deleted)
                                        .Select(ar => new
                                        {
                                            ar.Rush,
                                            ar.NeededBy,
                                            ar.GoalDue
                                        }),
                                    SampleAnalyteReportableResults = sa.SampleAnalyteReportableResults
                                        .Where(sarr => sarr.Active && !sarr.Deleted)
                                        .Select(sarr => new
                                        {
                                            sarr.Id,
                                            sarr.PotencyTargetLow,
                                            sarr.PotencyTargetHigh,
                                            sarr.AnalyteId,
                                            AnalyteCas = sarr.Analyte != null ? sarr.Analyte.Cas : ""
                                        })
                                })
                        })
                })
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (manifestData == null)
                return null;

            // Get all available assays for this lab in separate query
            var allAssays = await ctx.Assays
                .Where(a => a.LabId == manifestData.LabId && a.Active && !a.Deleted)
                .Select(a => new
                {
                    a.Id,
                    a.Name,
                    a.Slug
                })
                .AsNoTracking()
                .ToListAsync();

            // Get PotencyCategory names separately to avoid StateId navigation issues
            var potencyCategoryNames = await ctx.PotencyCategories
                .Where(pc => manifestData.Samples.Select(s => s.PotencyCategoryId).Contains(pc.Id))
                .Select(pc => new { pc.Id, pc.Name })
                .AsNoTracking()
                .ToListAsync();

            // Get TestCategory names separately
            var testCategoryIds = manifestData.Samples
                .SelectMany(s => s.SampleAssays)
                .Where(sa => sa.TestCategoryId.HasValue)
                .Select(sa => sa.TestCategoryId.Value)
                .Distinct()
                .ToList();

            var testCategoryNames = await ctx.TestCategory
                .Where(tc => testCategoryIds.Contains(tc.Id))
                .Select(tc => new { tc.Id, tc.Name })
                .AsNoTracking()
                .ToListAsync();

            var result = new ManifestSamplesRs
            {
                ManifestId = manifestData.Id,
                ClientName = manifestData.ClientName,
                ClientLicenseNumber = manifestData.ClientLicenseNumber,
                ReceivedDate = manifestData.ReceivedOn,
                ConfidentCannabisId = manifestData.ConfidentCannabisId,

                Samples = manifestData.Samples.Select((sample, index) =>
                {
                    var firstSampleAssay = sample.SampleAssays.FirstOrDefault();
                    var firstAssayRequest = firstSampleAssay?.AssayRequests.FirstOrDefault();

                    // Get test category name if TestCategoryId exists
                    var testCategoryName = "";
                    if (firstSampleAssay?.TestCategoryId.HasValue == true)
                    {
                        var testCategory = testCategoryNames.FirstOrDefault(tc => tc.Id == firstSampleAssay.TestCategoryId.Value);
                        testCategoryName = testCategory?.Name ?? "";
                    }

                    // Split the combined CC ID to get individual sample CC ID
                    string sampleCcId = null;
                    if (!string.IsNullOrEmpty(sample.ConfidentCannabisId))
                    {
                        if (sample.ConfidentCannabisId.Contains('.'))
                        {
                            var parts = sample.ConfidentCannabisId.Split('.');
                            sampleCcId = parts.Length > 1 ? parts[1] : null;
                        }
                        else
                        {
                            // If no dot, the whole thing is the sample CC ID
                            sampleCcId = sample.ConfidentCannabisId;
                        }
                    }

                    return new ManifestSampleRs
                    {
                        SampleId = sample.Id,
                        SampleNumber = index + 1,
                        LabSampleNr = sample.LabSampleNr.ToString(),
                        DisplayName = $"#{index + 1} Sample - Lab Sample #{sample.LabSampleNr}",
                        MetrcPackageNr = sample.MetrcPackageNr,
                        ProductName = sample.ItemBrand,
                        ItemCategory = sample.ItemCategoryName ?? "",
                        ItemCategoryId = sample.ItemCategoryId,
                        Strain = sample.Strain,
                        Notes = sample.Notes,
                        ValidationError = null,
                        HasError = false,
                        IsSelected = index == 0,

                        ConfidentCannabisId = sampleCcId,
                        SourcePackage = sample.SourcePackageNr,
                        TestCategory = testCategoryName,
                        TestCategoryId = firstSampleAssay?.TestCategoryId,  // Keep null if no test category

                        SampleType = sample.SampleTypeName,
                        SampleTypeId = sample.SampleTypeId,
                        Retest = sample.Retest,
                        DpmEarlyStart = sample.EarlyStartDeferred, // Map EarlyStartDeferred to DpmEarlyStart
                        Rush = sample.SampleAssays.Any(sa => sa.AssayRequests.Any(ar => ar.Rush)),

                        // Shipping and weight information
                        ShippedQuantity = sample.ShippedQty.HasValue ? (decimal?)sample.ShippedQty.Value : null,
                        ShippedUnit = sample.ShippedUnit?.ToString(),
                        SourcePackageQuantity = sample.OriginalPackageQuantity.HasValue ? (decimal?)sample.OriginalPackageQuantity.Value : null,
                        SourcePackageUnit = sample.SourcePackageUnit?.ToString(),
                        GrossWeight = sample.GrossWeightG.HasValue ? (decimal?)sample.GrossWeightG.Value : null,
                        GrossWeightUnit = sample.GrossWeightUnit?.ToString(),
                        PotencyTargetUnit = sample.PotencyTargetUnit.HasValue
                            ? (sample.PotencyTargetUnit.Value == PotencyTargetUnitEnum.Percentage ? "%" : "mg/g")
                            : null,
                        PotencyCategory = potencyCategoryNames.FirstOrDefault(pc => pc.Id == sample.PotencyCategoryId)?.Name,
                        PotencyTargetType = sample.PotencyTargetType?.ToString(),
                        Inhaled = sample.Inhaled,
                        Solvent = sample.Solvent,
                        LimitedAnalytes = sample.LimitedAnalytes ?? false,

                        Assays = allAssays.Select(assay =>
                        {
                            var sampleAssay = sample.SampleAssays.FirstOrDefault(sa => sa.AssaySlug == assay.Slug);
                            var isSelected = sampleAssay != null;
                            var assayRequest = sampleAssay?.AssayRequests.FirstOrDefault();

                            return new AssayDeadlineInfo
                            {
                                AssayId = assay.Id,
                                AssayName = assay.Name,
                                Rush = assayRequest?.Rush ?? false,
                                GoalDue = assayRequest?.GoalDue,
                                FinalReportingDue = assayRequest?.NeededBy,
                                IsSelected = isSelected,
                                Slug = assay.Slug,

                                // Potency analytes - load all analytes with potency targets set (frontend will filter by assay type)
                                PotencyAnalytes = sampleAssay?.SampleAnalyteReportableResults != null ?
                                    sampleAssay.SampleAnalyteReportableResults
                                        .Where(sarr => sarr.PotencyTargetLow.HasValue || sarr.PotencyTargetHigh.HasValue)
                                        .Select(sarr => new PotencyAnalyteInfo
                                        {
                                            AnalyteId = sarr.AnalyteId,
                                            AnalyteCas = sarr.AnalyteCas,
                                            // Convert database values to Target/Range pattern like existing system
                                            Low = sarr.PotencyTargetLow == sarr.PotencyTargetHigh ? null : sarr.PotencyTargetLow,
                                            High = sarr.PotencyTargetLow == sarr.PotencyTargetHigh ? null : sarr.PotencyTargetHigh,
                                            Target = sarr.PotencyTargetLow != sarr.PotencyTargetHigh ? null : sarr.PotencyTargetLow,
                                            PotencyOffTarget = false
                                        }).ToList() : new List<PotencyAnalyteInfo>()
                            };
                        }).ToList()
                    };
                }).ToList()
            };

            return result;
        }
    }

    public class ManifestSampleRs
    {
        public int SampleId { get; set; }
        public int SampleNumber { get; set; }
        public string LabSampleNr { get; set; }
        public string DisplayName { get; set; }
        public string MetrcPackageNr { get; set; }
        public string ProductName { get; set; }
        public string ItemCategory { get; set; }
        public int ItemCategoryId { get; set; }
        public string Strain { get; set; }
        public string Notes { get; set; }
        public string ValidationError { get; set; }
        public bool HasError { get; set; }
        public bool IsSelected { get; set; }

        // Additional fields from the interface
        public string ConfidentCannabisId { get; set; }
        public string SourcePackage { get; set; }
        public string TestCategory { get; set; }
        public int? TestCategoryId { get; set; }  // Nullable since test category might not be set
        public int? SampleTypeId { get; set; }

        // Additional fields from the interface
        public string SampleType { get; set; }
        public bool Retest { get; set; }
        public bool Rush { get; set; }
        public bool DpmEarlyStart { get; set; } // DPM early start flag

        // Shipping and weight information
        public decimal? ShippedQuantity { get; set; }
        public string ShippedUnit { get; set; }
        public decimal? SourcePackageQuantity { get; set; }
        public string SourcePackageUnit { get; set; }
        public decimal? GrossWeight { get; set; }
        public string GrossWeightUnit { get; set; }
        public string PotencyTargetUnit { get; set; }
        public string PotencyCategory { get; set; }
        public int? PotencyCategoryId { get; set; }
        public string PotencyTargetType { get; set; }
        public bool Inhaled { get; set; }
        public bool Solvent { get; set; }
        public bool LimitedAnalytes { get; set; }

        public List<AssayDeadlineInfo> Assays { get; set; } = new List<AssayDeadlineInfo>();
    }

    public class AssayDeadlineInfo
    {
        public int AssayId { get; set; }
        public string AssayName { get; set; }
        public string Slug { get; set; }
        public bool Rush { get; set; }
        public DateTime? GoalDue { get; set; }
        public DateTime? FinalReportingDue { get; set; }
        public bool IsSelected { get; set; }

        // Potency target information per assay (for POT assays only)
        public List<PotencyAnalyteInfo> PotencyAnalytes { get; set; } = new List<PotencyAnalyteInfo>();
    }

    public class PotencyAnalyteInfo
    {
        public int AnalyteId { get; set; }
        public string AnalyteCas { get; set; }
        public double? Low { get; set; }
        public double? High { get; set; }
        public double? Target { get; set; }
        public bool PotencyOffTarget { get; set; }
    }

    public static class TransferMetrcExtensions
    {
        public static ManifestSamplesRs ProjectToManifestSamplesRs(this TransferMetrc transferMetrc, string clientName)
        {
            return new ManifestSamplesRs
            {
                ManifestId = transferMetrc.ManifestId ?? 0,
                ClientName = clientName,
                ClientLicenseNumber = transferMetrc.ShipperFacilityLicenseNumber,
                ReceivedDate = DateTime.TryParse(transferMetrc.ReceivedDateTime, out var receivedDate) ? receivedDate : (DateTime?)null,
                Samples = new List<ManifestSampleRs>()
            };
        }
    }

    public static class AssayExtensions
    {
        public static AssayDeadlineInfo ProjectToAssayDeadlineInfo(this Assay assay, bool isSelected)
        {
            return new AssayDeadlineInfo
            {
                AssayId = assay.Id,
                AssayName = assay.Name,
                Slug = assay.Slug,
                Rush = false,
                GoalDue = null,
                FinalReportingDue = null,
                IsSelected = isSelected,
                PotencyAnalytes = new List<PotencyAnalyteInfo>()
            };
        }
    }
}