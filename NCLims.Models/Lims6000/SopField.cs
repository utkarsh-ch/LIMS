using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NCLims.Models.DTOs;
using NCLims.Models.Lims6000.LabAssets;

namespace NCLims.Models.Lims6000;

public abstract class SopField : EffectiveDateBaseModel
{
    [Required]
    [StringLength(150)]
    public string Section { get; set; }
    [Required]
    [StringLength(150)]
    public string Name { get; set; }
    [StringLength(150)]
    public string DisplayName { get; set; }
    public int Row { get; set; }
    public int Column { get; set; }
    [StringLength(150)]
    public string BatchPropertyName { get; set; }
    public bool Required { get; set; }
    public bool ReadOnly { get; set; }
    public int BatchSopId { get; set; }
    public BatchSop BatchSop { get; set; }
    [StringLength(150)]
    public string RequiredMessage { get; set; }
    [StringLength(150)]
    public string MinValueMessage { get; set; }
    [StringLength(150)]
    public string MaxValueMessage { get; set; }
    [StringLength(150)]
    public string RegexMessage { get; set; }

    public virtual ICollection<BatchObject> BatchObjects { get; set; } = new List<BatchObject>();
}

public abstract class SingleValueSopField : SopField
{
    public abstract BatchObject CreateBatchObject();
}

public class DateTimeSopField : SingleValueSopField
{
    public bool DatePartOnly { get; set; }
    public override BatchObject CreateBatchObject()
    {
        return new DateTimeBatchObject { SopField = this, DatePartOnly = DatePartOnly };
    }
}

public class DoubleSopField : SingleValueSopField
{
    public double MinDoubleValue { get; set; }
    public double MaxDoubleValue { get; set; }
    public int? Precision { get; set; }
    public override BatchObject CreateBatchObject()
    {
        return new DoubleBatchObject() { SopField = this };
    }
}
public class LabAssetSopField : SingleValueSopField
{
    [Required]
    public int? LabAssetTypeId { get; set; }
    public LabAssetType LabAssetType { get; set; }

    public override BatchObject CreateBatchObject()
    {
        var bo = new LabAssetBatchObject { SopField = this };
        return bo;
    }
}

public class ReagentLabAssetSopField : LabAssetSopField
{
    public override BatchObject CreateBatchObject()
    {
        var bo = new LabAssetBatchObject.ReagentLabAssetBatchObject { SopField = this };
        return bo;
    }
}


public class InstrumentTypeSopField : SingleValueSopField
{
    [Required]
    public int? InstrumentTypeId { get; set;}
    public InstrumentType InstrumentType { get; set; }

    public override BatchObject CreateBatchObject()
    {
        var bo = new InstrumentBatchObject { SopField = this };
        return bo;
    }
}

public class SopEnumSopField : SingleValueSopField
{
    [Required]
    public int? SopEnumTypeId { get; set; }
    public SopEnumType SopEnumType { get; set; }
    public override BatchObject CreateBatchObject()
    {
        var bo = new SopEnumBatchObject { SopField = this };
        return bo;
    }
}


public class UserSopField : SingleValueSopField
{
    // TODO: Remove these obsolete foreign key properties after XImport scripts are updated
    // public int ApplicationRoleId { get; set; }
    // public ApplicationRole ApplicationRole { get; set; }
    public string Role { get; set; }
    public string? Permission { get; set; }
    [NotMapped]
    public List<string> UserNames { get; set; }

    public override BatchObject CreateBatchObject()
    {
        var bo = new UserBatchObject { SopField = this };
        return bo;
    }
}

public class TextSopField : SingleValueSopField
{
    public override BatchObject CreateBatchObject()
    {
        var bo = new TextBatchObject { SopField = this };
        return bo;
    }
}

public abstract class TableColumnSopField : SopField
{
    [Required]
    [StringLength(50)]
    public string TableName { get; set; }
    [StringLength(50)]
    public string ColumnWidth { get; set; }
    [Required]
    [StringLength(250)]
    public string VmPropertyName { get; set; }

    public abstract TableColumnBatchObjectVm CreateBatchObjectVm();

    protected void InitializeTableValuedBatchObjectVm(TableColumnBatchObjectVm columnObjectVm)
    {
        columnObjectVm.TableName = TableName;
        columnObjectVm.Name = Name;
        columnObjectVm.DisplayName = DisplayName;
        columnObjectVm.VmPropertyName = VmPropertyName;
        columnObjectVm.MaxValueMessage = MaxValueMessage;
        columnObjectVm.MinValueMessage = MinValueMessage;
        columnObjectVm.RequiredMessage = RequiredMessage;
        columnObjectVm.RegexMessage = RegexMessage;
        columnObjectVm.ReadOnly = ReadOnly;
        columnObjectVm.Required = Required;
        columnObjectVm.Column = Column;
        columnObjectVm.ColumnWidth = ColumnWidth;
    }
}

public class TableColumnTextSopField : TableColumnSopField
{
    [StringLength(250)]
    public string ValidationRegex { get; set; }

    public int? MinLength { get; set; }
    public int? MaxLength { get; set; }

    public override TableColumnBatchObjectVm CreateBatchObjectVm()
    {
        var vm = new TableColumnTextObjectVm
        {
            ValidationRegex = ValidationRegex,
            MinLength = MinLength,
            MaxLength = MaxLength
        };
        InitializeTableValuedBatchObjectVm(vm);
        return vm;
    }
}

public class TableColumnIntSopField : TableColumnSopField
{
    public int? MinIntValue { get; set; }
    public int? MaxIntValue { get; set; }

    public override TableColumnBatchObjectVm CreateBatchObjectVm()
    {
        var vm = new TableColumnIntObjectVm
        {
            MinValue = MinIntValue,
            MaxValue = MaxIntValue
        };
        InitializeTableValuedBatchObjectVm(vm);
        return vm;
    }
}

public class TableColumnDoubleSopField : TableColumnSopField
{
    public double? MinDoubleValue { get; set; }
    public double? MaxDoubleValue { get; set; }
    public int Precision { get; set; }

    public override TableColumnBatchObjectVm CreateBatchObjectVm()
    {
        var vm = new TableColumnDoubleObjectVm
        {
            MinValue = MinDoubleValue,
            MaxValue = MaxDoubleValue,
            Precision = Precision,
        };
        InitializeTableValuedBatchObjectVm(vm);
        return vm;
    }
}

public class TableColumnDateTimeField : TableColumnSopField
{
    public bool DatePartOnly { get; set; }
    public override TableColumnBatchObjectVm CreateBatchObjectVm()
    {
        var vm = new TableColumnDateTimeObjectVm
        {
           DatePartOnly = DatePartOnly
        };
        InitializeTableValuedBatchObjectVm(vm);
        return vm;
    }
}

public class TableColumnSopEnumField : TableColumnSopField
{
    public override TableColumnBatchObjectVm CreateBatchObjectVm()
    {
        var vm = new TableColumnSelectionObjectVm();
        InitializeTableValuedBatchObjectVm(vm);
        return vm;
    }
}



