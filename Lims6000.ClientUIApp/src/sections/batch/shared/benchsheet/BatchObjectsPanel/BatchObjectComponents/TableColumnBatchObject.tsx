import React from 'react';
import { Table } from 'antd';
import { SingleValueBatchObjectVm } from '../../../../prepBatch/types';

interface TableColumnBatchObjectProps {
  batchObject: SingleValueBatchObjectVm & { 
    tableColumns?: Array<{
      columnName: string;
      dataType: string;
      isRequired: boolean;
      displayName: string;
    }>;
    tableData?: Array<Record<string, any>>;
  };
  value: Array<Record<string, any>>;
  onChange: (value: Array<Record<string, any>>) => void;
  disabled?: boolean;
}

export const TableColumnBatchObject: React.FC<TableColumnBatchObjectProps> = ({ 
  batchObject, 
  value, 
  onChange, 
  disabled = false 
}) => {
  const isDisabled = disabled || batchObject.readOnly;
  
  const tableStyle = {
    fontSize: '14px',
    fontFamily: '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif',
    border: '1px solid #d9d9d9',
    borderRadius: '6px',
    backgroundColor: isDisabled ? '#f5f5f5' : '#ffffff'
  };

  // Generate columns from BatchObject definition
  const columns = (batchObject.tableColumns || []).map(col => ({
    title: col.displayName || col.columnName,
    dataIndex: col.columnName,
    key: col.columnName,
    required: col.isRequired,
    render: (text: any, record: any, index: number) => {
      if (isDisabled) {
        return (
          <div style={{ 
            padding: '4px 8px',
            background: 'transparent',
            fontSize: '14px',
            color: '#666'
          }}>
            {text || ''}
          </div>
        );
      }

      // Editable cell based on data type
      switch (col.dataType?.toLowerCase()) {
        case 'number':
        case 'double':
        case 'decimal':
          return (
            <input
              type="number"
              value={text || ''}
              onChange={(e) => {
                const newData = [...(value || [])];
                if (!newData[index]) newData[index] = {};
                newData[index][col.columnName] = parseFloat(e.target.value) || 0;
                onChange(newData);
              }}
              style={{
                width: '100%',
                height: '28px',
                fontSize: '14px',
                border: '1px solid #d9d9d9',
                borderRadius: '4px',
                padding: '2px 8px'
              }}
            />
          );
        
        case 'date':
        case 'datetime':
          return (
            <input
              type="date"
              value={text ? new Date(text).toISOString().split('T')[0] : ''}
              onChange={(e) => {
                const newData = [...(value || [])];
                if (!newData[index]) newData[index] = {};
                newData[index][col.columnName] = e.target.value;
                onChange(newData);
              }}
              style={{
                width: '100%',
                height: '28px',
                fontSize: '14px',
                border: '1px solid #d9d9d9',
                borderRadius: '4px',
                padding: '2px 8px'
              }}
            />
          );
        
        default: // text
          return (
            <input
              type="text"
              value={text || ''}
              onChange={(e) => {
                const newData = [...(value || [])];
                if (!newData[index]) newData[index] = {};
                newData[index][col.columnName] = e.target.value;
                onChange(newData);
              }}
              style={{
                width: '100%',
                height: '28px',
                fontSize: '14px',
                border: '1px solid #d9d9d9',
                borderRadius: '4px',
                padding: '2px 8px'
              }}
            />
          );
      }
    }
  }));

  // Add action column for add/remove rows if not disabled
  if (!isDisabled) {
    columns.push({
      title: 'Actions',
      key: 'actions',
      width: 100,
      render: (text: any, record: any, index: number) => (
        <div style={{ display: 'flex', gap: '8px' }}>
          <button
            onClick={() => {
              const newData = [...(value || [])];
              newData.splice(index, 1);
              onChange(newData);
            }}
            style={{
              fontSize: '12px',
              padding: '2px 8px',
              border: '1px solid #ff4d4f',
              borderRadius: '4px',
              background: '#fff',
              color: '#ff4d4f',
              cursor: 'pointer'
            }}
          >
            Remove
          </button>
        </div>
      )
    });
  }

  const dataSource = (value || batchObject.tableData || []).map((row, index) => ({
    ...row,
    key: index
  }));

  return (
    <div style={{ width: '100%' }}>
      <Table
        columns={columns}
        dataSource={dataSource}
        style={tableStyle}
        pagination={false}
        size="small"
        scroll={{ x: 'max-content' }}
        bordered
      />
      
      {!isDisabled && (
        <div style={{ marginTop: '8px' }}>
          <button
            onClick={() => {
              const newData = [...(value || [])];
              const newRow: Record<string, any> = {};
              // Initialize new row with empty values based on column types
              (batchObject.tableColumns || []).forEach(col => {
                switch (col.dataType?.toLowerCase()) {
                  case 'number':
                  case 'double':
                  case 'decimal':
                    newRow[col.columnName] = 0;
                    break;
                  case 'date':
                  case 'datetime':
                    newRow[col.columnName] = new Date().toISOString();
                    break;
                  default:
                    newRow[col.columnName] = '';
                }
              });
              newData.push(newRow);
              onChange(newData);
            }}
            style={{
              fontSize: '14px',
              padding: '6px 16px',
              border: '1px solid #1890ff',
              borderRadius: '6px',
              background: '#fff',
              color: '#1890ff',
              cursor: 'pointer'
            }}
          >
            Add Row
          </button>
        </div>
      )}
    </div>
  );
};