using NCLims.Models.Enums;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.ClientApiBusiness.ResponseModels
{
    public class AnalytesBulkExportResponse
    {
        [SwaggerSchema(Description = "The name of the analyte being tested.")]
        public string AnalyteName { get; set; }

        [SwaggerSchema(Description = "The average result of the analyte measurement.")]
        public double? AverageResult { get; set; }

        [SwaggerSchema(Description = "The average percentage of the analyte measurement.")]
        public double? AveragePc { get; set; }

        [SwaggerSchema(Description = "Indicates whether the analyte passed or failed the test.")]
        public string PassFail { get; set; }

        [SwaggerSchema(Description = "The current status of the analyte testing process.")]
        public string Status { get; set; }

        [SwaggerSchema(Description = "The unique identifier assigned by Confident Cannabis.")]
        public string ConfidentCannabisId { get; set; }

        [SwaggerSchema(Description = "The name of the client who submitted the sample.")]
        public string ClientName { get; set; }

        [SwaggerSchema(Description = "Gross dry weight of the sample.")]
        public double? GrossDryWeight { get; set; }

        [SwaggerSchema(Description = "Gross wet weight of the sample.")]
        public double? GrossWetWeight { get; set; }

        [SwaggerSchema(Description = "Category of the item being tested.")]
        public string ItemCategory { get; set; }

        [SwaggerSchema(Description = "Client's cannabis license number.")]
        public string LicenseNumber { get; set; }

        [SwaggerSchema(Description = "The limit of detection for the analyte.")]
        public double? Limit { get; set; }

        [SwaggerSchema(Description = "The limit of quantitation for the analyte.")]
        public double? Loq { get; set; }

        [SwaggerSchema(Description = "Percentage of LOQ for the analyte.")]
        public double? LoqPc { get; set; }

        [SwaggerSchema(Description = "Identifier for the laboratory.")]
        public int LabId { get; set; }

        [SwaggerSchema(Description = "Laboratory's internal sample number.")]
        public int LabSampleNr { get; set; }

        [SwaggerSchema(Description = "The Metrc package number associated with the test.")]
        public string MetrcPackageNr { get; set; }

        [SwaggerSchema(Description = "Name of the panel under which the analyte is tested.")]
        public string PanelName { get; set; }

        [SwaggerSchema(Description = "Date when the sample was received by the lab.")]
        public DateTime? ReceivedOn { get; set; }

        [SwaggerSchema(Description = "Relative percentage difference between replicates.")]
        public double? Rpd { get; set; }

        [SwaggerSchema(Description = "Relative standard deviation of the analyte measurement.")]
        public double? Rsd { get; set; }

        [SwaggerSchema(Description = "The brand of the item being tested.")]
        public string ItemBrand { get; set; }

        [SwaggerSchema(Description = "Source package number associated with the sample.")]
        public string SourcePackageNr { get; set; }

        [SwaggerSchema(Description = "Standard deviation of the analyte measurement.")]
        public double? Stdev { get; set; }

        [SwaggerSchema(Description = "Number of significant digits to display in results.")]
        public int SignificantDigits { get; set; }

        [SwaggerSchema(Description = "Decimal format type used for results.")]
        public DecimalFormatType DecimalFormatType { get; set; }

        [SwaggerSchema(Description = "Date when the result is needed by the client.")]
        public DateTime NeededBy { get; set; }

        [SwaggerSchema(Description = "Date when the manifest is needed by the client.")]
        public DateTime ManifestNeededBy { get; set; }

        [SwaggerSchema(Description = "The type of item being tested.")]
        public string ItemType { get; set; }

        [SwaggerSchema(Description = "The license category of the client.")]
        public string ClientLicenseCategory { get; set; }

        [SwaggerSchema(Description = "The strain associated with the sample.")]
        public string Strain { get; set; }

        [SwaggerSchema(Description = "Indicates if the test is a retest.")]
        public string ReTest { get; set; }

        [SwaggerSchema(Description = "Category of the test being performed.")]
        public string TestCategory { get; set; }

        [SwaggerSchema(Description = "Date when the sample was tested.")]
        public DateTime? DateTested { get; set; }

        [SwaggerSchema(Description = "Source harvest associated with the sample.")]
        public string SourceHarvest { get; set; }

        [SwaggerSchema(Description = "Result based on serving size.")]
        public double? ServingResult { get; set; }

        [SwaggerSchema(Description = "Result based on the container size.")]
        public double? ContainerResult { get; set; }

        [SwaggerSchema(Description = "THC potency target lower bound. Obsolete, use SamplePanelAnalyte.")]
        [Obsolete("Value now in SamplePanelAnalyte", false)]
        public float? ThcPotencyTargetLow { get; set; }

        [SwaggerSchema(Description = "THC potency target upper bound. Obsolete, use SamplePanelAnalyte.")]
        [Obsolete("Value now in SamplePanelAnalyte", false)]
        public float? ThcPotencyTargetHigh { get; set; }

        [SwaggerSchema(Description = "CBD potency target lower bound. Obsolete, use SamplePanelAnalyte.")]
        [Obsolete("Value now in SamplePanelAnalyte", false)]
        public float? CbdPotencyTargetLow { get; set; }

        [SwaggerSchema(Description = "CBD potency target upper bound. Obsolete, use SamplePanelAnalyte.")]
        [Obsolete("Value now in SamplePanelAnalyte", false)]
        public float? CbdPotencyTargetHigh { get; set; }

        [SwaggerSchema(Description = "Potency target lower bound.")]
        public float? PotencyTargetLow { get; set; }

        [SwaggerSchema(Description = "Potency target upper bound.")]
        public float? PotencyTargetHigh { get; set; }
    }
}
