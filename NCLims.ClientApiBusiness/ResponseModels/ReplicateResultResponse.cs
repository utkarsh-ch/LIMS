//using NCLims.Models;
//using NCLims.Models.Enums;
//using Swashbuckle.AspNetCore.Annotations;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace NCLims.ClientApiBusiness.ResponseModels
//{
//    public class ReplicateResultResponse
//    {
//        [SwaggerSchema(Description = "Unique identifier for the replicate result.")]
//        public int ReplicateResultId { get; set; }

//        [SwaggerSchema(Description = "The name of the analyte being tested.")]
//        public string AnalyteName { get; set; }

//        [SwaggerSchema(Description = "The CAS number associated with the analyte, if applicable.")]
//        public string AnalyteCas { get; set; }

//        [SwaggerSchema(Description = "The unit of measurement used for the potency result.")]
//        public PotencyTargetUnitEnum? Uom { get; set; }

//        [SwaggerSchema(Description = "The calculated result based on the inputs provided.")]
//        public double? Result => Uom == null ? null :
//            (Uom.Value == PotencyTargetUnitEnum.Percentage
//            ? 100 * (ExtractionVolume * DilutionFactor * MeasuredConcentration / SampleWeight)
//            : (ExtractionVolume * DilutionFactor * MeasuredConcentration / SampleWeight));

//        [SwaggerSchema(Description = "The measured concentration of the analyte in the replicate.")]
//        public double MeasuredConcentration { get; set; }

//        [SwaggerSchema(Description = "The sample weight used in the replicate analysis.")]
//        public double? SampleWeight { get; set; }

//        [SwaggerSchema(Description = "The dilution factor applied during the analysis.")]
//        public double? DilutionFactor { get; set; }

//        [SwaggerSchema(Description = "The extraction volume used in the analysis.")]
//        public double? ExtractionVolume { get; set; }

//        [SwaggerSchema(Description = "The date when the analyte was tested.")]
//        public DateTime TestedOn { get; set; }
//    }

//    public static class ReplicateResultModelDtoExtensions
//    {
//        public static IQueryable<ReplicateResultResponse> ProjectToReplicateResultDtos(
//            this IQueryable<ReplicateResult> replicateResults)
//        {
//            var ret = replicateResults
//                .Where(s => !s.Deleted)
//                .Select(s => new ReplicateResultResponse
//                {
//                    ReplicateResultId = s.Id,
//                    AnalyteCas = s.Analyte.Cas,
//                    AnalyteName = s.Analyte.Name,
//                    MeasuredConcentration = s.MeasuredResult,
//                    ExtractionVolume = s.RawResult.RawDataFile.ExtractionVolumeL,
//                    DilutionFactor = s.RawResult.RawDataFile.FinalDilutionFactor,
//                    SampleWeight = s.RawResult.RawDataFile.WetWeightG,
//                    Uom = s.SamplePanelAnalyte.SamplePanel.Sample.PotencyTargetUnit,
//                    TestedOn = s.AcquiredOn
//                });


//            return ret;
//        }


//    }
//}
