using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using FluentValidation;
using NCLims.Business.Lims6000.Analysis;
using NCLims.Models.DTOs;
using NCLims.Models.Enums;
using PrepBatchSample = NCLims.Models.Lims6000.PrepBatchSample;
using ValidationResult = FluentValidation.Results.ValidationResult;

namespace NCLims.Business.Lims6000;

public class PrepBatchBenchSheetSampleVm
{
    public int PrepBatchId { get; set; }
    public int PrepBatchSampleId { get; set; }
    public int BatchPosition { get; set; }
    public string BatchSampleNr { get; set; }
    public string FullBatchSampleNr => BatchSampleNr;
    public int RepNumber { get; set; }
    public string ManifestPackageNr { get; set; }
    public string ManifestPackageNrLastFour => string.IsNullOrWhiteSpace(ManifestPackageNr) ? null : $"...{ManifestPackageNr[^4..]}";
    public string ItemCategory { get; set; }
    public string Description { get; set; }
    public string SampleType { get; set; }
    public int SignificantDigits { get; set; }
    public DecimalFormatType DecimalFormatType { get; set; }
    public bool SampleWeightGRequired { get; set; }
    public double? SampleWeightG { get; set; }
    public bool DilutionRequired { get; set; }
    public double? Dilution { get; set; }
    public bool ExtractionVolumeMlRequired { get; set; }
    public double? ExtractionVolumeMl { get; set; }
    public bool InjectionVolumeRequired { get; set; }
    public double? InjectionVolumeUl { get; set; }
    public int? Vessel { get; set; }
    public double? PanTareG { get; set; }
    public double? GrossWetWeightG { get; set; }

    public double? WetWeightG
    {
        get
        {
            if (PanTareG is null) return null;
            if (GrossWetWeightG is null) return null;
            return GrossWetWeightG - PanTareG;
        }
    }

    public double? WetWeightFormatted =>
        WetWeightG is null
            ? null
            : double.Parse(WetWeightG.FormatDouble(SignificantDigits, DecimalFormatType));

    [Obsolete("This is now over in AnalyticalBatchSampleVm", false)]
    public double? DryWeightG { get; set; }
    [Obsolete("This is now over in AnalyticalBatchSampleVm", false)]
    public double? GrossDryWeightG { get; set; }
    public double? WaterActivityAw { get; set; }
    public double? Rpd { get; set; }
    public string PrepMethod { get; set; }
    public string ExtractionSolution { get; set; }
    public string Comments { get; set; }
    public int Row { get; set; }
    public IMoistureContentService MoistureContentService { get; set; }


    public static PrepBatchBenchSheetSampleVm Create(
        PrepBatchSample sample,
        string manifestPackageNr,
        string sampleType,
        string itemCategory,
        IMoistureContentService moistureContentService)
    {
        var vm = new PrepBatchBenchSheetSampleVm
        {
            BatchSampleNr = sample.BatchSampleNr,
            Comments = sample.Comments,
            PrepBatchId = sample.PrepBatchId,
            PrepBatchSampleId = sample.Id,
            BatchPosition = sample.BatchPosition,
            SampleType = sampleType,
            SampleWeightG = sample.SampleWeightG,
            Dilution = sample.Dilution,
            ExtractionVolumeMl = sample.ExtractionVolumeMl,
            InjectionVolumeUl = sample.InjectionVolumeUl,
            Vessel = sample.Vessel,
            PanTareG = sample.PanTareG,
            GrossWetWeightG = sample.GrossWetWeightG,
            WaterActivityAw = sample.WaterActivityAw,
            PrepMethod = sample.PrepMethod,
            ExtractionSolution = sample.ExtractionSolution,
            ManifestPackageNr = manifestPackageNr,
            DilutionRequired = sample.AliquotInfoRequired,
            ExtractionVolumeMlRequired = sample.AliquotInfoRequired,
            SampleWeightGRequired = sample.SampleWeightRequired,
            ItemCategory = itemCategory,
            MoistureContentService = moistureContentService
        };
        return vm;
    }

    public void UpdatePrepBatchSample(PrepBatchSample sample)
    {
        sample.Comments = Comments;
        sample.SampleWeightG = SampleWeightG;
        sample.Dilution = Dilution;
        sample.ExtractionVolumeMl = ExtractionVolumeMl;
        sample.InjectionVolumeUl = InjectionVolumeUl;
        sample.Vessel = Vessel;
        sample.PanTareG = PanTareG;
        sample.GrossWetWeightG = GrossWetWeightG;
        sample.WaterActivityAw = WaterActivityAw;
    }

    public void UpdatePrepBatchSampleVm(PrepBatchBenchSheetSampleVm vm)
    {
        ArgumentNullException.ThrowIfNull(vm);

        Comments = vm.Comments;
        SampleWeightG = vm.SampleWeightG;
        Dilution = vm.Dilution;
        ExtractionVolumeMl = vm.ExtractionVolumeMl;
        InjectionVolumeUl = vm.InjectionVolumeUl;
        Vessel = vm.Vessel;
        PanTareG = vm.PanTareG;
        GrossWetWeightG = vm.GrossWetWeightG;
        WaterActivityAw = vm.WaterActivityAw;
    }
}

public class PrepBatchBenchSheetSampleVmsValidator : AbstractValidator<IList<PrepBatchBenchSheetSampleVm>>
{
    public PrepBatchBenchSheetSampleVmsValidator(IEnumerable<TableColumnBatchObjectVm> tableColumnBatchObjectVm)
    {
        if (tableColumnBatchObjectVm == null) throw new ArgumentNullException(nameof(tableColumnBatchObjectVm));

        var tableColumnVms = tableColumnBatchObjectVm.ToList();

        RuleFor(z => z.First())
            .SetValidator(new PrepBatchBenchSheetSampleVmValidator(tableColumnBatchObjectVm));
    }
}

public class PrepBatchBenchSheetSampleVmValidator : AbstractValidator<PrepBatchBenchSheetSampleVm>
{
    private PrepBatchBenchSheetSampleVm _benchSheetSampleVm;
    private readonly Func<PrepBatchBenchSheetSampleVm, bool> _trueWhenExpression = pbbssVm => true;


    public PrepBatchBenchSheetSampleVmValidator(IEnumerable<TableColumnBatchObjectVm> tableColumnBatchObjectVm)
    {
        if (tableColumnBatchObjectVm == null) throw new ArgumentNullException(nameof(tableColumnBatchObjectVm));
        var tableColumnVms = tableColumnBatchObjectVm.ToList();
        if (tableColumnVms
                .SingleOrDefault(x => x.VmPropertyName == "PrepBatchBenchSheetSampleVm.Comments")
            is TableColumnTextObjectVm vm)
        {
            Expression<Func<PrepBatchBenchSheetSampleVm, string>> expression = pbbssVm => pbbssVm.Comments;
            TableColumnTextObjectVmRule(vm, expression);
        }

        if (tableColumnVms
                .SingleOrDefault(x => x.VmPropertyName == "PrepBatchBenchSheetSampleVm.Dilution")
            is TableColumnDoubleObjectVm vmDf)
        {
            Expression<Func<PrepBatchBenchSheetSampleVm, double?>> expression = pbbssVm => pbbssVm.Dilution;
            TableColumnDoubleObjectVmRule(vmDf, expression);
        }

        if (tableColumnVms
                .SingleOrDefault(x => x.VmPropertyName == "PrepBatchBenchSheetSampleVm.ExtractionVolumeMl")
            is TableColumnDoubleObjectVm vmEv)
        {
            Expression<Func<PrepBatchBenchSheetSampleVm, double?>> expression = pbbssVm => pbbssVm.ExtractionVolumeMl;
            TableColumnDoubleObjectVmRule(vmEv, expression);
        }

        if (tableColumnVms
                .SingleOrDefault(x => x.VmPropertyName == "PrepBatchBenchSheetSampleVm.SampleWeightG")
            is TableColumnDoubleObjectVm vmSw)
        {
            Expression<Func<PrepBatchBenchSheetSampleVm, double?>> expression = pbbssVm => pbbssVm.SampleWeightG;
            Func<PrepBatchBenchSheetSampleVm, bool> whenExpression = pbbssVm => pbbssVm.SampleWeightGRequired;
            TableColumnDoubleObjectVmRule(vmSw, expression, whenExpression);
        }
    }

    public override ValidationResult Validate(ValidationContext<PrepBatchBenchSheetSampleVm> context)
    {

        return base.Validate(context);
    }

    protected override bool PreValidate(ValidationContext<PrepBatchBenchSheetSampleVm> context, ValidationResult result)
    {
        _benchSheetSampleVm = context.InstanceToValidate;
        return true;
    }

    private void TableColumnDoubleObjectVmRule(
        TableColumnDoubleObjectVm vm,
        Expression<Func<PrepBatchBenchSheetSampleVm, double?>> expression,
        Func<PrepBatchBenchSheetSampleVm, bool> whenExpression = null)
    {
        if (vm.ReadOnly) return;
        whenExpression ??= _trueWhenExpression;
        if (vm.Required)
        {
            var ruleFor = RuleFor(expression).NotEmpty().When(whenExpression);
            if (!string.IsNullOrWhiteSpace(vm.RequiredMessage))
                ruleFor.WithMessage(vm.RequiredMessage);
        }

        if (vm.MinValue is not null)
        {
            var ruleFor = RuleFor(expression).GreaterThanOrEqualTo(vm.MinValue ?? double.MinValue).When(whenExpression);
            if (!string.IsNullOrWhiteSpace(vm.MinValueMessage))
                ruleFor.WithMessage(vm.MinValueMessage);
        }

        if (vm.MaxValue is not null)
        {
            var ruleFor = RuleFor(expression).LessThanOrEqualTo(vm.MaxValue ?? double.MaxValue).When(whenExpression);
            if (!string.IsNullOrWhiteSpace(vm.MaxValueMessage))
                ruleFor.WithMessage(vm.MaxValueMessage);
        }
    }

    private void TableColumnIntObjectVmRule(
        TableColumnIntObjectVm vm,
        Expression<Func<PrepBatchBenchSheetSampleVm, int?>> expression,
        Func<PrepBatchBenchSheetSampleVm, bool> whenExpression = null)
    {
        if (vm.ReadOnly) return;
        whenExpression ??= _trueWhenExpression;
        if (vm.Required)
        {
            var ruleFor = RuleFor(expression).NotEmpty().When(whenExpression);
            if (!string.IsNullOrWhiteSpace(vm.RequiredMessage))
                ruleFor.WithMessage(vm.RequiredMessage);
        }

        if (vm.MinValue is not null)
        {
            var ruleFor = RuleFor(expression).GreaterThanOrEqualTo(vm.MinValue ?? int.MinValue).When(whenExpression);
            if (!string.IsNullOrWhiteSpace(vm.MinValueMessage))
                ruleFor.WithMessage(vm.MinValueMessage);
        }

        if (vm.MaxValue is not null)
        {
            var ruleFor = RuleFor(expression).LessThanOrEqualTo(vm.MaxValue ?? int.MaxValue).When(whenExpression);
            if (!string.IsNullOrWhiteSpace(vm.MaxValueMessage))
                ruleFor.WithMessage(vm.MaxValueMessage);
        }
    }

    private void TableColumnTextObjectVmRule(
        TableColumnTextObjectVm vm,
        Expression<Func<PrepBatchBenchSheetSampleVm, string>> expression,
        Func<PrepBatchBenchSheetSampleVm, bool> whenExpression = null)
    {
        if (vm.ReadOnly) return;
        whenExpression ??= _trueWhenExpression;
        if (vm.Required)
        {
            var ruleFor = RuleFor(expression).NotEmpty().When(whenExpression);
            if (!string.IsNullOrWhiteSpace(vm.RequiredMessage))
                ruleFor.WithMessage(vm.RequiredMessage);
        }

        if (vm.MinLength is not null)
        {
            var ruleFor = RuleFor(expression).MinimumLength(vm.MinLength ?? int.MinValue).When(whenExpression);
            if (!string.IsNullOrWhiteSpace(vm.MinValueMessage))
                ruleFor.WithMessage(vm.MinValueMessage);
        }

        if (vm.MaxLength is not null)
        {
            var ruleFor = RuleFor(expression).MaximumLength(vm.MaxLength ?? int.MaxValue).When(whenExpression);
            if (!string.IsNullOrWhiteSpace(vm.MaxValueMessage))
                ruleFor.WithMessage(vm.MaxValueMessage);
        }

        if (vm.ValidationRegex is not null)
        {
            var ruleFor = RuleFor(expression).Matches(vm.ValidationRegex).When(whenExpression);
            if (!string.IsNullOrWhiteSpace(vm.RegexMessage))
                ruleFor.WithMessage(vm.RegexMessage);
        }
    }
}