using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models;
using NCLims.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using NCLims.Models.Lims6000;

namespace Lims6000.ClientUIApiBusiness.Receiving.Requests
{
    public class SaveManifestRq
    {
        public int? ManifestId { get; set; }
        public int TransferMetrcId { get; set; }
        public string? ConfidentCannabisId { get; set; }

        [Required(ErrorMessage = "Manifest number is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Manifest number must be exactly 10 digits")]
        public string ManifestNumber { get; set; }
        public string? DriverVehicleLicenseNumber { get; set; }
        public List<SaveManifestSampleRq> Samples { get; set; } = new List<SaveManifestSampleRq>();
    }

    public class SaveManifestSampleRq
    {
        public int? SampleId { get; set; } // Null for new samples from METRC
        [Required]
        public string MetrcPackageNr { get; set; }
        [Required]
        public string ProductName { get; set; }
        [Required]
        public int ItemCategoryId { get; set; } 
        public int? TestCategoryId { get; set; }
        public string? Strain { get; set; }
        public string? Notes { get; set; }
        public string? ConfidentCannabisId { get; set; }
        [Required]
        public string SourcePackage { get; set; }
        public int? SampleTypeId { get; set; }
        public bool Retest { get; set; }
        public bool DpmEarlyStart { get; set; } // DPM early start flag

        // Shipping and weight information
        public decimal? ShippedQuantity { get; set; }
        public string? ShippedUnit { get; set; }
        public decimal? SourcePackageQuantity { get; set; }
        public string? SourcePackageUnit { get; set; }
        public decimal? GrossWeight { get; set; }
        public string? GrossWeightUnit { get; set; }
        public string? PotencyTargetUnit { get; set; }
        public int? PotencyCategoryId { get; set; }
        public bool Inhaled { get; set; }
        public bool Solvent { get; set; }
        public bool LimitedAnalytes { get; set; }
        public List<SaveAssayRq> Assays { get; set; } = new List<SaveAssayRq>();
    }

    public class SaveAssayRq
    {
        public int AssayId { get; set; }
        public int? TestCategoryId { get; set; }
        public int? PrepBatchSopId { get; set; }
        public int? AnalyticalBatchSopId { get; set; }
        public DateTime? GoalDue { get; set; }
        public DateTime? FinalReportingDue { get; set; }
        public bool IsSelected { get; set; }
        public bool Rush { get; set; }
        public List<SavePotencyAnalyteRq> PotencyAnalytes { get; set; } = new List<SavePotencyAnalyteRq>();
    }

    public class SavePotencyAnalyteRq
    {
        public int AnalyteId { get; set; }
        public string AnalyteCas { get; set; }
        public double? Low { get; set; }
        public double? High { get; set; }
        public double? Target { get; set; }
        public bool PotencyOffTarget { get; set; }
    }

    public static class SaveManifestRqExtensions
    {
        public static Manifest ProjectToManifest(this SaveManifestRq request, TransferMetrc transferMetrc, int labManifestId, int labStateId)
        {
            return new Manifest
            {
                Active = true,
                MetrcManifestId = request.ManifestNumber,
                LabManifestNr = labManifestId,
                LabId = transferMetrc.LabId,
                StateId = labStateId,
                NeededBy = DateTime.Today.AddDays(3),
                ReceivedOn = DateTime.Now,
                DriverVehicleLicenseNumber = request.DriverVehicleLicenseNumber?.Trim(),
                NewBatch = true,
                Deleted = false
            };
        }

        public static Sample ProjectToSample(this SaveManifestSampleRq requestSample, Manifest manifest, TransferMetrc transferMetrc)
        {
            var sample = new Sample
            {
                ManifestId = manifest.Id,
                LabId = transferMetrc.LabId,
                MetrcPackageNr = requestSample.MetrcPackageNr,
                ItemBrand = requestSample.ProductName,
                Strain = requestSample.Strain,
                Notes = requestSample.Notes,
                ConfidentCannabisId = requestSample.ConfidentCannabisId,
                SourcePackageNr = requestSample.SourcePackage,
                Retest = requestSample.Retest,
                EarlyStartDeferred = requestSample.DpmEarlyStart, // Map DPM early start flag
                Inhaled = requestSample.Inhaled,
                Solvent = requestSample.Solvent,
                LimitedAnalytes = requestSample.LimitedAnalytes,
                ShippedQty = requestSample.ShippedQuantity.HasValue ? (double?)requestSample.ShippedQuantity.Value : null,
                ShippedUnit = ParseWeightUnit(requestSample.ShippedUnit),
                OriginalPackageQuantity = requestSample.SourcePackageQuantity.HasValue ? (double?)requestSample.SourcePackageQuantity.Value : null,
                SourcePackageUnit = ParseWeightUnit(requestSample.SourcePackageUnit),
                GrossWeightG = requestSample.GrossWeight.HasValue ? (double?)requestSample.GrossWeight.Value : null,
                GrossWeightUnit = ParseWeightUnit(requestSample.GrossWeightUnit),
                PotencyTargetUnit = ParsePotencyTargetUnit(requestSample.PotencyTargetUnit),
                ManifestSampleTypeId = requestSample.SampleTypeId,
                ReceivedOn = DateTime.Now,
                Location = SampleLocation.Received,
                Active = true,
                Deleted = false,
                SampleAssays = new List<SampleAssay>()
            };

            // Set item category if provided
            if (requestSample.ItemCategoryId > 0)
            {
                sample.ItemCategoryId = requestSample.ItemCategoryId;
            }

            // Set potency category if provided
            if (requestSample.PotencyCategoryId.HasValue)
            {
                sample.PotencyCategoryId = requestSample.PotencyCategoryId.Value;
            }

            return sample;
        }

        private static SampleWeightUnit? ParseWeightUnit(string unit)
        {
            if (string.IsNullOrWhiteSpace(unit)) return null;

            return unit.ToLower() switch
            {
                "g" or "gram" or "grams" => SampleWeightUnit.g,
                "oz" or "ounce" or "ounces" => SampleWeightUnit.oz,
                "lb" or "pound" or "pounds" => SampleWeightUnit.lb,
                "kg" or "kilogram" or "kilograms" => SampleWeightUnit.kg,
                "mg" or "milligram" or "milligrams" => SampleWeightUnit.mg,
                "each" => SampleWeightUnit.each,
                _ => null
            };
        }

        private static PotencyTargetUnitEnum? ParsePotencyTargetUnit(string unit)
        {
            if (string.IsNullOrWhiteSpace(unit)) return null;

            return unit.ToLower() switch
            {
                "percent" or "%" or "percentage" => PotencyTargetUnitEnum.Percentage,
                "mg/g" or "mg per g" or "mg" => PotencyTargetUnitEnum.Mg,
                _ => null
            };
        }
    }
}