using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models;

namespace Lims6000.ClientUIApiBusiness.Receiving.Responses
{
    public class MetrcManifestListRs
    {
        public int Id { get; set; }
        public string ManifestNumber { get; set; }
        public string ClientName { get; set; }
        public string Status { get; set; }
        public int SampleCount { get; set; }
        public string EtaTime { get; set; }
        public string EtaMinutes { get; set; }
        public List<string> TestCategories { get; set; }
        public string LicenseNumber { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public DateTime? EstimatedArrivalDateTime { get; set; }
        public string ShipperFacilityName { get; set; }
        public string ShipperFacilityLicenseNumber { get; set; }
        public string RecipientFacilityName { get; set; }
        public string RecipientFacilityLicenseNumber { get; set; }
        public TransferMetrcStatusEnum TransferStatus { get; set; }

        public static async Task<List<MetrcManifestListRs>> FetchMetrcManifestListRs(
            IQueryable<TransferMetrc> query)
        {
            var manifests = await query
                .Include(tm => tm.TransferPackages)
                .Where(t => t.Status == TransferMetrcStatusEnum.InTransit)
                .Select(tm => new MetrcManifestListRs
                {
                    Id = tm.Id,
                    ManifestNumber = tm.ManifestNumber,
                    ClientName = tm.ShipperFacilityName,
                    Status = tm.Status.ToString(),
                    SampleCount = tm.PackageCount,
                    LicenseNumber = tm.ShipperFacilityLicenseNumber,
                    CreatedDateTime = tm.CreatedDateTime != null ? DateTime.Parse(tm.CreatedDateTime) : null,
                    EstimatedArrivalDateTime = tm.EstimatedArrivalDateTime != null ? DateTime.Parse(tm.EstimatedArrivalDateTime) : null,
                    ShipperFacilityName = tm.ShipperFacilityName,
                    ShipperFacilityLicenseNumber = tm.ShipperFacilityLicenseNumber,
                    RecipientFacilityName = tm.RecipientFacilityName,
                    RecipientFacilityLicenseNumber = tm.RecipientFacilityLicenseNumber,
                    TransferStatus = tm.Status,
                    TestCategories = tm.TransferPackages
                        .SelectMany(tp => tp.RequiredLabTestBatches)
                        .Select(tpltb => tpltb.LabTestBatchName)
                        .Distinct()
                        .ToList()
                })
                .ToListAsync();

            // Calculate ETA information
            foreach (var manifest in manifests)
            {
                if (manifest.EstimatedArrivalDateTime.HasValue)
                {
                    var eta = manifest.EstimatedArrivalDateTime.Value;
                    var now = DateTime.Now;
                    
                    if (eta > now)
                    {
                        var timeDiff = eta - now;
                        manifest.EtaTime = eta.ToString("h:mm tt");
                        manifest.EtaMinutes = $"{(int)timeDiff.TotalMinutes}m";
                    }
                    else
                    {
                        manifest.EtaTime = "Overdue";
                        manifest.EtaMinutes = "";
                    }
                }
                else
                {
                    manifest.EtaTime = "TBD";
                    manifest.EtaMinutes = "";
                }
            }

            return manifests;
        }

        public static async Task<List<MetrcManifestListRs>> FetchFromManifests(
            IQueryable<Manifest> query)
        {
            var manifests = await query
                .Include(m => m.ClientStateLicense)
                    .ThenInclude(csl => csl.Client)
                .Include(m => m.Samples)
                    .ThenInclude(s => s.SampleAssays)
                        .ThenInclude(sp => sp.TestCategory)
                .Select(m => new MetrcManifestListRs
                {
                    Id = m.Id,
                    ManifestNumber = m.MetrcManifestId,
                    ClientName = m.ClientStateLicense.Client.Name,
                    Status = "Active", // Manifests table represents active manifests
                    SampleCount = m.Samples.Count,
                    LicenseNumber = m.ClientStateLicense.LicenseNumber,
                    CreatedDateTime = m.ReceivedOn,
                    EstimatedArrivalDateTime = m.NeededBy,
                    ShipperFacilityName = m.ClientStateLicense.Client.Name,
                    ShipperFacilityLicenseNumber = m.ClientStateLicense.LicenseNumber,
                    RecipientFacilityName = "", // Not available in Manifests table
                    RecipientFacilityLicenseNumber = "", // Not available in Manifests table
                    TransferStatus = TransferMetrcStatusEnum.Received, // These are received manifests
                    TestCategories = m.Samples
                        .SelectMany(s => s.SampleAssays)
                        .Where(sp => sp.TestCategory != null)
                        .Select(sp => sp.TestCategory.Name)
                        .Distinct()
                        .ToList()
                })
                .ToListAsync();

            // Calculate ETA information (using NeededBy as ETA)
            foreach (var manifest in manifests)
            {
                if (manifest.EstimatedArrivalDateTime.HasValue)
                {
                    var eta = manifest.EstimatedArrivalDateTime.Value;
                    var now = DateTime.Now;
                    
                    if (eta > now)
                    {
                        var timeDiff = eta - now;
                        manifest.EtaTime = eta.ToString("h:mm tt");
                        manifest.EtaMinutes = $"{(int)timeDiff.TotalMinutes}m";
                    }
                    else
                    {
                        manifest.EtaTime = "Overdue";
                        manifest.EtaMinutes = "";
                    }
                }
                else
                {
                    manifest.EtaTime = "TBD";
                    manifest.EtaMinutes = "";
                }
            }

            return manifests;
        }

    }
}