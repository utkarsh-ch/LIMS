using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EnumerableExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using NCLims.Business.Lims6000.Analysis;
using NCLims.Data;
using NCLims.Models;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;

namespace NCLims.Business.Lims6000.Results;

[Obsolete("Redo to use Lims6000 schema", false)]
public interface IResultService
{
    Task<List<RawSampleResultsVm>> RawDataResults(int analyticalBatchId);
    Task<PrepBatchBatchResultsVm> GetPrepBatchResultsVm(int prepBatchId);
    Task<InternalStandardResultsVm> GetInternalStandardResultsVm(int analyticalBatchId);

    Task<BlankStandardResultVm> GetAnalyticalBlankStandardResultsVm(int analyticalBatchId,
        ControlSampleType controlSampleType);

    Task<RecoveryResultsVm> GetRecoveryResults(int analyticalBatchId, ControlSampleType controlSampleType);

    Task<IndependentCalibrationVerificationResultVm> GetAnalyticalIndependentCalibrationVerificationResultsVm(int analyticalBatchId,
        ControlSampleType controlSampleType);

    Task<int> GetAnalyticalBatchId(int labSampleNr);
    Task<int> GetPrepBatchId(int labSampleNr);
}

public class ResultService(NCLimsContextFactory contextFactory, IQCValidationService qcValidationService) : IResultService
{
    public async Task<List<RawSampleResultsVm>> RawDataResults(int analyticalBatchId)
    {
        await using var ctx = contextFactory.Create;

        var x = await ctx.AnalyticalBatchSops.ToListAsync();

        var rawPrepManifestSampleResultsFuture = await ctx.AnalyticalBatchPrepSamples
            .Where(abs => abs.AnalyticalBatchId == analyticalBatchId)
            .Select(abs => new RawSampleResultsVm
            {
                AnalyticalBatchSampleId = abs.Id,
                SampleOrder = abs.SampleOrder,
                AnalyticaBatchNr = abs.AnalyticalBatch.LabBatchId,
                DataFileName = abs.InstrumentSample.InstrumentFile.FileStorage.FileName,
                SampleName = abs.PrepBatchSample.BatchSampleNr,
                LimsStatus = "tbd",  // TODO
                AnalysisDate = abs.AnalyzedOn,
                Vial = abs.InstrumentSample.Vial,
                Type = ControlSampleType.None.ToString(),
                SampleWeightG = abs.PrepBatchSample.SampleWeightG,
                VolumeL = abs.PrepBatchSample.ExtractionVolumeMl,
                Excluded = abs.Excluded,
                RawReadingUnits = abs.AnalyticalBatch.AnalyticalBatchSop.MeasuredUnits,
                ConcentrationUnits = abs.AnalyticalBatch.AnalyticalBatchSop.ReportingUnits,
                DecimalFormatType = abs.AnalyticalBatch.AnalyticalBatchSop.DecimalFormatType,
                Precision = abs.AnalyticalBatch.AnalyticalBatchSop.SignificantDigits,
                RawResultsAnalytes = abs.SampleAnalyteResults
                    .OrderBy(sar => sar.AnalyticalBatchSopAnalyte.AnalystDisplayOrder)
                    .Select(sar => new RawResultsAnalytesVm
                {
                    AnalyteName = sar.AnalyticalBatchSopAnalyte.Analyte.Name,
                    MeasuredResult = sar.MeasuredResult,
                    Concentration = sar.Concentration
                }).ToList(),
            }).ToListAsync();

        //var analyticalPrepControlInfo = await ctx.PrepBatchControlSamples
        //    .Where()
        //    .ToListAsync();

        var rawAnalyticalBatchControlSampleResultsFuture = await ctx.AnalyticalBatchControlSamples
            .Where(abs => abs.AnalyticalBatchId == analyticalBatchId)
            .Select(abs => new RawSampleResultsVm
            {
                SampleOrder = abs.SampleOrder,
                AnalyticaBatchNr = abs.AnalyticalBatch.LabBatchId,
                DataFileName = abs.InstrumentSample.InstrumentFile.FileStorage.FileName,
                SampleName = abs.AnalyticalControlSampleName,
                LimsStatus = "tbd",
                AnalysisDate = abs.AnalyzedOn,
                Vial = abs.InstrumentSample.Vial,
                Type = abs.AnalyticalBatchSopControlSample.ControlSampleSpecification.ControlSampleType.ToString(),
                SampleWeightG = null,
                VolumeL = null,
                Excluded = abs.Excluded,
                RawReadingUnits = abs.AnalyticalBatch.AnalyticalBatchSop.MeasuredUnits,
                ConcentrationUnits = abs.AnalyticalBatch.AnalyticalBatchSop.ReportingUnits,
                DecimalFormatType = abs.AnalyticalBatch.AnalyticalBatchSop.DecimalFormatType,
                Precision = abs.AnalyticalBatch.AnalyticalBatchSop.SignificantDigits,
                RawResultsAnalytes = abs.SampleAnalyteResults.Select(sar => new RawResultsAnalytesVm
                {
                    AnalyteName = sar.AnalyticalBatchSopAnalyte.Analyte.Name,
                    MeasuredResult = sar.MeasuredResult,
                    Concentration = sar.Concentration
                }).ToList()
            }).ToListAsync();

        var allRawResults = rawAnalyticalBatchControlSampleResultsFuture
            .Concat(rawPrepManifestSampleResultsFuture)
            .OrderBy(r => r.SampleOrder)
            .ToList();

        return allRawResults;

    }

  
    public async Task<PrepBatchBatchResultsVm> GetPrepBatchResultsVm(int prepBatchId)
    {
        await using var ctx = contextFactory.Create;

        // ReSharper disable once EntityFramework.NPlusOne.IncompleteDataQuery
        var prepBatch = await ctx.PrepBatches
            .Include(pb => pb.PrepBatchSamples)
            .Where(pb => pb.Id == prepBatchId)
            .SingleOrDefaultAsync();

        var prepBatchSop = await ctx.PrepBatchSops
            .Include(pbsop => pbsop.PrepBatchSopControlSamples)
            .ThenInclude(pbsopctl => pbsopctl.ControlSampleSpecification)
            .Include(pbsop => pbsop.PrepBatchSopControlSamples)
            .ThenInclude(pbsopctl => pbsopctl.ControlSampleAnalyteSopSpecifications)
            .Where(pbsop => pbsop.Id == prepBatch.PrepBatchSopId)
            .SingleOrDefaultAsync();

        var anBatch = await ctx.AnalyticalBatches
            .Include(ab => ab.AnalyticalBatchSamples)
            .ThenInclude(abs => abs.SampleAnalyteResults)
            .Include(ab => ab.AnalyticalBatchSamples)
            .ThenInclude(abs => abs.InstrumentSample)
            .Where(ab => ab.Id == prepBatch.AnalyticalBatchId)
            .SingleOrDefaultAsync();

        var anBatchSop = await ctx.AnalyticalBatchSops
            .Include(absop => absop.AnalyticalBatchSopAnalytes)
            .ThenInclude(sopa => sopa.Analyte)
            .Where(absop => absop.Id == anBatch.AnalyticalBatchSopId)
            .SingleOrDefaultAsync();

        var firstTestSampleAnalytes = anBatch.AnalyticalBatchSamples
            .OfType<AnalyticalBatchPrepSample>()
            .First().SampleAnalyteResults
            .ToList();

        var analyteLookupVms = firstTestSampleAnalytes
            .Where(an => !an.AnalyticalBatchSopAnalyte.IsInternalStandard)
            .Select(sar => new AnalyteLookupVm
            {
                AnalyteId = sar.AnalyticalBatchSopAnalyte.AnalyteId,
                AnalyteName = sar.AnalyticalBatchSopAnalyte.Analyte.Name,
                InstrumentLLOQ = sar.InstrumentLLoq,
                InstrumentULOQ = sar.InstrumentULoq,
                Order = sar.AnalyticalBatchSopAnalyte.AnalystDisplayOrder ?? 0
            }).OrderBy(al => al.Order)
            .ToList();

        var result = new PrepBatchBatchResultsVm
        {
            AnalyticalBatchId = anBatch.Id,
            AnalyticalLabBatchNr = anBatch.LabBatchId,
            Comments = "???",
            ConcentrationUnits = anBatchSop.ReportingUnits,
            MeasuredUnits = anBatchSop.MeasuredUnits,
            ProcessedOn = anBatch.AnalyzedOn,
            SignificantDigits = anBatchSop.SignificantDigits,
            DecimalFormatType = anBatchSop.DecimalFormatType,
            ProcessedBy = "???",
            PrepBatchId = prepBatch.Id,
            Sop = prepBatchSop.Sop,
            SopId = prepBatchSop.Id,
            PrepLabBatchNr = prepBatch.LabBatchId
        };

        result.AnalyteLookupVms = analyteLookupVms;

        var testSamples = prepBatch.PrepBatchManifestSamples;
        var assayRequestIds = testSamples.Select(ts => ts.AssayRequestId).ToList();

        // Keep this.  It marries in the context.
        var manifestSample = await ctx.AssayRequests
            .Include(ar => ar.SampleAssay.Sample.ItemCategory)
            .Where(ar => assayRequestIds.Contains(ar.Id))
                .ToListAsync();

        foreach (var pbSample in testSamples)
        {
            var anBatchSample = pbSample.AnalyticalBatchPrepSample;
            var sampleResult = new PrepBatchResultsTestSampleVm1
            {
                PrepBatchSampleId = pbSample.Id,
                ControlSampleType = ControlSampleType.None,
                LabSampleNr = pbSample.BatchSampleNr,
                SampleWeightG = pbSample.SampleWeightG,
                QCStatus = anBatchSample.QCStatus,
                ItemCategory = pbSample.AssayRequest.SampleAssay.Sample.ItemCategory.Name,
                AcquiredOn = anBatchSample?.InstrumentSample?.AcquiredOn,
                MoisturePc = pbSample.AssayRequest.SampleAssay.Sample.PercentMoisture,
                VolumeMl = pbSample.ExtractionVolumeMl,
                Dilution = pbSample.Dilution,
                Order = anBatchSample.SampleOrder
            };
            result.PrepBatchResultsSampleVms.Add(sampleResult);

            foreach (var sar in anBatchSample.SampleAnalyteResults)
            {
                if (sar.AnalyticalBatchSopAnalyte.IsInternalStandard) continue;
                PrepBatchTestSampleAnalyteResultsVm1 sarVm = null;

                var analyteResult = PrepBatchResultsSampleAnalyteResultVm.Create(sar, ControlSampleType.None);

                sampleResult.PrepBatchTestSampleAnalyteResultsVm1s.Add((PrepBatchTestSampleAnalyteResultsVm1)analyteResult);
            }

            sampleResult.PrepBatchTestSampleAnalyteResultsVm1s = sampleResult.PrepBatchTestSampleAnalyteResultsVm1s
                .OrderBy(an => an.AnalyteName)
                .ToList();
        }

        var controlSamples = prepBatch.PrepBatchSamples.OfType<PrepBatchControlSample>();


        foreach (var controlSample in controlSamples)
        {
            var anBatchSample = controlSample.AnalyticalBatchPrepSample;
            var controlDto = await qcValidationService.GetControlDto(anBatchSample, ctx);
            switch (controlDto.ControlSampleSpecification.ControlSampleType)
            {
                case ControlSampleType.None:
                    break;
                case ControlSampleType.RBIS:
                    var blankResults = GetBlankSampleResults(controlSample, controlDto);
                    result.PrepBatchResultsSampleVms.Add(blankResults);
                    break;
                case ControlSampleType.SBIS:
                    break;
                case ControlSampleType.ISTD:
                    break;
                case ControlSampleType.ICV:
                    break;
                case ControlSampleType.SSC:
                    break;
                case ControlSampleType.CCB:
                    break;
                case ControlSampleType.LCB:
                    break;
                case ControlSampleType.MS:
                    break;
                case ControlSampleType.MSD:
                    break;
                case ControlSampleType.HFS:
                    break;
                case ControlSampleType.LCS:
                    break;
                case ControlSampleType.DUP:
                    var dupControlSample = controlSample as PrepBatchDupControlSample;
                    var partnerVm = result.PrepBatchResultsSampleVms
                        .Single(vm => vm.PrepBatchSampleId == dupControlSample.PartnerSampleId)
                        as PrepBatchResultsTestSampleVm1;

                    var dupResults = GetDupSampleResults(dupControlSample, controlDto, partnerVm);
                    result.PrepBatchResultsSampleVms.Add(dupResults);
                    break;
                case ControlSampleType.LFM:
                    break;
                case ControlSampleType.LFB:
                    break;
                case ControlSampleType.POS:
                    break;
                case ControlSampleType.NEG:
                    break;
                case ControlSampleType.PS:
                    break;
                case ControlSampleType.RLC:
                    break;
                case ControlSampleType.HLC:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        result.PrepBatchResultsSampleVms = result.PrepBatchResultsSampleVms.OrderBy(s => s.Order).ToList();
        return result;
    }

    private PrepBatchResultsBlankSampleVm1 GetBlankSampleResults(PrepBatchControlSample controlSample, ControlSampleSopSpecificationDto controlDto)
    {
        var anBatchSample = controlSample.AnalyticalBatchPrepSample;
        var anBatch = anBatchSample.AnalyticalBatch;
        var anBatchSop = anBatch.AnalyticalBatchSop;

        var sampleResult = new PrepBatchResultsBlankSampleVm1
        {
            PrepBatchSampleId = controlSample.Id,
            ControlSampleType = controlDto.ControlSampleSpecification.ControlSampleType,
            LabSampleNr = controlSample.BatchSampleNr,
            SampleWeightG = controlSample.SampleWeightG,
            QCStatus = anBatchSample.QCStatus,
            ItemCategory = controlDto.ControlSampleSpecification.ControlSampleType.GetDescription(),
            AcquiredOn = anBatchSample?.InstrumentSample?.AcquiredOn,
            MoisturePc = null,
            VolumeMl = controlSample.ExtractionVolumeMl,
            Dilution = controlSample.Dilution,
            Order = anBatchSample.SampleOrder
        };

        foreach (var sar in anBatchSample.SampleAnalyteResults)
        {
            if (sar.AnalyticalBatchSopAnalyte.IsInternalStandard) continue;
            var analyteResult = PrepBatchResultsSampleAnalyteResultVm.Create(sar, controlDto.ControlSampleSpecification.ControlSampleType);

            var x = analyteResult as PrepBatchBlankResultsSampleAnalyteVm1;

            sampleResult.PrepBatchBlankResultsSampleAnalyteVm1s.Add((PrepBatchBlankResultsSampleAnalyteVm1)analyteResult);
        }

        sampleResult.PrepBatchBlankResultsSampleAnalyteVm1s = sampleResult.PrepBatchBlankResultsSampleAnalyteVm1s
            .OrderBy(an => an.Order)
            .ToList();
        return sampleResult;

    }

    private PrepBatchResultsDupSampleVm1 GetDupSampleResults(
        PrepBatchControlSample controlSample,
        ControlSampleSopSpecificationDto controlDto,
        PrepBatchResultsTestSampleVm1 dupPartnerVm)
    {
        var anBatchSample = controlSample.AnalyticalBatchPrepSample;
        var anBatch = anBatchSample.AnalyticalBatch;
        var anBatchSop = anBatch.AnalyticalBatchSop;

        var dupSample = controlSample as PrepBatchDupControlSample;

        var sampleResult = new PrepBatchResultsDupSampleVm1
        {
            PrepBatchSampleId = controlSample.Id,
            ControlSampleType = controlDto.ControlSampleSpecification.ControlSampleType,
            LabSampleNr = controlSample.BatchSampleNr,
            SampleWeightG = controlSample.SampleWeightG,
            QCStatus = anBatchSample.QCStatus,
            ItemCategory = controlDto.ControlSampleSpecification.ControlSampleType.GetDescription(),
            AcquiredOn = anBatchSample?.InstrumentSample?.AcquiredOn,
            MoisturePc = null,
            VolumeMl = controlSample.ExtractionVolumeMl,
            Dilution = controlSample.Dilution,
            Order = anBatchSample.SampleOrder,
            PrepBatchPartner = dupPartnerVm
        };

        foreach (var sar in anBatchSample.SampleAnalyteResults)
        {
            if (sar.AnalyticalBatchSopAnalyte.IsInternalStandard) continue;
            var partnerAnalyte = Enumerable.Single(dupPartnerVm.PrepBatchTestSampleAnalyteResultsVm1s
                    .Where(psar => psar.AnalyteId == sar.AnalyticalBatchSopAnalyte.AnalyteId));

            var analyteResult = PrepBatchResultsSampleAnalyteResultVm.Create(sar, controlDto.ControlSampleSpecification.ControlSampleType);

            sampleResult.PrepBatchDupResultsSampleAnalyteVm1s.Add((PrepBatchDupResultsSampleAnalyteVm1)analyteResult);
        }

        sampleResult.PrepBatchDupResultsSampleAnalyteVm1s = sampleResult.PrepBatchDupResultsSampleAnalyteVm1s
            .OrderBy(an => an.Order)
            .ToList();
        return sampleResult;

    }


    public async Task<InternalStandardResultsVm> GetInternalStandardResultsVm(int analyticalBatchId)
    {
        await using var ctx = contextFactory.Create;

        var internalStandardInBatch = await ctx.AnalyticalBatches
            .Where(ab => ab.Id == analyticalBatchId)
            .Select(ab => ab.AnalyticalBatchSop.AnalyticalBatchSopAnalytes
                .Where(aba => aba.IsInternalStandard)
                .Select(aba => new
                {
                    aba.AnalyteId, 
                    aba.Analyte.Name, 
                    ab.LabBatchId,
                    aba.WarningStd, 
                    aba.ConfidenceStd,
                    aba.TestStd
                }).ToList())
            .SingleOrDefaultAsync()!;

        if (internalStandardInBatch.IsEmpty())
            return new InternalStandardResultsVm { NoneFound = true, AnalyticalBatchId = analyticalBatchId };

        var firstStandard = internalStandardInBatch.First();

        var resultVm = new InternalStandardResultsVm
        {
            AnalyticalBatchId = analyticalBatchId,
            AnalyteId = firstStandard.AnalyteId,
            LabBatchNr = firstStandard.LabBatchId,
            AnalyteName = firstStandard.Name,
            ConfidenceStdFactor = firstStandard.ConfidenceStd,
            WarningStdFactor = firstStandard.WarningStd,
            TestStdFactor = firstStandard.TestStd
        };

        var prepSamples = await
            (from sample in ctx.AnalyticalBatchPrepSamples
                let internalStandard = sample.SampleAnalyteResults
                    .Single(sar =>
                        sar.AnalyticalBatchSopAnalyte.AnalyteId == firstStandard.AnalyteId)
                where sample.AnalyticalBatchId == analyticalBatchId
                select new InternalStandardResultsSamplePeakAreaVm
                {
                    BatchSampleNr = sample.PrepBatchSample.BatchSampleNr,
                    AnalyticalSampleId = sample.Id,
                    PeakArea = internalStandard.PeakArea,
                    SampleOrder = sample.SampleOrder,
                    BatchSampleType = sample.PrepBatchSample.Description
                }).ToListAsync();

        var anBatchControlSamples = await
            (from sample in ctx.AnalyticalBatchControlSamples
                let internalStandard = sample.SampleAnalyteResults
                    .Single(sar =>
                        sar.AnalyticalBatchSopAnalyte.AnalyteId == firstStandard.AnalyteId)
                where sample.AnalyticalBatchId == analyticalBatchId
                select new InternalStandardResultsSamplePeakAreaVm
                {
                    BatchSampleNr = sample.AnalyticalControlSampleName,
                    AnalyticalSampleId = sample.Id,
                    PeakArea = internalStandard.PeakArea,
                    SampleOrder = sample.SampleOrder,
                    BatchSampleType = sample.AnalyticalBatchSopControlSample.ControlSampleSpecification.ControlSampleType.ToString()
                }).ToListAsync();

        var allSamples = anBatchControlSamples
            .Concat(prepSamples)
            .OrderBy(s => s.SampleOrder)
            .ToList();

        resultVm.Samples = allSamples;
        return resultVm;
    }

    public async Task<BlankStandardResultVm> GetAnalyticalBlankStandardResultsVm(int analyticalBatchId,
        ControlSampleType controlSampleType)
    {
        await using var ctx = contextFactory.Create;

        var blankResultVm = await ctx.AnalyticalBatches
            .Where(ab => ab.Id == analyticalBatchId)
            .Select(ab => new BlankStandardResultVm
            {
               AnalyticalBatchId = ab.Id,
               LabBatchNr = ab.LabBatchId,
               AnalyzedBy = "???",
            })
            .SingleOrDefaultAsync();

        if (blankResultVm is null)
            return new BlankStandardResultVm { NotFound = true };
        

        var samples = await ctx.AnalyticalBatchControlSamples
            .Where(acs => 
                acs.AnalyticalBatchId == analyticalBatchId
                && acs.AnalyticalBatchSopControlSample.ControlSampleSpecification.ControlSampleType == controlSampleType)
            .Select(acs => new BlankStandardResultSampleVm
            {
                ControlSampleType = controlSampleType,
                FileName = acs.InstrumentSample.InstrumentFile.FileStorage.FileName,
                LabSampleNr = acs.AnalyticalControlSampleName,
                Analytes = acs.SampleAnalyteResults
                    .Where(sar => !sar.AnalyticalBatchSopAnalyte.Computed)
                    .Select(sar => new BlankStandardResultSampleAnalyteVm
                {
                    AnalyteId = sar.AnalyticalBatchSopAnalyte.AnalyteId,
                    AnalyteName = sar.AnalyticalBatchSopAnalyte.Analyte.Name,
                    Illoq = sar.InstrumentLLoq,
                    MeasuredResult = sar.MeasuredResult,
                    Order = sar.AnalyticalBatchSopAnalyte.AnalystDisplayOrder ?? 0,
                    QCStatus = sar.QCStatus
                })
                    .OrderBy(an => an.Order)
                    .ToList()
            })
            .ToListAsync();

        blankResultVm.Samples = samples;
        return blankResultVm;
    }

    public async Task<RecoveryResultsVm> GetRecoveryResults(int analyticalBatchId, ControlSampleType controlSampleType)
    {
        await using var ctx = contextFactory.Create;

        var anBatch = await ctx.AnalyticalBatches
            .Include(ab => ab.AnalyticalBatchSop)
            .ThenInclude(sop => sop.AnalyticalBatchSopControlSamples
                .Where(acs => acs.ControlSampleSpecification.ControlSampleType == controlSampleType))
            .Where(ab => ab.Id == analyticalBatchId)
            .SingleOrDefaultAsync();

        var analyticalControlSamples = await ctx.AnalyticalBatchControlSamples
            .Include(sam => sam.SampleAnalyteResults)
            .ThenInclude(sar => sar.AnalyticalBatchSopAnalyte)
            .Where(s =>
                s.AnalyticalBatchId == analyticalBatchId
                && s.AnalyticalBatchSopControlSample.ControlSampleSpecification.ControlSampleType == controlSampleType)
            .ToListAsync();

        if (anBatch is null)
            return new RecoveryResultsVm { NotFound = true };

        var controlDto = await qcValidationService.GetControlDto(analyticalControlSamples.First(), ctx);

        var recoveryResultsVm = new RecoveryResultsVm
        {
            BatchId = analyticalBatchId,
            LabBatchNr = anBatch.LabBatchId,
            ProcessedOn = anBatch.AnalyzedOn,
            ProcessedBy = "???",
            RecoveryTargetUnits = controlDto.TargetUnits,
            ControlSampleType = controlDto.ControlSampleSpecification.ControlSampleType,
            QCMethod = controlDto.QCMethod(),
        };

        var analyteInfo = await ctx.Analytes.Select(an => new { an.Id, an.Name }).ToListAsync();

        var sampleIds = analyticalControlSamples.Select(s => s.Id).ToList();
        var sampleFileNameInfo = await ctx.AnalyticalBatchControlSamples
            .Where(s => 
                sampleIds.Contains(s.Id)
                && s.AnalyticalBatchSopControlSample.ControlSampleSpecification.ControlSampleType == controlSampleType)
            .Select(s => new { s.Id, s.InstrumentSample.InstrumentFile.FileStorage.FileName})
            .ToListAsync();

        var recoveryAnalyteTargetVms = controlDto.ControlSampleAnalyteSopSpecifications.Select(analyteSpec =>
            new RecoveryAnalyteTargetVm
            {
                AnalyteId = analyteSpec.AnalyteId,
                AnalyteName = analyteInfo.Single(ai => ai.Id == analyteSpec.AnalyteId).Name,
                RecoveryTarget = analyteSpec.ExpectedRecovery,
                RecoveryRangeLow = controlDto.QCTargetRangeLow ?? 0,
                RecoveryRangeHigh = controlDto.QCTargetRangeHigh ?? 0,
            }).ToList();

        recoveryResultsVm.RecoveryAnalyteTargetVms = recoveryAnalyteTargetVms;

        foreach (var sample in analyticalControlSamples)
        {
            var recoverySampleVm = new RecoverySampleVm
            {
                FileName = sampleFileNameInfo.Single(s => s.Id == sample.Id).FileName,
                SampleName = sample.AnalyticalControlSampleName,
                RecoveryResultsVm = recoveryResultsVm
            };

            foreach (var sar in sample.SampleAnalyteResults)
            {
                var recoverySampleAnalyteVm = new RecoverySampleAnalyteVm
                {
                    AnalyteId = sar.AnalyticalBatchSopAnalyte.AnalyteId,
                    Concentration = controlDto.GetSource(sar),
                    RecoveryPercent = sar.QCPercentRecovery,
                    QCStatus = sar.QCStatus
                };
                recoverySampleVm.RecoverySampleAnalyteVms.Add(recoverySampleAnalyteVm);
            }
            recoveryResultsVm.RecoverySampleVms.Add(recoverySampleVm);
            var recoveries = recoverySampleVm.RecoverySampleAnalyteVms
                .Where(ran => ran.RecoveryPercent
                    .HasValue).Select(ran => ran.RecoveryPercent!.Value).ToList();

            if (!recoveries.Any()) continue;
            recoverySampleVm.RecoveryMean = recoveries.Average();
            var stdDev = recoveries.StdDev();
            recoverySampleVm.RecoveryRsd = recoveries.Rsd(stdDev);
        }
        return recoveryResultsVm;
    }

    public async Task<IndependentCalibrationVerificationResultVm> GetAnalyticalIndependentCalibrationVerificationResultsVm(int analyticalBatchId,
       ControlSampleType controlSampleType)
    {
        await using var ctx = contextFactory.Create;

        var icvResultVm = await ctx.AnalyticalBatches
            .Where(ab => ab.Id == analyticalBatchId)
            .Select(ab => new IndependentCalibrationVerificationResultVm
            {
                AnalyticalBatchId = ab.Id,
                LabBatchNr = ab.LabBatchId,
                AnalyzedBy = "???",
            })
            .SingleOrDefaultAsync();

        if (icvResultVm is null)
            return new IndependentCalibrationVerificationResultVm { NotFound = true };


        var samples = await ctx.AnalyticalBatchControlSamples
            .Where(acs =>
                acs.AnalyticalBatchId == analyticalBatchId
                && acs.AnalyticalBatchSopControlSample.ControlSampleSpecification.ControlSampleType == controlSampleType)
            .Select(acs => new IndependentCalibrationVerificationSampleVm
            {
                ControlSampleType = controlSampleType,
                FileName = acs.InstrumentSample.InstrumentFile.FileStorage.FileName,
                LabSampleNr = acs.AnalyticalControlSampleName,
                Analytes = acs.SampleAnalyteResults.Select(sar => new IndependentCalibrationVerificationSampleAnalyteVm
                {
                    AnalyteId = sar.AnalyticalBatchSopAnalyte.AnalyteId,
                    AnalyteName = sar.AnalyticalBatchSopAnalyte.Analyte.Name,
                    Illoq = sar.InstrumentLLoq,
                    MeasuredResult = sar.MeasuredResult
                }).ToList()
            })
            .ToListAsync();

        icvResultVm.Samples = samples;
        return icvResultVm;
    }

    public async Task<int> GetAnalyticalBatchId(int labSampleNr)
    {
        await using var ctx = contextFactory.Create;

        var prepBatchManifestSampleId = ctx.PrepBatchManifestSamples
                   .Where(pbs =>
                       pbs.AssayRequest.SampleAssay.Assay.Slug == "TERPS"
                       && pbs.AssayRequest.SampleAssay.Sample.LabSampleNr == labSampleNr)
                   .Select(pbs => pbs.Id)
                   .SingleOrDefault();

        var analyticalBatchId = ctx.AnalyticalBatchPrepSamples
            .Where(abs => abs.PrepBatchSample.Id == prepBatchManifestSampleId)
            .Select(abs => abs.AnalyticalBatchId)
            .SingleOrDefault();

        return analyticalBatchId;
    }

    public async Task<int> GetPrepBatchId(int labSampleNr)
    {
        try
        {
            await using var ctx = contextFactory.Create;

            var prepBatchId = ctx.PrepBatchManifestSamples
                .Where(pbs =>
                    pbs.AssayRequest.SampleAssay.Assay.Slug == "TERPS"
                    && pbs.AssayRequest.SampleAssay.Sample.LabSampleNr == labSampleNr)
                .Select(pbs => pbs.PrepBatchId)
                .SingleOrDefault();

            return prepBatchId;
        }
        catch (Exception ex)
        {

            throw;
        }
    }
}