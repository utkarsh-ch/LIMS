//using NCLims.Models.DTOs;
//using NCLims.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using NCLims.ClientApiBusiness.ResponseModels;

//namespace NCLims.ClientApiBusiness.Helper
//{

//    public static class AnalytesBulkExportResultExtensions
//    {
//        public static IQueryable<AnalytesBulkExportResponse> ProjectToClientBulkExportResult(
//            this IQueryable<SamplePanelAnalyte> sampleAnalyte)
//        {
//            var ret = sampleAnalyte
//                .Where(s => !s.Deleted)
//                .Select(spa => new AnalytesBulkExportResponse
//                {
//                    LabId = spa.SamplePanel.Sample.LabId,
//                    ClientName = spa.SamplePanel.Sample.Manifest.ClientStateLicense.Client.Name,
//                    LicenseNumber = spa.SamplePanel.Sample.Manifest.ClientStateLicense.LicenseNumber,
//                    LabSampleNr = spa.SamplePanel.Sample.LabSampleNr,
//                    ReceivedOn = spa.SamplePanel.Sample.ReceivedOn,
//                    ItemBrand = spa.SamplePanel.Sample.ItemBrand,
//                    ConfidentCannabisId = spa.SamplePanel.Sample.ConfidentCannabisId,
//                    MetrcPackageNr = spa.SamplePanel.Sample.MetrcPackageNr,
//                    SourcePackageNr = spa.SamplePanel.Sample.SourcePackageNr,
//                    PanelName = spa.SamplePanel.Panel.Name,
//                    AnalyteName = spa.Analyte.Name,
//                    AverageResult = spa.AverageResult,
//                    AveragePc = spa.AveragePc,
//                    Rpd = spa.Rpd,
//                    Rsd = spa.Rsd,
//                    Stdev = spa.Stdev,
//                    GrossDryWeight = spa.GrossDryWeight,
//                    GrossWetWeight = spa.GrossWetWeight,
//                    Limit = spa.Limit,
//                    Loq = spa.LLoq,
//                    LoqPc = spa.LLoqPc,
//                    // Todo: ULOQ
//                    ItemCategory = spa.SamplePanel.Sample.ItemCategory.Name,
//                    SignificantDigits = spa.SamplePanel.Panel.SignificantDigits,
//                    DecimalFormatType = spa.SamplePanel.Panel.DecimalFormatType,
//                    //Status = spa.SamplePanel.LabBatchSamplePanels.Where(l => l.Deleted == false && l.Active == true).Select(l => l.Status.GetEnumDescription()).FirstOrDefault(),
//                    NeededBy = spa.SamplePanel.AssayRequests.Any(ar => ar.FromManifest) ? spa.SamplePanel.AssayRequests.Where(ar => ar.FromManifest).Max(ar => ar.NeededBy) : DateTime.MinValue,
//                    ItemType = spa.SamplePanel.Sample.ItemCategory.ItemType.Name,
//                    ClientLicenseCategory = spa.SamplePanel.Sample.Manifest.ClientStateLicense.ClientLicenseType.ClientLicenseCategory.Name,
//                    Strain = spa.SamplePanel.Sample.Strain,
//                    ReTest = spa.SamplePanel.Sample.Retest ? "Yes" : "No",
//                    TestCategory = spa.SamplePanel.TestCategory == null ? null : spa.SamplePanel.TestCategory.Name,
//                    PassFail = spa.Failed.HasValue ? (spa.Failed == true ? "Fail" : "Pass") : "",
//                    DateTested = spa.SamplePanel.AcquiredOn,
//                    SourceHarvest = spa.SamplePanel.Sample.SourceHarvestInfo,
//                    ServingResult = spa.ServingResult,
//                    ContainerResult = spa.ContainerResult,
//                    //ThcPotencyTargetLow = spa.SamplePanel.Sample.ThcPotencyTargetLow,
//                    //ThcPotencyTargetHigh = spa.SamplePanel.Sample.ThcPotencyTargetHigh,
//                    //CbdPotencyTargetLow = spa.SamplePanel.Sample.CbdPotencyTargetLow,
//                    //CbdPotencyTargetHigh = spa.SamplePanel.Sample.CbdPotencyTargetHigh,
//                    PotencyTargetLow = spa.PotencyTargetLow,
//                    PotencyTargetHigh = spa.PotencyTargetHigh,
//                    ManifestNeededBy = spa.SamplePanel.Sample.Manifest.Samples.SelectMany(s => s.SamplePanels).SelectMany(sp => sp.AssayRequests).Any(ar => ar.FromManifest) ? spa.SamplePanel.Sample.Manifest.Samples.SelectMany(s => s.SamplePanels).SelectMany(sp => sp.AssayRequests).Where(ar => ar.FromManifest).Max(ar => ar.NeededBy) : DateTime.MinValue
//                });

//            return ret;
//        }
//    }
//}
