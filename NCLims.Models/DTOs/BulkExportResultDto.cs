//using MoreLinq;
//using NCLims.Models.Enums;
//using NCLims.Utilities;
//using System;
//using System.Collections.Generic;
//using System.Linq;

//namespace NCLims.Models.DTOs;
//public class BulkExportResultDto
//{
//    public IEnumerable<ValuesDto> AveragePc { get; set; }
//    public IEnumerable<ValuesDto> AverageResults { get; set; }
//    public string ClientName { get; set; }
//    public string ConfidentCannabisId { get; set; }
//    public int LabId { get; set; }
//    public int LabSampleNr { get; set; }
//    public string LicenseNumber { get; set; }
//    public string MetrcPackageNr { get; set; }
//    public DateTime? ReceivedOn { get; set; }
//    public string ItemBrand { get; set; }
//    public int SampleId { get; set; }
//    public string SourcePackageNr { get; set; }
//    public double? ShippedQty { get; set; }
//    public double? GrossWeightG { get; set; }
//    public string Notes { get; set; }
//    public string TestCategory { get; set; }

//}
//public class CientBulkExportResultDto
//{
//    public string AnalyteName { get; set; }
//    public double? AverageResult { get; set; }
//    public double? AveragePc { get; set; }
//    public string PassFail { get; set; }
//    public string Status { get; set; }
//    public string ConfidentCannabisId { get; set; }
//    public string ClientName { get; set; }
//    public double? GrossDryWeight { get; set; }
//    public double? GrossWetWeight { get; set; }
//    public string ItemCategory { get; set; }
//    public string LicenseNumber { get; set; }
//    public double? Limit { get; set; }
//    public double? Loq { get; set; }
//    public double? LoqPc { get; set; }
//    public int LabId { get; set; }
//    public int LabSampleNr { get; set; }
//    public string MetrcPackageNr { get; set; }
//    public string PanelName { get; set; }
//    public DateTime? ReceivedOn { get; set; }
//    public double? Rpd { get; set; }
//    public double? Rsd { get; set; }
//    public string ItemBrand { get; set; }
//    public string SourcePackageNr { get; set; }
//    public double? Stdev { get; set; }
//    public int SignificantDigits { get; set; }
//    public DecimalFormatType DecimalFormatType { get; set; }
//    public DateTime NeededBy { get; set; }
//    public DateTime ManifestNeededBy { get; set; }
//    public string ItemType { get; set; }
//    public string ClientLicenseCategory { get; set; }
//    public string Strain { get; set; }
//    public string ReTest { get; set; }
//    public string? TestCategory { get; set; }
//    public DateTime? DateTested { get; set; }
//    public string SourceHarvest { get; set; }
//    public double? ServingResult { get; set; }
//    public double? ContainerResult { get; set; }
//    public double? ShippedQty { get; set; }
//    public double? GrossWeightG { get; set; }
//    public float? PotencyTargetLow { get; set; }
//    public float? PotencyTargetHigh { get; set; }
//    public string Notes { get; set; }
//}

//public class ValuesDto
//{
//    public string Key { get; set; }
//    public double? Value { get; set; }
//    public int SignificantDigits { get; set; }
//    public DecimalFormatType DecimalFormatType { get; set; }
//}

//public class ValuesResultDto
//{
//    public int SignificantDigits { get; set; }
//    public DecimalFormatType DecimalFormatType { get; set; }
//    public string Panel { get; set; }
//    public string Analyte { get; set; }
//    public int SampleId { get; set; }
//    public double? AveragePc { get; set; }
//    public double? AverageResult { get; set; }
//}
//public static class BulkExportResultDtoExtensions
//{
//    public static IList<BulkExportResultDto> ProjectToBulkExportResultDtos(
//        this IQueryable<Sample> sample, IQueryable<SamplePanel> samplePanels, IQueryable<SamplePanelAnalyte> samplePanelAnalytes)
//    {
//        var VoluntaryTestCategories = new List<string>() { "Voluntary Testing - Terpenes (Plant Material)", "Voluntary Testing - Terpenes (Processed Products)" };
//    //var panelTypes = new[] { Panel.PanelTypes.Cannabinoid, Panel.PanelTypes.Terpenes };
//    var analytes = samplePanelAnalytes.Select(x => new { panelId = x.SamplePanelId, analyteName = x.Analyte.Name, averagePc = x.AveragePc, averageResult = x.AverageResult });
//        var panels = samplePanels.Select(x => new { sampleId = x.SampleId, panelId = x.Id, panelName = x.Panel.Name, significantDigits = x.Panel.SignificantDigits, decimalFormatType = x.Panel.DecimalFormatType });
//        var result = panels.Join(analytes,
//            a => a.panelId,
//            p => p.panelId,
//            (panel, analyte) => new { panel, analyte }).Select(x => new ValuesResultDto { SignificantDigits = x.panel.significantDigits, DecimalFormatType = x.panel.decimalFormatType, SampleId = x.panel.sampleId, AverageResult = x.analyte.averageResult, Analyte = x.analyte.analyteName, AveragePc = x.analyte.averagePc, Panel = x.panel.panelName });

//        var ret = sample
//            .Where(s => !s.Deleted)
//            .Select(s => new BulkExportResultDto
//            {
//                ClientName = s.Manifest.ClientStateLicense.Client.Name,
//                ConfidentCannabisId = s.ConfidentCannabisId,
//                LabId = s.LabId,
//                LabSampleNr = s.LabSampleNr,
//                LicenseNumber = s.Manifest.ClientStateLicense.LicenseNumber,
//                MetrcPackageNr = s.MetrcPackageNr,
//                ReceivedOn = s.ReceivedOn,
//                SourcePackageNr = s.SourcePackageNr,
//                ItemBrand = s.ItemBrand,
//                SampleId = s.Id,
//                ShippedQty = s.ShippedQty,
//                GrossWeightG = s.GrossWeightG,
//                Notes = s.Notes,
//                TestCategory = string.Join(", ",
//              s.SamplePanels
//               .Where(sp => sp.TestCategory != null && !VoluntaryTestCategories.Contains(sp.TestCategory.Name))
//               .Select(sp => sp.TestCategory.Name)
//               .Distinct()
//           )
//            }).ToList();
//        foreach (var item in ret)
//        {
//            var sampleValues = result.Where(x => x.SampleId == item.SampleId).ToList();
//            item.AverageResults = sampleValues.Select(x => new ValuesDto() { Key = $"{x.Panel}-{x.Analyte}-AverageResults", Value = x.AverageResult, SignificantDigits = x.SignificantDigits, DecimalFormatType = x.DecimalFormatType });
//            item.AveragePc = sampleValues.Select(x => new ValuesDto() { Key = $"{x.Panel}-{x.Analyte}-AveragePc", Value = x.AveragePc, SignificantDigits = x.SignificantDigits, DecimalFormatType = x.DecimalFormatType });
//        }

//        return ret;
//    }

//    public static IQueryable<CientBulkExportResultDto> ProjectToClientBulkExportResultDtos(
//        this IQueryable<SamplePanelAnalyte> sampleAnalyte)
//    {
//        var ret = sampleAnalyte
//            .Where(s => !s.Deleted)
//            .Select(spa => new CientBulkExportResultDto
//            {
//                LabId = spa.SamplePanel.Sample.LabId,
//                ClientName = spa.SamplePanel.Sample.Manifest.ClientStateLicense.Client.Name,
//                LicenseNumber = spa.SamplePanel.Sample.Manifest.ClientStateLicense.LicenseNumber,
//                LabSampleNr = spa.SamplePanel.Sample.LabSampleNr,
//                ReceivedOn = spa.SamplePanel.Sample.ReceivedOn,
//                ItemBrand = spa.SamplePanel.Sample.ItemBrand,
//                ConfidentCannabisId = spa.SamplePanel.Sample.ConfidentCannabisId,
//                MetrcPackageNr = spa.SamplePanel.Sample.MetrcPackageNr,
//                SourcePackageNr = spa.SamplePanel.Sample.SourcePackageNr,
//                PanelName = spa.SamplePanel.Panel.Name,
//                AnalyteName = spa.Analyte.Name,
//                AverageResult = spa.AverageResult,
//                AveragePc = spa.AveragePc,
//                Rpd = spa.Rpd,
//                Rsd = spa.Rsd,
//                Stdev = spa.Stdev,
//                GrossDryWeight = spa.GrossDryWeight,
//                GrossWetWeight = spa.GrossWetWeight,
//                Limit = spa.Limit,
//                Loq = spa.LLoq,
//                LoqPc = spa.LLoqPc,
//                // Todo: ULOQ
//                ItemCategory = spa.SamplePanel.Sample.ItemCategory.Name,
//                SignificantDigits = spa.SamplePanel.Panel.SignificantDigits,
//                DecimalFormatType = spa.SamplePanel.Panel.DecimalFormatType,
//                Status = spa.SamplePanel.LabBatchSamplePanels.Where(l => l.Deleted == false && l.Active == true).Select(l => l.Status.GetEnumDescription()).FirstOrDefault(),
//                NeededBy = spa.SamplePanel.AssayRequests.Any(ar => ar.FromManifest) ? spa.SamplePanel.AssayRequests.Where(ar => ar.FromManifest).Max(ar => ar.NeededBy) : DateTime.MinValue,
//                ItemType = spa.SamplePanel.Sample.ItemCategory.ItemType.Name,
//                ClientLicenseCategory = spa.SamplePanel.Sample.Manifest.ClientStateLicense.ClientLicenseType.ClientLicenseCategory.Name,
//                Strain = spa.SamplePanel.Sample.Strain,
//                ReTest = spa.SamplePanel.Sample.Retest ? "Yes" : "No",
//                TestCategory = spa.SamplePanel.TestCategory == null ? null : spa.SamplePanel.TestCategory.Name,
//                PassFail = spa.Failed.HasValue ? (spa.Failed == true ? "Fail" : "Pass") : "",
//                DateTested = spa.SamplePanel.AcquiredOn,
//                SourceHarvest = spa.SamplePanel.Sample.SourceHarvestInfo,
//                ServingResult = spa.ServingResult,
//                ContainerResult = spa.ContainerResult,
//                PotencyTargetHigh = spa.PotencyTargetHigh,
//                PotencyTargetLow = spa.PotencyTargetLow,
//                ManifestNeededBy = spa.SamplePanel.Sample.Manifest.Samples.SelectMany(s => s.SamplePanels).SelectMany(sp => sp.AssayRequests).Any(ar => ar.FromManifest) ? spa.SamplePanel.Sample.Manifest.Samples.SelectMany(s => s.SamplePanels).SelectMany(sp => sp.AssayRequests).Where(ar => ar.FromManifest).Max(ar => ar.NeededBy) : DateTime.MinValue,
//                ShippedQty = spa.SamplePanel.Sample.ShippedQty,
//                GrossWeightG = spa.SamplePanel.Sample.GrossWeightG,
//                Notes = spa.SamplePanel.Sample.Notes
//            });

//        return ret;
//    }
//}