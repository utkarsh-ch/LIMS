using FluentValidation;
using NCLims.Models.Lims6000;
using System;
using System.Text.Json.Serialization;
using ValidationResult = FluentValidation.Results.ValidationResult;

namespace NCLims.Models.DTOs;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(TextBatchObjectVm), typeDiscriminator: nameof(TextBatchObjectVm))]
[JsonDerivedType(typeof(DateTimeBatchObjectVm), typeDiscriminator: nameof(DateTimeBatchObjectVm))]
[JsonDerivedType(typeof(DoubleBatchObjectVm), typeDiscriminator: nameof(DoubleBatchObjectVm))]
[JsonDerivedType(typeof(LabAssetBatchObjectVm), typeDiscriminator: nameof(LabAssetBatchObjectVm))]
[JsonDerivedType(typeof(UserBatchObjectVm), typeDiscriminator: nameof(UserBatchObjectVm))]
[JsonDerivedType(typeof(SopEnumSelectionBatchObjectVm), typeDiscriminator: nameof(SopEnumSelectionBatchObjectVm))]
[JsonDerivedType(typeof(InstrumentBatchObjectVm), typeDiscriminator: nameof(InstrumentBatchObjectVm))]
[JsonDerivedType(typeof(InstrumentPeripheralBatchObjectVm), typeDiscriminator: nameof(InstrumentPeripheralBatchObjectVm))]
[JsonDerivedType(typeof(TableColumnTextObjectVm), typeDiscriminator: nameof(TableColumnTextObjectVm))]
[JsonDerivedType(typeof(TableColumnIntObjectVm), typeDiscriminator: nameof(TableColumnIntObjectVm))]
[JsonDerivedType(typeof(TableColumnDoubleObjectVm), typeDiscriminator: nameof(TableColumnDoubleObjectVm))]
[JsonDerivedType(typeof(TableColumnDateTimeObjectVm), typeDiscriminator: nameof(TableColumnDateTimeObjectVm))]
[JsonDerivedType(typeof(TableColumnSelectionObjectVm), typeDiscriminator: nameof(TableColumnSelectionObjectVm))]
public abstract class BatchObjectVm
{
    public string Section { get; set; }
    public int Column { get; set; }
    public string Name { get; set; }
    public string DisplayName { get; set; }
    public bool Required { get; set; }
    public bool ReadOnly { get; set; }

    public virtual ValidationResult Validate()
    {
        return new ValidationResult();
    }
}

public abstract class SingleValueBatchObjectVm : BatchObjectVm
{
    public int Row { get; set; }
    public int BatchObjectId { get; set; }
}

public class DateTimeBatchObjectVm : SingleValueBatchObjectVm
{
    [JsonPropertyName("datePartOnly")]
    public bool DatePartOnly { get; set; }
    [JsonPropertyName("dateTimeValue")]
    public DateTime? DateTimeValue { get; set; }


    public class DateTimeBatchObjectVmValidator : AbstractValidator<DateTimeBatchObjectVm>
    {
        public DateTimeBatchObjectVmValidator()
        {
            RuleFor(x => x.DateTimeValue).NotNull().NotEmpty();
        }
    }

    public override ValidationResult Validate()
    {
        return base.Validate();
        throw new NotImplementedException();
    }
}


public class TextBatchObjectVm : SingleValueBatchObjectVm
{
    [JsonPropertyName("textValue")]
    public string TextValue { get; set; }

    public override ValidationResult Validate()
    {
        var validator = new TextBatchObjectVmValidator();
        var context = new ValidationContext<SingleValueBatchObjectVm>(this);
        var result = validator.Validate(context);
        return result;
    }

    public class TextBatchObjectVmValidator : AbstractValidator<SingleValueBatchObjectVm>
    {
        public TextBatchObjectVmValidator()
        {
            //TextObjectVmRule(vm, expression);

            RuleFor(x => ((TextBatchObjectVm)x)!.TextValue)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage(x => $"{x.DisplayName} cannot be null.")
                .NotEmpty().WithMessage(x => $"{x.DisplayName} is required.")
                .MinimumLength(10).WithMessage(x => $"{x.DisplayName} must be at least 10 characters.")
                .When(x => x.Required && !x.ReadOnly);

        }
    }
}


public class DoubleBatchObjectVm : SingleValueBatchObjectVm
    {
        [JsonPropertyName("minDoubleValue")]
        public double? MinDoubleValue { get; set; }
        [JsonPropertyName("maxDoubleValue")]
        public double? MaxDoubleValue { get; set; }
        [JsonPropertyName("precision")]
        public int? Precision { get; set; }
        [JsonPropertyName("doubleValue")]
        public double? DoubleValue { get; set; }
        public override ValidationResult Validate()
        {
            throw new NotImplementedException();
        }
    }

public abstract class SelectionBatchObjectVm : SingleValueBatchObjectVm
{
    [JsonPropertyName("selector")]
    public SelectorVm Selector { get; set; }
}

public abstract class IdSelectionBatchObjectVm : SelectionBatchObjectVm
{
    [JsonPropertyName("selectionTypeId")]
    public int SelectionTypeId { get; set; }
    [JsonPropertyName("selectedId")]
    public int? SelectedId { get; set; }

    public override ValidationResult Validate()
    {
        var validator = new IdSelectionBatchObjectVmValidator();
        var context = new ValidationContext<SingleValueBatchObjectVm>(this);
        var result = validator.Validate(context);
        return result;
    }
    public class IdSelectionBatchObjectVmValidator : AbstractValidator<SingleValueBatchObjectVm>
    {
        public IdSelectionBatchObjectVmValidator()
        {
            RuleFor(x => ((IdSelectionBatchObjectVm)x)!.SelectedId)

                .NotNull().WithMessage(x => $"{x.DisplayName} is required.")
                .OverridePropertyName(x => ((IdSelectionBatchObjectVm)x)!.SelectedId)
                .When(x => x.Required && !x.ReadOnly);
        }
    }
}

public class SopEnumSelectionBatchObjectVm : IdSelectionBatchObjectVm
{
    public override ValidationResult Validate()
    {
        return base.Validate();
        throw new NotImplementedException();
    }
}

public class UserBatchObjectVm : IdSelectionBatchObjectVm
{
    [JsonPropertyName("role")]
    public string Role { get; set; }

    [JsonPropertyName("permission")]
    public string Permission { get; set; }

    public override ValidationResult Validate()
    {
        return base.Validate();
        throw new NotImplementedException();
    }
}

public class LabAssetBatchObjectVm : IdSelectionBatchObjectVm
{
    public override ValidationResult Validate()
    {
        return base.Validate();
        throw new NotImplementedException();
    }
}

public class InstrumentBatchObjectVm : IdSelectionBatchObjectVm
{
    public override ValidationResult Validate()
    {
        return base.Validate();
        throw new NotImplementedException();
    }
}

public class InstrumentPeripheralBatchObjectVm : IdSelectionBatchObjectVm
{
    public int InstrumentBatchObjectId { get; set; }
    public string InstrumentPeripheralType { get; set; }
    public int? DurableLabAssetId { get; set; }
    public string DurableLabAssetName { get; set; } // To display the name of the durable asset
}

public abstract class TableColumnBatchObjectVm : BatchObjectVm
{
    public string TableName { get; set; }
    public string VmPropertyName { get; set; }
    public string RequiredMessage { get; set; }
    public string MinValueMessage { get; set; }
    public string MaxValueMessage { get; set; }
    public string RegexMessage { get; set; }
    public string ColumnWidth { get; set; } = "120px";
}

public class TableColumnTextObjectVm : TableColumnBatchObjectVm
{
    public string ValidationRegex { get; set; }
    public int? MinLength { get; set; }
    public int? MaxLength { get; set; }

    public override ValidationResult Validate()
    {
        return base.Validate();
        throw new NotImplementedException();
    }
}

public class TableColumnIntObjectVm : TableColumnBatchObjectVm
{
    public int? MinValue { get; set; }
    public int? MaxValue { get; set; }

    public override ValidationResult Validate()
    {
        return base.Validate();
        throw new NotImplementedException();
    }
}

public class TableColumnDoubleObjectVm : TableColumnBatchObjectVm
{
    public double? MinValue { get; set; }
    public double? MaxValue { get; set; }
    public int? Precision { get; set; }

    public override ValidationResult Validate()
    {
        return base.Validate();
        throw new NotImplementedException();
    }
}

public class TableColumnDateTimeObjectVm : TableColumnBatchObjectVm
{
    public bool DatePartOnly { get; set; }
    public DateTime? DateTimeValue { get; set; }

    public override ValidationResult Validate()
    {
        return base.Validate();
        throw new NotImplementedException();
    }
}

public class TableColumnSelectionObjectVm : TableColumnBatchObjectVm
{
    public SelectorVm Selector { get; set; }

    public override ValidationResult Validate()
    {
        return base.Validate();
        throw new NotImplementedException();
    }
}