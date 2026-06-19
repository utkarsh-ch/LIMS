import React from 'react';
import { Select } from 'antd';
import { SingleValueBatchObjectVm } from '../../../../prepBatch/types';

const { Option } = Select;

interface SopEnumBatchObjectProps {
  batchObject: SingleValueBatchObjectVm & { 
    selectedId?: number;
    selector?: {
      selectors: Record<string, number | null>;
    };
  };
  value: number | null;
  onChange: (value: number | null) => void;
  disabled?: boolean;
}

export const SopEnumBatchObject: React.FC<SopEnumBatchObjectProps> = ({ 
  batchObject, 
  value, 
  onChange, 
  disabled = false 
}) => {
  const isDisabled = disabled || batchObject.readOnly;
  
  // Cast to IdSelectionBatchObjectVm to access selectedId and selector properties
  const idSelectionBatchObject = batchObject as any;
  
  const inputStyle = {
    width: '100%',
    height: '36px',
    fontSize: '14px',
    fontFamily: '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif',
    border: '1px solid #d9d9d9',
    borderRadius: '6px',
    backgroundColor: isDisabled ? '#f5f5f5' : '#ffffff',
    color: isDisabled ? '#00000040' : '#000000d9'
  };

  const selector = idSelectionBatchObject.Selector || idSelectionBatchObject.selector;
  const selectorsArray = selector?.items || [];

  if (isDisabled) {
    const selectedId = idSelectionBatchObject.SelectedId || idSelectionBatchObject.selectedId || value;
    const selectedItem = selectorsArray.find(item => item.id === selectedId);
    
    return (
      <div style={{ 
        padding: '4px 11px',
        background: '#f5f5f5',
        border: '1px solid #d9d9d9',
        borderRadius: '6px',
        fontSize: '14px',
        color: '#666',
        height: '36px',
        display: 'flex',
        alignItems: 'center'
      }}>
        <span>{selectedItem?.text || ''}</span>
      </div>
    );
  }

  return (
    <Select
      value={value !== undefined ? value : (idSelectionBatchObject.SelectedId || idSelectionBatchObject.selectedId)}
      onChange={onChange}
      showSearch
      placeholder="Select option..."
      filterOption={(input, option) =>
        String(option?.children || '').toLowerCase().includes(input.toLowerCase())
      }
      style={inputStyle}
      dropdownStyle={{
        minHeight: '200px',
        maxHeight: '300px',
        fontSize: '14px',
        fontFamily: '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif'
      }}
      suffixIcon={
        <svg width="12" height="12" viewBox="0 0 12 12" fill="none">
          <path d="M2.5 4.5L6 8L9.5 4.5" stroke="#666" strokeWidth="1.5" strokeLinecap="round" strokeLinejoin="round"/>
        </svg>
      }
      notFoundContent={selectorsArray.length === 0 ? "No options available" : "No matching options"}
    >
      {selectorsArray.map(item => (
        <Option 
          key={item.id} 
          value={item.id}
        >
          {item.text}
        </Option>
      ))}
    </Select>
  );
};