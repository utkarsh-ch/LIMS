import React from 'react';
import { SingleValueBatchObjectVm } from '../../../prepBatch/types';
import { TextBatchObject } from './BatchObjectComponents/TextBatchObject';
import { DateTimeBatchObject } from './BatchObjectComponents/DateTimeBatchObject';
import { DoubleBatchObject } from './BatchObjectComponents/DoubleBatchObject';
import { LabAssetBatchObject } from './BatchObjectComponents/LabAssetBatchObject';
import { UserBatchObject } from './BatchObjectComponents/UserBatchObject';
import { SopEnumBatchObject } from './BatchObjectComponents/SopEnumBatchObject';
import { InstrumentBatchObject } from './BatchObjectComponents/InstrumentBatchObject';
import { TableColumnBatchObject } from './BatchObjectComponents/TableColumnBatchObject';

interface BatchObjectRendererProps {
  batchObject: SingleValueBatchObjectVm;
  value?: any;
  onChange?: (value: any) => void;
  disabled?: boolean;
  hasError?: boolean;
}

export const BatchObjectRenderer: React.FC<BatchObjectRendererProps> = ({
  batchObject,
  value,
  onChange,
  disabled = false,
  hasError = false,
}) => {
  if (!batchObject) return null;

  const components: Record<string, React.ComponentType<any>> = {
    TextBatchObjectVm: TextBatchObject,
    DateTimeBatchObjectVm: DateTimeBatchObject,
    DoubleBatchObjectVm: DoubleBatchObject,
    LabAssetBatchObjectVm: LabAssetBatchObject,
    UserBatchObjectVm: UserBatchObject,
    SopEnumSelectionBatchObjectVm: SopEnumBatchObject,
    InstrumentBatchObjectVm: InstrumentBatchObject,
    InstrumentPeripheralBatchObjectVm: InstrumentBatchObject,
    TableColumnTextObjectVm: TableColumnBatchObject,
    TableColumnIntObjectVm: TableColumnBatchObject,
    TableColumnDoubleObjectVm: TableColumnBatchObject,
    TableColumnDateTimeObjectVm: TableColumnBatchObject,
    TableColumnSelectionObjectVm: TableColumnBatchObject,
  };

  // Handle missing $type by inferring from properties
  let actualType = batchObject.$type;
  if (!actualType) {
    // Infer type from properties if $type is missing
    const bo = batchObject as any;
    if (bo.textValue !== undefined || bo.name?.toLowerCase().includes('id')) {
      actualType = 'TextBatchObjectVm';
    } else if (bo.dateTimeValue !== undefined || bo.datePartOnly !== undefined) {
      actualType = 'DateTimeBatchObjectVm';
    } else if (bo.doubleValue !== undefined || bo.precision !== undefined) {
      actualType = 'DoubleBatchObjectVm';
    } else if (bo.selectedId !== undefined || bo.selectionTypeId !== undefined) {
      // Could be various selection types, default to LabAssetBatchObjectVm
      actualType = 'LabAssetBatchObjectVm';
    } else {
      // Default fallback to TextBatchObject for unknown types
      actualType = 'TextBatchObjectVm';
    }
  }

  const Component = components[actualType];
  if (!Component) {
    return (
      <div
        style={{
          background: '#fff2f0',
          border: '1px solid #ffccc7',
          borderRadius: '6px',
          fontSize: '14px',
          color: '#cf1322',
          height: '36px',
          display: 'flex',
          alignItems: 'center',
        }}
      >
        <span>
          Unsupported type: {batchObject.$type || 'unknown'} ({batchObject.displayName})
        </span>
      </div>
    );
  }

  // 🔑 Selection types must send/hold numeric selectedId
  const isSelectionType = ['LabAssetBatchObjectVm', 'UserBatchObjectVm', 'SopEnumSelectionBatchObjectVm', 'InstrumentBatchObjectVm', 'InstrumentPeripheralBatchObjectVm'].includes(
    actualType
  );

  // value to pass to the child (prefer prop value, then fallback based on type)
  let rawValue = value;
  if (rawValue === undefined || rawValue === null) {
    const bo = batchObject as any;
    switch (actualType) {
      case 'TextBatchObjectVm':
        rawValue = bo.textValue ?? bo.TextValue ?? null;
        break;
      case 'DateTimeBatchObjectVm':
        rawValue = bo.dateTimeValue ?? bo.DateTimeValue ?? null;
        break;
      case 'DoubleBatchObjectVm':
        rawValue = bo.doubleValue ?? bo.DoubleValue ?? null;
        break;
      default:
        rawValue = bo.selectedId ?? bo.SelectedId ?? null;
        break;
    }
  }
  const normalizedValue = isSelectionType
    ? rawValue == null
      ? null
      : typeof rawValue === 'number'
      ? rawValue
      : Number(rawValue)
    : rawValue;

  // onChange that guarantees numbers for selection types
  const handleChange = (next: any) => {
    if (!onChange) return;
    if (isSelectionType) {
      onChange(next == null ? null : typeof next === 'number' ? next : Number(next));
    } else {
      onChange(next);
    }
  };


  return (
    <Component
      batchObject={batchObject}
      value={normalizedValue}
      onChange={handleChange}
      disabled={disabled}
      hasError={hasError}
    />
  );
};
