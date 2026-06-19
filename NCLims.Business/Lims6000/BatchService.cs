using System;
using NCLims.Business.Lims6000.LabAssets;
using NCLims.Models.Lims6000;

namespace NCLims.Business.Lims6000
{
    public abstract class BatchService
    {
        private ILabAssetsService _labAssertService;

        protected BatchService(ILabAssetsService labAssertService)
        {
            _labAssertService = labAssertService ?? throw new ArgumentNullException(nameof(labAssertService));
        }

        public static void PopulateStandardBatchObjects(Batch batchGraph, ILabAssetsService labAssetService)
        {
            if (labAssetService == null) throw new ArgumentNullException(nameof(labAssetService));

            foreach (var bo in batchGraph.BatchObjects)
            {
                if (string.IsNullOrWhiteSpace(bo.SopField.BatchPropertyName)) continue;
                if (!bo.SopField.ReadOnly)
                    throw new InvalidOperationException(
                        $"Field with property name {bo.SopField.Name} must be Readonly");

                var fields = bo.SopField.BatchPropertyName.Split('.', StringSplitOptions.RemoveEmptyEntries);
                if (fields.Length != 2)
                    throw new InvalidOperationException(
                        $"Should be two fields in non-null BatchPropertyName {bo.SopField.BatchPropertyName} in SopField {bo.SopField.Id}");

                object obj = fields[0] switch
                {
                    nameof(PrepBatch) => (PrepBatch)batchGraph,
                    nameof(PrepBatchSop) => ((PrepBatch)batchGraph).PrepBatchSop,
                    nameof(AnalyticalBatch) => (AnalyticalBatch)batchGraph,
                    nameof(AnalyticalBatchSop) => ((AnalyticalBatch)batchGraph).AnalyticalBatchSop,
                    _ => throw new InvalidOperationException(
                        $"Invalid object name in BatchPropertyName {bo.SopField.BatchPropertyName} in SopField {bo.SopField.Id}")
                };

                var property = obj.GetType().GetProperty(fields[1]);
                if (property is null)
                    throw new InvalidOperationException($"Property {fields[1]} not found in SopField {bo.SopFieldId}");

                switch (bo)
                {
                    case TextBatchObject batchObject:
                        batchObject.TextValue = property.GetValue(obj)?.ToString();
                        break;
                    case DateTimeBatchObject batchObject:
                        batchObject.DateTimeValue = (DateTime)property.GetValue(obj);
                        break;
                    case InstrumentBatchObject batchObject:
                        batchObject.InstrumentId = (int?)property.GetValue(obj);

                        if (batchObject.InstrumentId.HasValue)
                        {
                            var instrumentPeripherals = labAssetService.GetInstrumentPeripherals(batchObject.InstrumentId.Value).GetAwaiter().GetResult();
                            foreach (var peripheral in instrumentPeripherals)
                            {
                                var peripheralBatchObject = new InstrumentPeripheralBatchObject
                                {
                                    InstrumentBatchObjectId = batchObject.Id,
                                    DurableLabAssetId = peripheral.DurableLabAssetId,
                                    InstrumentPeripheralType = peripheral.PeripheralType,
                                };

                                batchObject.InstrumentPeripheralBatchObjects.Add(peripheralBatchObject);
                            }
                        }
                        break;
                    default:
                        throw new InvalidOperationException($"Unknown BatchObject Type: '{bo.GetType()}' for BatchObjectId from SopField: '{bo.SopFieldId}'");
                }
            }
        }

        public static void HarvestStandardBatchObjects(Batch batchGraph)
        {
            foreach (var bo in batchGraph.BatchObjects)
            {
                if (string.IsNullOrWhiteSpace(bo.SopField.BatchPropertyName)) continue;
                if (!bo.SopField.ReadOnly)
                    throw new InvalidOperationException(
                        $"Field with property name {bo.SopField.Name} must be Readonly");

                var fields = bo.SopField.BatchPropertyName.Split('.', StringSplitOptions.RemoveEmptyEntries);
                if (fields.Length != 2)
                    throw new InvalidOperationException(
                        $"Should be two fields in non-null BatchPropertyName {bo.SopField.BatchPropertyName} in SopField {bo.SopField.Id}");

                object obj = fields[0] switch
                {
                    nameof(PrepBatch) => (PrepBatch)batchGraph,
                    nameof(PrepBatchSop) => ((PrepBatch)batchGraph).PrepBatchSop,
                    nameof(AnalyticalBatch) => (AnalyticalBatch)batchGraph,
                    nameof(AnalyticalBatchSop) => ((AnalyticalBatch)batchGraph).AnalyticalBatchSop,
                    _ => throw new InvalidOperationException(
                        $"Invalid object name in BatchPropertyName {bo.SopField.BatchPropertyName} in SopField {bo.SopField.Id}")
                };

                var property = obj.GetType().GetProperty(fields[1]);
                if (property is null)
                    throw new InvalidOperationException($"Property {fields[1]} not found in SopField {bo.SopFieldId}");

                switch (bo)
                {
                    case TextBatchObject batchObject:
                        property.SetValue(obj, batchObject.TextValue);
                        break;
                    case DateTimeBatchObject batchObject:
                        property.SetValue(obj, batchObject.DateTimeValue);
                        break;
                    case InstrumentBatchObject batchObject:
                        property.SetValue(obj, batchObject.InstrumentId);
                        break;
                    default:
                        throw new InvalidOperationException($"Unknown BatchObject Type: '{bo.GetType()}' for BatchObjectId from SopField: '{bo.SopFieldId}'");
                }
            }
        }
    }
}
