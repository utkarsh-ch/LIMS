using EnumerableExtensions;
using FluentValidation;
using Lims6000.ClientUIApiBusiness.Admin.Responses.BatchSops;
using Microsoft.EntityFrameworkCore;
using NCLims.Data;
using NCLims.Models.DTOs;
using NCLims.Models.Lims6000;
using NCLims.Models.Lims6000.Analytical;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.AnalyticalBatchSops;

public partial class AnalyticalBatchSopRs : BatchSopRs
{
    public static async Task<List<AnalyticalBatchSopRs>> FetchAnalyticalBatchSopRss(IQueryable<AnalyticalBatchSop> query, SelectorVm analytes)
    {
        var ret = await query.Select(absop => new AnalyticalBatchSopRs
        {
            BatchSopId = absop.Id,
            Name = absop.Name,
            Sop = absop.Sop,
            Version = absop.Version,
            SopGroup = absop.SopGroup,
            LabId = absop.LabId,
            SignificantDigits = absop.SignificantDigits,
            InstrumentTypeId = absop.InstrumentTypeId,
            ActionLimitComparisonType = absop.ActionLimitComparisonType.ToString(),
            AggregateRollupMethodType = absop.AggregateRollupMethodType.ToString(),
            AllowPartialAnalyteResults = absop.AllowPartialAnalyteResults,
            AnalysisMethodType = absop.AnalysisMethodType.ToString(),
            BatchCount = absop.AnalyticalBatches.Count,
            ConcentrationScaleFactor = absop.ConcentrationScaleFactor,
            LLoqComparisonType = absop.LLoqComparisonType.ToString(),
            MeasuredUnits = absop.MeasuredUnits,
            PercentScaleFactor = absop.PercentScaleFactor,
            ReportPercentType = absop.ReportPercentType.ToString(),
            ReportingUnits = absop.ReportingUnits,
            RequiresServingAndContainerResults = absop.RequiresServingAndContainerResults,
            RequiresMoistureCorrection = absop.RequiresMoistureCorrection,
            RollupRsd = absop.RollupRsd,
            RsaNominalExtractionVolumeL = absop.RsaNominalExtractionVolumeL,
            RsaNominalSampleWeightG = absop.RsaNominalSampleWeightG,
            RsaUseNominalValues = absop.RsaUseNominalValues,
            SuppressLoqsForComputedAnalytes = absop.SuppressLoqsForComputedAnalytes,
            ULoqComparisonType = absop.ULoqComparisonType.ToString(),
            Active = absop.Active,
            AnalyticalBatchSopAnalytesRss = absop.AnalyticalBatchSopAnalytes.Select(an => new AnalyticalBatchSopAnalyteRs
            {
                AnalyteId = an.AnalyteId,
                AnalystDisplayOrder = an.AnalystDisplayOrder,
                AnalyticalBatchSopAnalyteId = an.Id,
                AnalyticalBatchSopId = an.AnalyticalBatchSopId,
                ComputeAggregateAnalyte = an.ComputeAggregateAnalyte,
                Computed = an.Computed,
                ConfidenceStd = an.ConfidenceStd,
                IsInternalStandard = an.IsInternalStandard,
                TestStd = an.TestStd,
                WarningStd = an.WarningStd,
                ComputedAnalyteConstituentRss = an.ComputedAnalyteConstituents.Select(cac => new ComputedAnalyteConstituentRs
                {
                    Cas = cac.Cas,
                    AnalyticalBatchSopAnalyteId = cac.AnalyticalBatchSopAnalyteId,
                    ComputedAnalyteConstituentId = cac.Id
                }).ToList(),
            }).ToList(),
            AnalyticalBatchSopControlSampleRss = absop.AnalyticalBatchSopControlSamples.Select(cs => new AnalyticalBatchSopControlSampleRs
            {
                ControlSampleOrder = cs.ControlSampleOrder,
                QCFactor2 = cs.QCFactor2,
                QCTargetRangeLow = cs.QCTargetRangeLow,
                HistoricalDays = cs.HistoricalDays,
                AnalyticalBatchSopId = cs.AnalyticalBatchSopId,
                QCFactor1 = cs.QCFactor1,
                QCTargetRangeHigh = cs.QCTargetRangeHigh,
                AnalyticalBatchSopControlSampleId = cs.Id,
                EveryNSamples = cs.EveryNSamples,
                SopBatchPositionType = cs.SopBatchPositionType.ToString(),
                ControlSampleAnalyteSopSpecificationRss = cs.ControlSampleAnalyteSopSpecifications.Select(css => new AnalyticalBatchControlAnalyteSopSpecificationRs
                {
                    AnalyteId = css.AnalyteId,
                    AnalyticalBatchSopControlSampleId = css.AnalyticalBatchSopControlSampleId,
                    ControlSampleAnalyteSopSpecificationId = css.Id,
                    ExpectedRecovery = css.ExpectedRecovery,
                    QCType = css.QCType
                }).ToList()
            }).ToList(),
            SopAnalysisReviewComponentRss = absop.SopAnalysisReviewComponents.Select(src => new SopAnalysisReviewComponentRs
            {
                AnalyticalBatchSopId = src.AnalyticalBatchSopId,
                Collection = src.Collection,
                ComponentName = src.ComponentName,
                DisplayName = src.DisplayName,
                Parameter = src.Parameter,
                SopAnalysisReviewComponentId = src.Id
            }).ToList(),
            PrepBatchSopAnalyticalBatchSopRss = absop.PrepBatchSopAnalyticalBatchSops.Select(sop => new PrepBatchSopAnalyticalBatchSopRs
            {
                PrepBatchSopAnalyticalBatchSopId = sop.Id,
                PrepBatchSopId = sop.PrepBatchSopId,
                AnalyticalBatchSopId = sop.AnalyticalBatchSopId
            }).ToList(),
            SopProcedures = absop.SopProcedures.Select(pro => new SopProcedureRs
            {
                Section = pro.Section,
                ProcedureName = pro.ProcedureName,
                BatchSopId = pro.BatchSopId,
                SopProcedureId = pro.Id,
                ProcedureItems = pro.SopProcedureItems.Select(pi => new SopProcedureItemRs
                {
                    IndentLevel = pi.IndentLevel,
                    ItemNumber = pi.ItemNumber,
                    Order = pi.Order,
                    SopProcedureId = pi.SopProcedureId,
                    SopProcedurItemId = pi.Id,
                    Text = pi.Text
                }).ToList(),
            }).ToList(),
        }).ToListAsync();

        var computedAnalyteConstituents = ret
            .SelectMany(r => r.AnalyticalBatchSopAnalytesRss).SelectMany(an => an.ComputedAnalyteConstituentRss)
            .ToList();

        foreach (var cac in computedAnalyteConstituents)
            cac.AnalyteId = analytes.Value(cac.Cas) ?? -1;

        return ret;
    }

    // Validation method
    public static ValidationResult Validate(AnalyticalBatchSopRs analyticalBatchSop, List<AnalyticalBatchSopRs> existingAnalyticalBatchSopRss, int labId)
    {
        var validator = new AnalyticalBatchSopRsValidator(existingAnalyticalBatchSopRss, labId);
        var validationResult = validator.Validate(analyticalBatchSop);

        var result = new ValidationResult
        {
            IsValid = validationResult.IsValid,
            Errors = validationResult.Errors.Select(e => new ValidationError
            {
                PropertyName = e.PropertyName,
                ErrorMessage = e.ErrorMessage
            }).ToList()
        };

        // Validate SOP fields (inherited from BatchSopRs)
        foreach (var sopField in analyticalBatchSop.SopFields)
        {
            // Check if the field is a ReagentLabAssetSopFieldRs - not allowed in AnalyticalBatchSop
            if (sopField is ReagentLabAssetSopFieldRs)
            {
                result.IsValid = false;
                result.Errors.Add(new ValidationError
                {
                    PropertyName = $"SopFields[{analyticalBatchSop.SopFields.IndexOf(sopField)}]",
                    ErrorMessage = "ReagentLabAssetSopField is not allowed in AnalyticalBatchSop. This field type is only allowed in ReagentPrepLogBatchSop."
                });
                continue;
            }

            var sopFieldResult = SopFieldRs.Validate(sopField);
            if (sopFieldResult.IsValid) continue;
            result.IsValid = false;
            result.Errors.AddRange(sopFieldResult.Errors);
        }

        // Validate SOP procedures (inherited from BatchSopRs)
        foreach (var sopProcedure in analyticalBatchSop.SopProcedures)
        {
            var sopProcedureResult = SopProcedureRs.Validate(sopProcedure);
            if (sopProcedureResult.IsValid) continue;
            result.IsValid = false;
            result.Errors.AddRange(sopProcedureResult.Errors);
        }

        // Validate control samples
        foreach (var controlSample in analyticalBatchSop.AnalyticalBatchSopControlSampleRss)
        {
            var controlResult = AnalyticalBatchSopControlSampleRs.Validate(controlSample);
            if (controlResult.IsValid) continue;
            result.IsValid = false;
            result.Errors.AddRange(controlResult.Errors);
        }

        return result;
    }

    // Upsert method to update or insert AnalyticalBatchSop records
    public static async Task<AnalyticalBatchSop> UpsertFromResponse(
        AnalyticalBatchSopRs response,
        List<AnalyticalBatchSop> existingAnalyticalBatchSops,
        NCLimsContext context)
    {
        if (response == null) throw new ArgumentNullException(nameof(response));
        if (existingAnalyticalBatchSops == null) throw new ArgumentNullException(nameof(existingAnalyticalBatchSops));
        if (context == null) throw new ArgumentNullException(nameof(context));

        AnalyticalBatchSop analyticalBatchSop;

        // Find or create the AnalyticalBatchSop entity
        if (response.BatchSopId <= 0)
        {
            // New AnalyticalBatchSop
            analyticalBatchSop = new AnalyticalBatchSop();
            context.AnalyticalBatchSops.Add(analyticalBatchSop);
        }
        else
        {
            // Existing AnalyticalBatchSop
            analyticalBatchSop = existingAnalyticalBatchSops.SingleOrDefault(abs => abs.Id == response.BatchSopId)
                ?? throw new KeyNotFoundException($"AnalyticalBatchSop with ID {response.BatchSopId} not found");
        }

        // Update the AnalyticalBatchSop properties
        analyticalBatchSop.Name = response.Name;
        analyticalBatchSop.Sop = response.Sop;
        analyticalBatchSop.Version = response.Version;
        analyticalBatchSop.SopGroup = response.SopGroup;
        analyticalBatchSop.LabId = response.LabId;
        analyticalBatchSop.Active = response.Active;
        analyticalBatchSop.SignificantDigits = response.SignificantDigits ?? 0;
        analyticalBatchSop.InstrumentTypeId = response.InstrumentTypeId;
        analyticalBatchSop.SuppressLoqsForComputedAnalytes = response.SuppressLoqsForComputedAnalytes;
        analyticalBatchSop.RequiresMoistureCorrection = response.RequiresMoistureCorrection;
        analyticalBatchSop.RequiresServingAndContainerResults = response.RequiresServingAndContainerResults;
        analyticalBatchSop.ConcentrationScaleFactor = response.ConcentrationScaleFactor.Value;
        analyticalBatchSop.PercentScaleFactor = response.PercentScaleFactor.Value;
        analyticalBatchSop.MeasuredUnits = response.MeasuredUnits;
        analyticalBatchSop.ReportingUnits = response.ReportingUnits;
        analyticalBatchSop.RsaUseNominalValues = response.RsaUseNominalValues;
        analyticalBatchSop.RsaNominalSampleWeightG = response.RsaNominalSampleWeightG;
        analyticalBatchSop.RsaNominalExtractionVolumeL = response.RsaNominalExtractionVolumeL;
        analyticalBatchSop.RollupRsd = response.RollupRsd;
        analyticalBatchSop.AllowPartialAnalyteResults = response.AllowPartialAnalyteResults;

        // Parse the enum values from the string values - will throw exception if null or invalid
        analyticalBatchSop.ReportPercentType = Enum.Parse<ReportPercentType>(response.ReportPercentType!);
        analyticalBatchSop.AnalysisMethodType = Enum.Parse<ManifestSampleAnalysisMethodType>(response.AnalysisMethodType!);
        analyticalBatchSop.AggregateRollupMethodType = Enum.Parse<AggregateRollupMethodType>(response.AggregateRollupMethodType!);
        analyticalBatchSop.LLoqComparisonType = Enum.Parse<NcComparisonType>(response.LLoqComparisonType!);
        analyticalBatchSop.ULoqComparisonType = Enum.Parse<NcComparisonType>(response.ULoqComparisonType!);
        analyticalBatchSop.ActionLimitComparisonType = Enum.Parse<NcComparisonType>(response.ActionLimitComparisonType!);

        return analyticalBatchSop;
    }

    // Helper method to upsert multiple AnalyticalBatchSop records
    public static async Task UpsertFromResponses(
        List<AnalyticalBatchSopRs> responses,
        List<AnalyticalBatchSop> existingAnalyticalBatchSops,
        NCLimsContext context)
    {
        if (responses == null) throw new ArgumentNullException(nameof(responses));

        foreach (var response in responses)
        {
            await UpsertFromResponse(response, existingAnalyticalBatchSops, context);
        }
    }
}

// Validator for AnalyticalBatchSopRs
public class AnalyticalBatchSopRsValidator : AbstractValidator<AnalyticalBatchSopRs>
{
    private readonly List<AnalyticalBatchSopRs> _existingAnalyticalBatchSopRss;
    private readonly int _labId;

    public AnalyticalBatchSopRsValidator()
    {
    }

    public AnalyticalBatchSopRsValidator(List<AnalyticalBatchSopRs> existingAnalyticalBatchSopRss, int labId)
    {
        _existingAnalyticalBatchSopRss = existingAnalyticalBatchSopRss;
        _labId = labId;

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name cannot exceed 200 characters");

        RuleFor(x => x.Sop)
            .NotEmpty().WithMessage("SOP is required")
            .MaximumLength(200).WithMessage("SOP cannot exceed 200 characters");

        RuleFor(x => x.Version)
            .NotEmpty().WithMessage("Version is required")
            .MaximumLength(10).WithMessage("Version cannot exceed 10 characters");

        RuleFor(x => x.ReportPercentType)
            .NotEmpty().WithMessage("Report Percent Type is required")
            .Must(BeValidReportPercentType).WithMessage("Please enter a valid Report Percent Type");

        RuleFor(x => x.ConcentrationScaleFactor)
            .NotNull().WithMessage("Concentration Scale Factor is required")
            .GreaterThan(0).WithMessage("Concentration Scale Factor must be greater than 0");

        RuleFor(x => x.PercentScaleFactor)
            .NotNull().WithMessage("Percent Scale Factor is required")
            .GreaterThan(0).WithMessage("Percent Scale Factor must be greater than 0");

        RuleFor(x => x.MeasuredUnits)
            .NotEmpty().WithMessage("Measured Units is required")
            .MaximumLength(50).WithMessage("Measured Units cannot exceed 50 characters");

        RuleFor(x => x.ReportingUnits)
            .NotEmpty().WithMessage("Reporting Units is required")
            .MaximumLength(50).WithMessage("Reporting Units cannot exceed 50 characters");

        RuleFor(x => x.AnalysisMethodType)
            .NotEmpty().WithMessage("Analysis Method Type is required")
            .Must(BeValidAnalysisMethodType).WithMessage("Please enter a valid Analysis Method Type");

        RuleFor(x => x.AggregateRollupMethodType)
            .NotEmpty().WithMessage("Aggregate Rollup Method Type is required")
            .Must(BeValidAggregateRollupMethodType).WithMessage("Please enter a valid Aggregate Rollup Method Type");

        RuleFor(x => x.LLoqComparisonType)
            .NotEmpty().WithMessage("LLoq Comparison Type is required")
            .Must(BeValidComparisonType).WithMessage("Please enter a valid LLoq Comparison Type");

        RuleFor(x => x.ULoqComparisonType)
            .NotEmpty().WithMessage("ULoq Comparison Type is required")
            .Must(BeValidComparisonType).WithMessage("Please enter a valid ULoq Comparison Type");

        RuleFor(x => x.ActionLimitComparisonType)
            .NotEmpty().WithMessage("Action Limit Comparison Type is required")
            .Must(BeValidComparisonType).WithMessage("Please enter a valid Action Limit Comparison Type");

        RuleFor(x => x.LabId)
            .Equal(_labId).WithMessage($"Lab ID must equal {_labId}");

        When(x => x.RsaUseNominalValues, () =>
        {
            RuleFor(x => x.RsaNominalSampleWeightG)
                .NotNull().WithMessage("RSA Nominal Sample Weight is required when RSA Use Nominal Values is true")
                .GreaterThan(0).WithMessage("RSA Nominal Sample Weight must be greater than 0");

            RuleFor(x => x.RsaNominalExtractionVolumeL)
                .NotNull().WithMessage("RSA Nominal Extraction Volume is required when RSA Use Nominal Values is true")
                .GreaterThan(0).WithMessage("RSA Nominal Extraction Volume must be greater than 0");
        });
    }

    private bool BeValidReportPercentType(string reportPercentType)
    {
        if (string.IsNullOrEmpty(reportPercentType)) return false;
        return Enum.TryParse<ReportPercentType>(reportPercentType, out _);
    }

    private bool BeValidAnalysisMethodType(string analysisMethodType)
    {
        if (string.IsNullOrEmpty(analysisMethodType)) return false;
        return Enum.TryParse<ManifestSampleAnalysisMethodType>(analysisMethodType, out _);
    }

    private bool BeValidAggregateRollupMethodType(string aggregateRollupMethodType)
    {
        if (string.IsNullOrEmpty(aggregateRollupMethodType)) return false;
        return Enum.TryParse<AggregateRollupMethodType>(aggregateRollupMethodType, out _);
    }

    private bool BeValidComparisonType(string comparisonType)
    {
        if (string.IsNullOrEmpty(comparisonType)) return false;
        return Enum.TryParse<NcComparisonType>(comparisonType, out _);
    }
}