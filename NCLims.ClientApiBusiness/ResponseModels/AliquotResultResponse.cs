
using NCLims.Models.Enums;
using Swashbuckle.AspNetCore.Annotations;

namespace NCLims.ClientApiBusiness.ResponseModels
{
    public class AliquotResultResponse
    {
        [SwaggerSchema(Description = "Name of the client who submitted the sample")]
        public string ClientName { get; set; }

        [SwaggerSchema(Description = "Unique identifier assigned by Confident Cannabis")]
        public string ConfidentCannabisId { get; set; }

        [SwaggerSchema(Description = "Identifier for the laboratory")]
        public int LabId { get; set; }

        [SwaggerSchema(Description = "Laboratory's internal sample number")]
        public int LabSampleNr { get; set; }

        [SwaggerSchema(Description = "Client's cannabis license number")]
        public string LicenseNumber { get; set; }

        [SwaggerSchema(Description = "The Metrc package number associated with the test")]
        public string MetrcPackageNr { get; set; }

        [SwaggerSchema(Description = "The list of analytes tested in the sample")]
        public List<AliquotAnalyteResponse> Analytes { get; set; } = new List<AliquotAnalyteResponse>();
    }

    public class AliquotAnalyteResponse
    {
        [SwaggerSchema(Description = "The name of the analyte being tested")]
        public string AnalyteName { get; set; }

        [SwaggerSchema(Description = "The CAS number associated with the analyte (if applicable)")]
        public string Cas { get; set; }

        [SwaggerSchema(Description = "The average result of the analyte measurement")]
        public double? AverageResult { get; set; }

        [SwaggerSchema(Description = "The formatted average result of the analyte measurement")]
        public string AverageResultFmt { get; set; }

        [SwaggerSchema(Description = "The average percentage of the analyte measurement")]
        public double? AveragePc { get; set; }

        [SwaggerSchema(Description = "The formatted average percentage of the analyte measurement")]
        public string AveragePcFmt { get; set; }

        [SwaggerSchema(Description = "Indicates whether the potency is off the target range")]
        public bool PotencyOffTarget { get; set; }

        [SwaggerSchema(Description = "The lower limit of the potency target range")]
        public float? PotencyTargetLow { get; set; }

        [SwaggerSchema(Description = "The upper limit of the potency target range")]
        public float? PotencyTargetHigh { get; set; }

        [SwaggerSchema(Description = "The list of replicate responses associated with this analyte")]
        public List<AliquotReplicateResponse> Replicates { get; set; } = new List<AliquotReplicateResponse>();
    }

    public class AliquotReplicateResponse
    {
        [SwaggerSchema(Description = "The replicate number for identification")]
        public int ReplicateNumber { get; set; }

        [SwaggerSchema(Description = "The measured concentration of the analyte in the replicate")]
        public double MeasuredConcentration { get; set; }

        [SwaggerSchema(Description = "The sample weight used in the replicate analysis")]
        public double? SampleWeight { get; set; }

        [SwaggerSchema(Description = "The dilution factor applied during the analysis")]
        public double? DilutionFactor { get; set; }

        [SwaggerSchema(Description = "The extraction volume used in the analysis")]
        public double? ExtractionVolume { get; set; }

        [SwaggerSchema(Description = "The unit of measurement used for the potency result")]
        public PotencyTargetUnitEnum? Uom { get; set; }

        [SwaggerSchema(Description = "The calculated result based on the inputs provided")]
        public double? Result => Uom == null ? null :
            (Uom.Value == PotencyTargetUnitEnum.Percentage
            ? 100 * (ExtractionVolume * DilutionFactor * MeasuredConcentration / SampleWeight)
            : (ExtractionVolume * DilutionFactor * MeasuredConcentration / SampleWeight));
    }
}
