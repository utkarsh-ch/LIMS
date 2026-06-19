import React from 'react';
import { DatePicker } from 'antd';
import dayjs from 'dayjs';
import { SingleValueBatchObjectVm } from '../../../../prepBatch/types';

interface DateTimeBatchObjectProps {
  batchObject: SingleValueBatchObjectVm & { dateTimeValue?: string; datePartOnly?: boolean };
  value: string | null;
  onChange: (value: string | null) => void;
  disabled?: boolean;
}

export const DateTimeBatchObject: React.FC<DateTimeBatchObjectProps> = ({ 
  batchObject, 
  value, 
  onChange, 
  disabled = false 
}) => {
  const isDisabled = disabled || batchObject.readOnly;
  
  const inputStyle = {
    width: '100%',
    height: '32px',
    fontSize: '14px',
    fontFamily: '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif',
    border: '1px solid #d9d9d9',
    borderRadius: '6px',
    padding: '4px 11px',
    backgroundColor: isDisabled ? '#f5f5f5' : '#ffffff',
    color: isDisabled ? '#00000040' : '#000000d9'
  };

  if (isDisabled) {
    return (
      <div style={{ 
        padding: '4px 11px',
        background: '#f5f5f5',
        border: '1px solid #d9d9d9',
        borderRadius: '6px',
        fontSize: '14px',
        color: '#666',
        height: '32px',
        display: 'flex',
        alignItems: 'center'
      }}>
        <span>{(batchObject.DateTimeValue || batchObject.dateTimeValue) ? new Date(batchObject.DateTimeValue || batchObject.dateTimeValue).toLocaleDateString() : ''}</span>
      </div>
    );
  }

  return (
    <DatePicker
      value={value ? dayjs(value) : ((batchObject.DateTimeValue || batchObject.dateTimeValue) ? dayjs(batchObject.DateTimeValue || batchObject.dateTimeValue) : null)}
      onChange={(date) => onChange(date ? date.toISOString() : null)}
      format={batchObject.datePartOnly ? "MM/DD/YYYY" : "MM/DD/YYYY HH:mm"}
      style={inputStyle}
      showTime={!batchObject.datePartOnly}
    />
  );
};