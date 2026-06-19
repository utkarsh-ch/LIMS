//using NCLims.Models.Enums;
//using NCLims.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using NCLims.Utilities;
//using Swashbuckle.AspNetCore.Annotations;

//namespace NCLims.ClientApiBusiness.ResponseModels
//{
//    public class AnalytesBulkExportWideResponse
//    {
//        [SwaggerSchema(Description = "Average percentage values per analyte.")]
//        public IEnumerable<ValuesDto> AveragePc { get; set; }

//        [SwaggerSchema(Description = "Average result values per analyte.")]
//        public IEnumerable<ValuesDto> AverageResults { get; set; }

//        [SwaggerSchema(Description = "Client's name.")]
//        public string ClientName { get; set; }

//        [SwaggerSchema(Description = "Unique identifier assigned by Confident Cannabis.")]
//        public string ConfidentCannabisId { get; set; }

//        [SwaggerSchema(Description = "Identifier for the laboratory.")]
//        public int LabId { get; set; }

//        [SwaggerSchema(Description = "Laboratory's internal sample number.")]
//        public int LabSampleNr { get; set; }

//        [SwaggerSchema(Description = "Client's cannabis license number.")]
//        public string LicenseNumber { get; set; }

//        [SwaggerSchema(Description = "The Metrc package number associated with the test.")]
//        public string MetrcPackageNr { get; set; }

//        [SwaggerSchema(Description = "Date when the sample was received by the lab.")]
//        public DateTime? ReceivedOn { get; set; }

//        [SwaggerSchema(Description = "Brand of the item being tested.")]
//        public string ItemBrand { get; set; }

//        [SwaggerSchema(Description = "Sample identifier.")]
//        public int SampleId { get; set; }

//        [SwaggerSchema(Description = "Source package number associated with the sample.")]
//        public string SourcePackageNr { get; set; }
//    }

//    public class CientBulkExportResultDto
//    {
//        [SwaggerSchema(Description = "The name of the analyte being tested.")]
//        public string AnalyteName { get; set; }

//        [SwaggerSchema(Description = "The average result of the analyte measurement.")]
//        public double? AverageResult { get; set; }

//        [SwaggerSchema(Description = "The average percentage of the analyte measurement.")]
//        public double? AveragePc { get; set; }

//        [SwaggerSchema(Description = "Indicates if the analyte test passed or failed.")]
//        public string PassFail { get; set; }

//        [SwaggerSchema(Description = "Status of the analyte test.")]
//        public string Status { get; set; }

//        [SwaggerSchema(Description = "Unique identifier assigned by Confident Cannabis.")]
//        public string ConfidentCannabisId { get; set; }

//        [SwaggerSchema(Description = "Client's name.")]
//        public string ClientName { get; set; }

//        [SwaggerSchema(Description = "Gross dry weight of the sample.")]
//        public double? GrossDryWeight { get; set; }

//        [SwaggerSchema(Description = "Gross wet weight of the sample.")]
//        public double? GrossWetWeight { get; set; }

//        [SwaggerSchema(Description = "Category of the item being tested.")]
//        public string ItemCategory { get; set; }

//        [SwaggerSchema(Description = "Client's cannabis license number.")]
//        public string LicenseNumber { get; set; }

//        [SwaggerSchema(Description = "The limit of detection for the analyte.")]
//        public double? Limit { get; set; }

//        [SwaggerSchema(Description = "The limit of quantitation for the analyte.")]
//        public double? Loq { get; set; }

//        [SwaggerSchema(Description = "Percentage of LOQ for the analyte.")]
//        public double? LoqPc { get; set; }

//        [SwaggerSchema(Description = "Identifier for the laboratory.")]
//        public int LabId { get; set; }

//        [SwaggerSchema(Description = "Laboratory's internal sample number.")]
//        public int LabSampleNr { get; set; }

//        [SwaggerSchema(Description = "The Metrc package number associated with the test.")]
//        public string MetrcPackageNr { get; set; }

//        [SwaggerSchema(Description = "Name of the panel under which the analyte is tested.")]
//        public string PanelName { get; set; }

//        [SwaggerSchema(Description = "Date when the sample was received by the lab.")]
//        public DateTime? ReceivedOn { get; set; }

//        [SwaggerSchema(Description = "Relative percentage difference between replicates.")]
//        public double? Rpd { get; set; }

//        [SwaggerSchema(Description = "Relative standard deviation of the analyte measurement.")]
//        public double? Rsd { get; set; }

//        [SwaggerSchema(Description = "Brand of the item being tested.")]
//        public string ItemBrand { get; set; }

//        [SwaggerSchema(Description = "Source package number associated with the sample.")]
//        public string SourcePackageNr { get; set; }

//        [SwaggerSchema(Description = "Standard deviation of the analyte measurement.")]
//        public double? Stdev { get; set; }

//        [SwaggerSchema(Description = "Number of significant digits to display in results.")]
//        public int SignificantDigits { get; set; }

//        [SwaggerSchema(Description = "Decimal format type used for results.")]
//        public DecimalFormatType DecimalFormatType { get; set; }

//        [SwaggerSchema(Description = "Date when the result is needed by the client.")]
//        public DateTime NeededBy { get; set; }

//        [SwaggerSchema(Description = "Date when the manifest is needed by the client.")]
//        public DateTime ManifestNeededBy { get; set; }

//        [SwaggerSchema(Description = "Type of the item being tested.")]
//        public string ItemType { get; set; }

//        [SwaggerSchema(Description = "The license category of the client.")]
//        public string ClientLicenseCategory { get; set; }

//        [SwaggerSchema(Description = "Strain of the sample.")]
//        public string Strain { get; set; }

//        [SwaggerSchema(Description = "Indicates if the test is a retest.")]
//        public string ReTest { get; set; }

//        [SwaggerSchema(Description = "Test category for the sample.")]
//        public string TestCategory { get; set; }

//        [SwaggerSchema(Description = "Date when the sample was tested.")]
//        public DateTime? DateTested { get; set; }

//        [SwaggerSchema(Description = "Source harvest associated with the sample.")]
//        public string SourceHarvest { get; set; }

//        [SwaggerSchema(Description = "Result based on serving size.")]
//        public double? ServingResult { get; set; }

//        [SwaggerSchema(Description = "Result based on the container size.")]
//        public double? ContainerResult { get; set; }

//        [SwaggerSchema(Description = "Lower bound for THC potency target.")]
//        public float? ThcPotencyTargetLow { get; set; }

//        [SwaggerSchema(Description = "Upper bound for THC potency target.")]
//        public float? ThcPotencyTargetHigh { get; set; }

//        [SwaggerSchema(Description = "Lower bound for CBD potency target.")]
//        public float? CbdPotencyTargetLow { get; set; }

//        [SwaggerSchema(Description = "Upper bound for CBD potency target.")]
//        public float? CbdPotencyTargetHigh { get; set; }
//    }

//    public class ValuesDto
//    {
//        [SwaggerSchema(Description = "Key associated with the value.")]
//        public string Key { get; set; }

//        [SwaggerSchema(Description = "Measured value.")]
//        public double? Value { get; set; }

//        [SwaggerSchema(Description = "Number of significant digits.")]
//        public int SignificantDigits { get; set; }

//        [SwaggerSchema(Description = "Decimal format type for the value.")]
//        public DecimalFormatType DecimalFormatType { get; set; }
//    }

//    public class ValuesResultDto
//    {
//        [SwaggerSchema(Description = "Number of significant digits.")]
//        public int SignificantDigits { get; set; }

//        [SwaggerSchema(Description = "Decimal format type for the value.")]
//        public DecimalFormatType DecimalFormatType { get; set; }

//        [SwaggerSchema(Description = "Panel name.")]
//        public string Panel { get; set; }

//        [SwaggerSchema(Description = "Analyte name.")]
//        public string Analyte { get; set; }

//        [SwaggerSchema(Description = "Sample identifier.")]
//        public int SampleId { get; set; }

//        [SwaggerSchema(Description = "Average percentage.")]
//        public double? AveragePc { get; set; }

//        [SwaggerSchema(Description = "Average result.")]
//        public double? AverageResult { get; set; }
//    }
//    public static class AnalytesBulkExportResultDtoExtensions
//    {
//        public static IList<AnalytesBulkExportWideResponse> ProjectToBulkExportResultDtos(
//            this IQueryable<Sample> sample, IQueryable<SamplePanel> samplePanels, IQueryable<SamplePanelAnalyte> samplePanelAnalytes)
//        {
//            //var panelTypes = new[] { Panel.PanelTypes.Cannabinoid, Panel.PanelTypes.Terpenes };
//            var analytes = samplePanelAnalytes.Select(x => new { panelId = x.SamplePanelId, analyteName = x.Analyte.Name, averagePc = x.AveragePc, averageResult = x.AverageResult });
//            var panels = samplePanels.Select(x => new { sampleId = x.SampleId, panelId = x.Id, panelName = x.Panel.Name, significantDigits = x.Panel.SignificantDigits, decimalFormatType = x.Panel.DecimalFormatType });
//            var result = panels.Join(analytes,
//                a => a.panelId,
//                p => p.panelId,
//                (panel, analyte) => new { panel, analyte }).Select(x => new ValuesResultDto { SignificantDigits = x.panel.significantDigits, DecimalFormatType = x.panel.decimalFormatType, SampleId = x.panel.sampleId, AverageResult = x.analyte.averageResult, Analyte = x.analyte.analyteName, AveragePc = x.analyte.averagePc, Panel = x.panel.panelName });

//            var ret = sample
//                .Where(s => !s.Deleted)
//                .Select(s => new AnalytesBulkExportWideResponse
//                {
//                    ClientName = s.Manifest.ClientStateLicense.Client.Name,
//                    ConfidentCannabisId = s.ConfidentCannabisId,
//                    LabId = s.LabId,
//                    LabSampleNr = s.LabSampleNr,
//                    LicenseNumber = s.Manifest.ClientStateLicense.LicenseNumber,
//                    MetrcPackageNr = s.MetrcPackageNr,
//                    ReceivedOn = s.ReceivedOn,
//                    SourcePackageNr = s.SourcePackageNr,
//                    ItemBrand = s.ItemBrand,
//                    SampleId = s.Id
//                }).ToList();
//            foreach (var item in ret)
//            {
//                var sampleValues = result.Where(x => x.SampleId == item.SampleId).ToList();
//                item.AverageResults = sampleValues.Select(x => new ValuesDto() { Key = $"{x.Panel}-{x.Analyte}-AverageResults", Value = x.AverageResult, SignificantDigits = x.SignificantDigits, DecimalFormatType = x.DecimalFormatType });
//                item.AveragePc = sampleValues.Select(x => new ValuesDto() { Key = $"{x.Panel}-{x.Analyte}-AveragePc", Value = x.AveragePc, SignificantDigits = x.SignificantDigits, DecimalFormatType = x.DecimalFormatType });
//            }

//            return ret;
//        }

//        public static IQueryable<CientBulkExportResultDto> ProjectToClientBulkExportResultDtos(
//            this IQueryable<SamplePanelAnalyte> sampleAnalyte)
//        {
//            var ret = sampleAnalyte
//                .Where(s => !s.Deleted)
//                .Select(spa => new CientBulkExportResultDto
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
//                    Status = spa.SamplePanel.LabBatchSamplePanels.Where(l => l.Deleted == false && l.Active == true).Select(l => l.Status.GetEnumDescription()).FirstOrDefault(),
//                    NeededBy = spa.SamplePanel.AssayRequests.Any(ar => ar.FromManifest) ? spa.SamplePanel.AssayRequests.Where(ar => ar.FromManifest)
//                              .Max(ar => ar.NeededBy): DateTime.MinValue,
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
//                    ThcPotencyTargetLow = spa.SamplePanel.Sample.ThcPotencyTargetLow,
//                    ThcPotencyTargetHigh = spa.SamplePanel.Sample.ThcPotencyTargetHigh,
//                    CbdPotencyTargetLow = spa.SamplePanel.Sample.CbdPotencyTargetLow,
//                    CbdPotencyTargetHigh = spa.SamplePanel.Sample.CbdPotencyTargetHigh,
//                    ManifestNeededBy = spa.SamplePanel.Sample.Manifest.Samples.SelectMany(s => s.SamplePanels).SelectMany(sp => sp.AssayRequests).Any(ar => ar.FromManifest) ? spa.SamplePanel.Sample.Manifest.Samples.SelectMany(s => s.SamplePanels).SelectMany(sp => sp.AssayRequests).Where(ar => ar.FromManifest).Max(ar => ar.NeededBy): DateTime.MinValue
//                });

//            return ret;
//        }
//    }
//}
