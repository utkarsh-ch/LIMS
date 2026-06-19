using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using NCLims.Models.DTOs;
using NCLims.Models.Lims6000.LabAssets;

namespace NCLims.Models.Lims6000;

public abstract class BatchObject : BaseModel
{
    public int SopFieldId { get; set; }
    public SopField SopField { get; set; }
    public int BatchId { get; set; }
    public Batch Batch { get; set; }

    public abstract BatchObjectVm CreateBatchFieldVm();

    public static void UpdateWritableSingleValueBatchObjects(
        IEnumerable<SingleValueBatchObjectVm> vmBatchObjects,
        IEnumerable<SingleValueBatchObject> batchObjects)
    {
        var writeableBatchObjects = batchObjects
            .Where(bo => !bo.SopField.ReadOnly)
            .ToList();

        foreach (var batchObject in writeableBatchObjects)
        {
            var vm = vmBatchObjects.Single(vm => vm.BatchObjectId == batchObject.Id);
            batchObject.UpdateBatchObject(vm);
        }
    }

    public static void CreateWritableSingleValueBatchObjects(
          IEnumerable<SingleValueBatchObjectVm> vmBatchObjects,
          IEnumerable<SingleValueBatchObject> batchObjects)
    {
        var writeableBatchObjects = batchObjects
            .Where(bo => !bo.SopField.ReadOnly)
            .ToList();

        foreach (var batchObject in writeableBatchObjects)
        {
            var vm = vmBatchObjects.Single(vm => vm.Row == batchObject.SopField.Row && vm.Column == batchObject.SopField.Column);
            batchObject.UpdateBatchObject(vm);
        }
    }

}

public abstract class SingleValueBatchObject : BatchObject
{
    public abstract void UpdateBatchObject(SingleValueBatchObjectVm vm);
    protected void InitializeBatchFieldVm(SingleValueBatchObjectVm batchFieldVm)
    {
        batchFieldVm.BatchObjectId = Id;
        batchFieldVm.Name = SopField.Name;
        batchFieldVm.DisplayName = SopField.DisplayName;
        batchFieldVm.Row = SopField.Row;
        batchFieldVm.Column = SopField.Column;
        batchFieldVm.Required = SopField.Required;
        batchFieldVm.ReadOnly = SopField.ReadOnly;
        batchFieldVm.Section = SopField.Section;
    }
}

public class DateTimeBatchObject : SingleValueBatchObject
{
    public bool DatePartOnly { get; set; }
    public DateTime? DateTimeValue { get; set; }
    public override SingleValueBatchObjectVm CreateBatchFieldVm()
    {
        var vm = new DateTimeBatchObjectVm { DateTimeValue = DateTimeValue, DatePartOnly = DatePartOnly };
        InitializeBatchFieldVm(vm);
        return vm;
    }

    public override void UpdateBatchObject(SingleValueBatchObjectVm vm)
    {
        var vmdt = vm as DateTimeBatchObjectVm;
        DateTimeValue = vmdt.DateTimeValue;
    }

    public override string ToString()
    {
        return DatePartOnly
          ? DateTimeValue?.ToString("d")
          : DateTimeValue?.ToString("g");
    }
}

public class TextBatchObject : SingleValueBatchObject
{
    public string TextValue { get; set; }
    public override SingleValueBatchObjectVm CreateBatchFieldVm()
    {
        var vm = new TextBatchObjectVm { TextValue = TextValue };
        InitializeBatchFieldVm(vm);
        return vm;
    }

    public override void UpdateBatchObject(SingleValueBatchObjectVm vm)
    {
        var vmtxt = vm as TextBatchObjectVm;
        TextValue = vmtxt.TextValue;
    }

    public override string ToString()
    {
        return TextValue;
    }
}

public class DoubleBatchObject : SingleValueBatchObject
{
    public double? DoubleValue { get; set; }

    public override BatchObjectVm CreateBatchFieldVm()
    {
        var sopField = SopField as DoubleSopField;
        var vm = new DoubleBatchObjectVm()
        {
            DoubleValue = DoubleValue,
            MaxDoubleValue = sopField.MaxDoubleValue,
            MinDoubleValue = sopField.MinDoubleValue,
            Precision = sopField.Precision
        };
        InitializeBatchFieldVm(vm);
        return vm;
    }

    public override void UpdateBatchObject(SingleValueBatchObjectVm vm)
    {
        var vmDouble = vm as DoubleBatchObjectVm;
        DoubleValue = vmDouble.DoubleValue;
    }

    public override string ToString()
    {
        return DoubleValue is null
            ? "null" : DoubleValue.ToString();
    }
}

public class SopEnumBatchObject : SingleValueBatchObject
{
    public int? SopEnumItemId { get; set; }
    public SopEnumItem SopEnumItem { get; set; }
    public override SingleValueBatchObjectVm CreateBatchFieldVm()
    {
        var vm = new SopEnumSelectionBatchObjectVm
        {
            SelectedId = SopEnumItemId,
            SelectionTypeId = ((SopEnumSopField)SopField).SopEnumTypeId ?? 0
        };
        InitializeBatchFieldVm(vm);
        return vm;
    }

    public override void UpdateBatchObject(SingleValueBatchObjectVm vm)
    {
        var vmss = vm as SopEnumSelectionBatchObjectVm;
        SopEnumItemId = vmss.SelectedId;
    }
}

public class LabAssetBatchObject : SingleValueBatchObject
{
    public int? LabAssetId { get; set; }
    public LabAsset LabAsset { get; set; }

    public override SingleValueBatchObjectVm CreateBatchFieldVm()
    {
        var vm = new LabAssetBatchObjectVm
        {
            SelectedId = LabAssetId,
            SelectionTypeId = ((LabAssetSopField)SopField).LabAssetTypeId ?? 0
        };
        InitializeBatchFieldVm(vm);
        return vm;
    }

    public class ReagentLabAssetBatchObject : LabAssetBatchObject
    {
        public decimal? Amount { get; set; }
        [StringLength(50)]
        public string UnitOfMeasure { get; set; }
        [StringLength(1000)]
        public string Notes { get; set; }
    }


    public override void UpdateBatchObject(SingleValueBatchObjectVm vm)
    {
        var vmla = vm as LabAssetBatchObjectVm;
        LabAssetId = vmla.SelectedId;
    }

    public override string ToString()
    {
        return LabAssetId.ToString();
    }
}

public class InstrumentBatchObject : SingleValueBatchObject
{
    public int? InstrumentId { get; set; }
    public Instrument Instrument { get; set; }

    public ICollection<InstrumentPeripheralBatchObject> InstrumentPeripheralBatchObjects { get; set; } = [];

    public override SingleValueBatchObjectVm CreateBatchFieldVm()
    {
        var vm = new InstrumentBatchObjectVm
        {
            SelectedId = InstrumentId,
            SelectionTypeId = ((InstrumentTypeSopField)SopField).InstrumentTypeId ?? 0
        };
        InitializeBatchFieldVm(vm);
        return vm;
    }

    public override void UpdateBatchObject(SingleValueBatchObjectVm vm)
    {
        var vmla = vm as InstrumentBatchObjectVm;
        InstrumentId = vmla.SelectedId;
    }

    public override string ToString()
    {
        return InstrumentId.ToString();
    }
}

public class InstrumentPeripheralBatchObject : BatchObject
{
    public int InstrumentBatchObjectId { get; set; }
    public InstrumentBatchObject InstrumentBatchObject { get; set; }
    [Required]
    [StringLength(250)]
    public string InstrumentPeripheralType { get; set; }
    public int DurableLabAssetId { get; set; }
    public DurableLabAsset DurableLabAsset { get; set; }

    public override BatchObjectVm CreateBatchFieldVm()
    {
        var vm = new LabAssetBatchObjectVm
        {
        };
        return vm;
    }

}

public class UserBatchObject : SingleValueBatchObject
{
    public int? ApplicationUserId { get; set; }
    public int ApplicationUser { get; set; }
    public override SingleValueBatchObjectVm CreateBatchFieldVm()
    {
        var vm = new UserBatchObjectVm
        {
            SelectedId = ApplicationUserId,
            Role = ((UserSopField)SopField).Role,
            Permission = ((UserSopField)SopField).Permission
        };
        InitializeBatchFieldVm(vm);
        return vm;
    }

    public override void UpdateBatchObject(SingleValueBatchObjectVm vm)
    { 
        var vmu = vm as UserBatchObjectVm;
        ApplicationUserId = vmu.SelectedId;
    }

    public override string ToString()
    {
        return ApplicationUserId.ToString();
    }
}

