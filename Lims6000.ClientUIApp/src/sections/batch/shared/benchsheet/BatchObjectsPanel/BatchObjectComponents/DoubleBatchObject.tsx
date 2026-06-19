import React from 'react';
import { Input } from 'antd';
import { SingleValueBatchObjectVm } from '../../../../prepBatch/types';

interface DoubleBatchObjectProps {
  batchObject: SingleValueBatchObjectVm & { 
    doubleValue?: number; 
    minDoubleValue?: number;
    maxDoubleValue?: number;
    precision?: number;
  };
  value: number;
  onChange: (value: number) => void;
  disabled?: boolean;
}

export const DoubleBatchObject: React.FC<DoubleBatchObjectProps> = ({ 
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
        <span>{batchObject.DoubleValue || batchObject.doubleValue || value || ''}</span>
      </div>
    );
  }

  return (
    <Input
      type="number"
      value={value !== undefined ? value : (batchObject.DoubleValue || batchObject.doubleValue || '')}
      onChange={(e) => onChange(parseFloat(e.target.value) || 0)}
      min={batchObject.minDoubleValue}
      max={batchObject.maxDoubleValue}
      step={batchObject.precision ? Math.pow(10, -batchObject.precision) : 0.01}
      style={inputStyle}
      placeholder={batchObject.displayName}
    />
  );
};