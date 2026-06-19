using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Business.Lims6000.Analysis
{
    public interface IQCValidationService
    {
        Task Validate(AnalyticalBatchSample anBatchSample);

        Task<ControlSampleSopSpecificationDto?> GetControlDto(AnalyticalBatchSample anBatchSample,
            NCLimsContext? context = null);
    }

    public class QCValidationService(INCLimsContextFactory ctxFactory) : IQCValidationService
    {
        public async Task Validate(AnalyticalBatchSample anBatchSample)
        {
            var controlDto = await GetControlDto(anBatchSample);

            if (controlDto is null) throw new InvalidOperationException("Sample is not a control sample.");

            anBatchSample.QCMethod = controlDto.QCMethod();

            foreach (var result in anBatchSample.SampleAnalyteResults)
            {
                result.QCStatus = null;
                var doQc = QCConditionSatisfied(controlDto, result);
                if (doQc is null) continue;
                if (!doQc.Value)
                {
                    result.QCStatus = QCStatus.NoQCPerCondition;
                    continue;
                }

                switch (controlDto.ControlSampleSpecification.PassCriteria)
                {
                    case ControlSamplePassCriteria.TBD:
                        break;
                    case ControlSamplePassCriteria.NotDetected:
                        ValidateNotDetected(controlDto, result);
                        break;
                    case ControlSamplePassCriteria.Detected:
                        ValidateDetected(controlDto, result);
                        break;
                    case ControlSamplePassCriteria.LessThanILLOQ:
                        ValidateLessThanIlloq(controlDto, result);
                        break;
                    case ControlSamplePassCriteria.LessThanFactor:
                        ValidateLessThanFactor(controlDto, result);
                        break;
                    case ControlSamplePassCriteria.PercentRecoveryWithinTargetRange:
                        await ValidatePercentRecoveryWithinTargetRange(controlDto, result);
                        break;
                    case ControlSamplePassCriteria.PlusMinus_Factor1_x_StdDev_Internal:
                        await ValidatePlusMinus_Factor_x_StdDev_Internal(controlDto, anBatchSample);
                        break;
                    case ControlSamplePassCriteria.PlusMinus_Factor1_x_StdDev_Historical:
                        await ValidatePlusMinus_Factor_x_StdDev_Historical(controlDto, result);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            await SampleValidationSummary(anBatchSample, controlDto);

        }

        private async Task SampleValidationSummary(AnalyticalBatchSample anBatchSample,
            ControlSampleSopSpecificationDto controlDto)
        {
            if (anBatchSample.SampleAnalyteResults.All(sar => sar.QCStatus == null))
                anBatchSample.QCStatus = null;

            else if (anBatchSample.SampleAnalyteResults.Any(sar => sar.QCStatus == null))
                anBatchSample.QCStatus = QCStatus.MissingData;

            else if (anBatchSample.SampleAnalyteResults.Any(sar => sar.QCStatus == QCStatus.Fail))
                anBatchSample.QCStatus = QCStatus.Fail;

            else anBatchSample.QCStatus = QCStatus.Pass;
        }

        public async Task<ControlSampleSopSpecificationDto?> GetControlDto(AnalyticalBatchSample anBatchSample, NCLimsContext? context = null)
        {
            await using var localCtx = ctxFactory.Create;

            var ctx = context ?? localCtx;
            ControlSampleSopSpecificationDto? controlDto = null;
            if (anBatchSample is AnalyticalBatchControlSample anBatchControlSample)
            {
                controlDto = await
                    (from abs in ctx.AnalyticalBatchControlSamples
                        where abs.Id == anBatchSample.Id
                        let sopControlSample = abs.AnalyticalBatchSopControlSample
                        let sopControlSampleSpecification = sopControlSample.ControlSampleSpecification
                        let sopControlSampleAnalyteSpecifications = sopControlSample.ControlSampleAnalyteSopSpecifications.ToList()
                        select new ControlSampleSopSpecificationDto
                        {
                            QCFactor1 = sopControlSample.QCFactor1,
                            QCFactor2 = sopControlSample.QCFactor2,
                            QCTargetRangeHigh = sopControlSample.QCTargetRangeHigh,
                            QCTargetRangeLow = sopControlSample.QCTargetRangeLow,
                            ControlSampleSpecification = sopControlSampleSpecification,
                            AnalyticalBatchControlAnalyteSopSpecifications = sopControlSample.ControlSampleAnalyteSopSpecifications.ToList()
                        }).SingleOrDefaultAsync()!;
            }
            else if (anBatchSample is AnalyticalBatchPrepControlSample anBatchPrepControlSample)
            {
                if (anBatchPrepControlSample.PrepBatchSample is PrepBatchManifestSample)
                    throw new InvalidOperationException(
                        $"AnalysisBatchSampleId: {anBatchSample.Id } - There is no control information for PrepBatchDupManifestControlSample");

                controlDto = await
                    (from pbs in ctx.PrepBatchControlSamples
                        where pbs.Id == anBatchPrepControlSample.PrepBatchSampleId
                        let sopControlSample = pbs.PrepBatchSopControlSample
                        let sopControlSampleSpecification = sopControlSample.ControlSampleSpecification
                        let sopControlSampleAnalyteSpecifications =
                            sopControlSample.ControlSampleAnalyteSopSpecifications.ToList()
                        select new ControlSampleSopSpecificationDto
                        {
                            QCFactor1 = sopControlSample.QCFactor1,
                            QCFactor2 = sopControlSample.QCFactor2,
                            QCTargetRangeHigh = sopControlSample.QCTargetRangeHigh,
                            QCTargetRangeLow = sopControlSample.QCTargetRangeLow,
                            ControlSampleSpecification = sopControlSampleSpecification,
                            PrepBatchControlSampleAnalyteSopSpecifications = sopControlSampleAnalyteSpecifications
                        }).SingleOrDefaultAsync()!;
            }
            else
            {
                throw new InvalidOperationException(
                    $"No control information found for AnalyticalBatchSample with ID: {anBatchSample.Id}");
            }

            var units = await ctx.AnalyticalBatchSamples
                .Where(s => s.Id == anBatchSample.Id)
                .Select(s => new
                {
                    s.AnalyticalBatch.AnalyticalBatchSop.MeasuredUnits,
                    s.AnalyticalBatch.AnalyticalBatchSop.ReportingUnits
                })
                .SingleAsync();


            controlDto.TargetUnits = controlDto.ControlSampleSpecification.QCSource switch
            {
                ControlSampleQCSource.MeasuredResult => units.MeasuredUnits,
                ControlSampleQCSource.Concentration => units.ReportingUnits,
                ControlSampleQCSource.PeakArea_InternalStdAnalyte => "Count",
                ControlSampleQCSource.RDP => "%",
                _ => throw new ArgumentOutOfRangeException()
            };
            return controlDto;
        }

        private async Task ValidatePercentRecoveryWithinTargetRange(ControlSampleSopSpecificationDto controlDto, AnalyticalBatchSampleAnalyteResult result)
        {
            var recoveryTarget = controlDto.ControlSampleAnalyteSopSpecifications
                .SingleOrDefault(cssp => cssp.AnalyteId == result.AnalyticalBatchSopAnalyte.AnalyteId);

            if (recoveryTarget == null || recoveryTarget.ExpectedRecovery is 0D)
                //throw new InvalidOperationException("Control Sample has no control analyte specification or expectedRecovery is 0.");
                return;

            var source = controlDto.GetSource(result);

            if (source == null) return;
            
            var recovery = (source.Value / recoveryTarget.ExpectedRecovery) * 100D;
            var pass = controlDto.QCTargetRangeLow < recovery && recovery < controlDto.QCTargetRangeHigh ;

            result.QCStatus = pass ? QCStatus.Pass : QCStatus.Fail;
            result.QCPercentRecovery = recovery;
        }

        private async Task ValidatePlusMinus_Factor_x_StdDev_Historical(ControlSampleSopSpecificationDto controlDto, AnalyticalBatchSampleAnalyteResult result)
        {
            throw new NotImplementedException();
        }

        private async Task ValidatePlusMinus_Factor_x_StdDev_Internal(ControlSampleSopSpecificationDto controlDto,
            AnalyticalBatchSample anBatchSample)
        {
            throw new NotImplementedException();
        }

        private void ValidateLessThanFactor(ControlSampleSopSpecificationDto controlDto,
            AnalyticalBatchSampleAnalyteResult result)
        {
            var source = controlDto.GetSource(result);
            if (source is null || controlDto.QCFactor1 is null) return;

            var pass = source.Value < controlDto.QCFactor1;
            result.QCStatus = pass ? QCStatus.Pass : QCStatus.Fail;
        }

        private void ValidateLessThanIlloq(ControlSampleSopSpecificationDto controlDto, AnalyticalBatchSampleAnalyteResult result)
        {
            var source = controlDto.GetSource(result);
            if (source is null || result.InstrumentLLoq is null) return;
            var pass = source.Value < result.InstrumentLLoq.Value;
            result.QCStatus = pass ? QCStatus.Pass : QCStatus.Fail;
        }

        private void ValidateDetected(ControlSampleSopSpecificationDto controlDto, AnalyticalBatchSampleAnalyteResult result)
        {
            var source = controlDto.GetSource(result);
            if (source is null) return;
            var pass = source > 0D;
            result.QCStatus = pass ? QCStatus.Pass : QCStatus.Fail;
        }

        private void ValidateNotDetected(ControlSampleSopSpecificationDto controlDto, AnalyticalBatchSampleAnalyteResult result)
        {
            var source = controlDto.GetSource(result);
            if (source is null) return;
            var pass = source == 0D;
            result.QCStatus = pass ? QCStatus.Pass : QCStatus.Fail;
        }

        private bool? QCConditionSatisfied(ControlSampleSopSpecificationDto controlDto, AnalyticalBatchSampleAnalyteResult result)
        {
            switch (controlDto.ControlSampleSpecification.QCCondition)
            {
                case QCCondition.None:
                    return true;
                case QCCondition.GreaterThan_Factor2_x_LLOQ:
                    var source = controlDto.GetSource(result);
                    if (source is null || controlDto.QCFactor2 is null || result.LLoq is null) return null;
                    return source > controlDto.QCFactor2 * result.LLoq;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}
