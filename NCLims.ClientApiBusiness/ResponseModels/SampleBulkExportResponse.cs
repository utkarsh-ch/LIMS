//using NCLims.Models.Enums;
//using NCLims.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using NCLims.Utilities;
//using DocumentFormat.OpenXml.EMMA;
//using NCLims.Business;
//using Swashbuckle.AspNetCore.Annotations;

//namespace NCLims.ClientApiBusiness.ResponseModels
//{
//    public class SampleBulkExportResultResponse
//    {
//        public List<SampleBulkExportResponse> Samples { get; set; }
//        public int TotalRecords { get; set; }
//    }
//    public class SampleBulkExportResponse
//    {
//        [SwaggerSchema(Description = "The name of the client submitting the sample.")]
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

//        [SwaggerSchema(Description = "The date when the sample was received by the lab.")]
//        public DateTime? ReceivedOn { get; set; }

//        [SwaggerSchema(Description = "The date when the result is needed by the client.")]
//        public DateTime? NeededBy { get; set; }

//        [SwaggerSchema(Description = "Brand of the item being tested.")]
//        public string ItemBrand { get; set; }

//        [SwaggerSchema(Description = "Sample identifier.")]
//        public int SampleId { get; set; }

//        [SwaggerSchema(Description = "Source package number associated with the sample.")]
//        public string SourcePackageNr { get; set; }

//        [SwaggerSchema(Description = "The unit of measurement used for potency calculations.")]
//        public PotencyTargetUnitEnum? PotencyTargetUnit { get; set; }

//        [SwaggerSchema(Description = "The type of potency target.")]
//        public PotencyTargetType? PotencyTargetType { get; set; }

//        [SwaggerSchema(Description = "List of analytes included in the bulk export.")]
//        public List<SampleAnalytesBulkExportResultResponse> Analytes { get; set; }
//    }

//    public class SampleAnalytesBulkExportResultResponse
//    {
//        [SwaggerSchema(Description = "The name of the analyte being tested.")]
//        public string AnalyteName { get; set; }

//        [SwaggerSchema(Description = "The CAS number associated with the analyte, if applicable.")]
//        public string Cas { get; set; }

//        [SwaggerSchema(Description = "The average result of the analyte measurement.")]
//        public double? AverageResult { get; set; }

//        [SwaggerSchema(Description = "Formatted average result of the analyte measurement.")]
//        public string AverageResultFmt { get; set; }

//        [SwaggerSchema(Description = "The average percentage of the analyte measurement.")]
//        public double? AveragePc { get; set; }

//        [SwaggerSchema(Description = "Formatted average percentage of the analyte measurement.")]
//        public string AveragePcFmt { get; set; }

//        [SwaggerSchema(Description = "Indicates if the potency is off target.")]
//        public bool PotencyOffTarget { get; set; }

//        [SwaggerSchema(Description = "The lower limit of the potency target range.")]
//        public float? PotencyTargetLow { get; set; }

//        [SwaggerSchema(Description = "The upper limit of the potency target range.")]
//        public float? PotencyTargetHigh { get; set; }
//    }

//    public static class SampleBulkExportResultModelDtoExtensions
//    {
//        public static IQueryable<SampleBulkExportResponse> ProjectToBulkExportResultDtos(
//            this IQueryable<Sample> sample)
//        {
//            var ret = sample
//                .Where(s => !s.Deleted)
//                .Select(s => new SampleBulkExportResponse
//                {
//                    ClientName = s.Manifest.ClientStateLicense.Client.Name,
//                    ConfidentCannabisId = s.ConfidentCannabisId,
//                    LabId = s.LabId,
//                    LabSampleNr = s.LabSampleNr,
//                    LicenseNumber = s.Manifest.ClientStateLicense.LicenseNumber,
//                    MetrcPackageNr = s.MetrcPackageNr,
//                    ReceivedOn = s.ReceivedOn,
//                    NeededBy = s.SamplePanels.SelectMany(sp => sp.AssayRequests).Any(ar => ar.FromManifest) ? s.SamplePanels.SelectMany(sp => sp.AssayRequests).Where(ar => ar.FromManifest).Max(ar => ar.NeededBy) : DateTime.MinValue,
//                    SourcePackageNr = s.SourcePackageNr,
//                    ItemBrand = s.ItemBrand,
//                    SampleId = s.Id,
//                    PotencyTargetType = s.PotencyTargetType,
//                    PotencyTargetUnit = s.PotencyTargetUnit,
//                    Analytes = s.SamplePanels.Where(sp => sp.Panel.Slug == "POT")
//                    .SelectMany(sp => sp.SamplePanelAnalytes)
//                     .Select(analyte => new SampleAnalytesBulkExportResultResponse
//                     {
//                         AnalyteName = analyte.Analyte.Name,
//                         Cas = analyte.Analyte.Cas,
//                         AveragePc = analyte.AveragePc,
//                         AverageResult = analyte.AverageResult,
//                         PotencyOffTarget = analyte.PotencyOffTarget,
//                         PotencyTargetHigh = analyte.PotencyTargetHigh,
//                         PotencyTargetLow = analyte.PotencyTargetLow,
//                         AverageResultFmt = analyte.AverageResult.FormatDouble(analyte.SamplePanel.Panel.SignificantDigits, analyte.SamplePanel.Panel.DecimalFormatType),
//                         AveragePcFmt = analyte.AveragePc.FormatDouble(analyte.SamplePanel.Panel.SignificantDigits, analyte.SamplePanel.Panel.DecimalFormatType)
//                     }).ToList()
//                });


//            return ret;
//        }


//    }
//}
