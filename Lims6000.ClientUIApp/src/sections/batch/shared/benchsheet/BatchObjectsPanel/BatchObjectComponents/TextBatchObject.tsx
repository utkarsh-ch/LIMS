import React from 'react';
import { Input } from 'antd';
import { SingleValueBatchObjectVm, TextBatchObjectVm } from '../../../../prepBatch/types';

interface TextBatchObjectProps {
  batchObject: SingleValueBatchObjectVm;
  value: string | undefined;
  onChange: (value: string) => void;
  disabled?: boolean;
}

export const TextBatchObject: React.FC<TextBatchObjectProps> = ({ 
  batchObject, 
  value, 
  onChange, 
  disabled = false 
}) => {
  const isDisabled = disabled || batchObject.readOnly;
  
  // Cast to TextBatchObjectVm to access TextValue property (exact DTO property name)
  const textBatchObject = batchObject as any; // Will have TextValue if $type is 'text'
  const currentValue = value !== undefined ? value : (textBatchObject.TextValue || textBatchObject.textValue || '');
  
  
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
        <span>{currentValue}</span>
      </div>
    );
  }

  return (
    <Input
      type="text"
      value={currentValue}
      onChange={(e) => onChange(e.target.value)}
      style={inputStyle}
      placeholder={batchObject.displayName}
    />
  );
};