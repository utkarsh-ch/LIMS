import React, { useState, useEffect, useRef } from 'react';

import {
  EditOutlined,
  SaveOutlined,
  CloseOutlined,
  DeleteOutlined,
  PlusOutlined,
  ExclamationCircleOutlined,
} from '@ant-design/icons';
import { Table, Form, Button, Space, Tooltip, Popconfirm, Badge, message } from 'antd';
import { TableProps } from 'antd/lib/table';
import dayjs from 'dayjs';

import { useValidation, ValidationError } from '../contexts/ValidationContext';
import EditableCell from './EditableCell';

export interface EditableColumn {
  dataIndex: string;
  title: string;
  inputType?: 'text' | 'select' | 'date' | 'number' | 'textarea' | 'checkbox';
  editable?: boolean;
  editComponent?: React.ComponentType<any>;
  rules?: any[];
  options?: { value: string | number; label: string }[];
  inputProps?: any;
  render?: (value: any, record: any) => React.ReactNode;
  [key: string]: any;
}

interface ValidatedEditableTableProps<RecordType extends Record<string, any>>
  extends Omit<TableProps<RecordType>, 'columns'> {
  columns: EditableColumn[];
  dataSource: RecordType[];
  onSave: (record: RecordType) => void | Promise<void>;
  onDelete?: (record: RecordType) => void;
  onAdd?: (defaultValues?: any) => void;
  onCancel?: (record: RecordType) => void;
  rowKey: string;
  editable?: boolean;
  addButtonText?: string;
  defaultValues?: any;
  showDeleteButton?: (record: RecordType) => boolean;
  autoSaveOnUnmount?: boolean;
  autoEditNewRecords?: boolean;
  validationTab?: string;
}

function ValidatedEditableTable<RecordType extends Record<string, any>>({
  columns,
  dataSource,
  onSave,
  onDelete,
  onAdd,
  onCancel,
  rowKey,
  editable = true,
  addButtonText = 'Add New',
  defaultValues = {},
  showDeleteButton,
  autoSaveOnUnmount = true,
  autoEditNewRecords = false,
  validationTab,
  ...restProps
}: ValidatedEditableTableProps<RecordType>) {
  const [form] = Form.useForm();
  const [editingKey, setEditingKey] = useState<string | number>('');
  const [data, setData] = useState<RecordType[]>([]);
  const [saving, setSaving] = useState(false);
  const [rowErrors, setRowErrors] = useState<Record<string | number, ValidationError[]>>({});
  
  const editingRecordRef = useRef<RecordType | null>(null);
  const { addErrors, removeError, clearErrors, getFieldError, validationState } = useValidation();

  useEffect(() => {
    setData(dataSource);
  }, [dataSource]);

  useEffect(() => {
    const errors: Record<string | number, ValidationError[]> = {};
    validationState.errors.forEach(error => {
      if (error.rowKey !== undefined && (!validationTab || error.tab === validationTab)) {
        if (!errors[error.rowKey]) {
          errors[error.rowKey] = [];
        }
        errors[error.rowKey].push(error);
      }
    });
    setRowErrors(errors);
  }, [validationState.errors, validationTab]);

  useEffect(() => {
    if (autoEditNewRecords && dataSource.length > 0 && editingKey === '') {
      const newRecord = dataSource.find(record => {
        const id = record[rowKey];
        return typeof id === 'number' && id < 0;
      });
      
      if (newRecord) {
        edit(newRecord);
      }
    }
  }, [dataSource, autoEditNewRecords, editingKey, rowKey]);

  useEffect(() => {
    return () => {
      if (autoSaveOnUnmount && editingKey !== '' && editingRecordRef.current) {
        form
          .validateFields()
          .then(values => {
            const updatedRecord = {
              ...editingRecordRef.current!,
              ...values,
            };

            columns.forEach(col => {
              const key = col.dataIndex;
              const value = values[key];

              if (col.inputType === 'date' && value && dayjs.isDayjs(value)) {
                (updatedRecord as any)[key] = value.toISOString();
              } else if (col.inputType === 'date' && !value) {
                (updatedRecord as any)[key] = null;
              } else if (col.inputType === 'select' && (value === 'true' || value === 'false')) {
                (updatedRecord as any)[key] = value === 'true';
              } else {
                (updatedRecord as any)[key] = value;
              }
            });

            onSave(updatedRecord);
          })
          .catch(error => {
            console.warn('⚠️ Auto-save failed on unmount:', error);
          });
      }
    };
  }, []);

  const isEditing = (record: RecordType): boolean => {
    const key = record[rowKey]?.toString();
    return key === editingKey.toString();
  };

  const edit = (record: RecordType) => {
    editingRecordRef.current = record;
    const formValues: Record<string, any> = { ...record };

    columns.forEach(col => {
      const dataIndex = col.dataIndex;
      if (col.inputType === 'date' && record[dataIndex]) {
        try {
          const dateValue = record[dataIndex];
          if (typeof dateValue === 'string') {
            formValues[dataIndex] = dayjs(dateValue);
          }
        } catch (e) {
          console.warn(`Failed to convert date field ${col.dataIndex}`, e);
        }
      }

      if (col.inputType === 'select' && typeof record[dataIndex] === 'boolean') {
        formValues[dataIndex] = record[dataIndex].toString();
      }
    });

    form.setFieldsValue(formValues);
    setEditingKey(record[rowKey]?.toString());
    
    if (validationTab) {
      clearErrors(validationTab);
    }
  };

  const cancel = () => {
    if (editingRecordRef.current && onCancel) {
      const record = editingRecordRef.current;
      const id = record[rowKey];
      if (typeof id === 'number' && id < 0) {
        onCancel(record);
      }
    }
    
    setEditingKey('');
    editingRecordRef.current = null;
    form.resetFields();
    
    if (validationTab) {
      clearErrors(validationTab);
    }
  };

  const save = async (record: RecordType) => {
    try {
      setSaving(true);
      
      await form.validateFields();
      const values = form.getFieldsValue();

      const updatedRecord = { ...record };

      Object.keys(values).forEach(key => {
        const column = columns.find(col => col.dataIndex === key);
        const value = values[key];

        if (column?.inputType === 'date' && value && dayjs.isDayjs(value)) {
          (updatedRecord as any)[key] = value.toISOString();
        } else if (column?.inputType === 'date' && !value) {
          (updatedRecord as any)[key] = null;
        } else if (column?.inputType === 'select' && (value === 'true' || value === 'false')) {
          (updatedRecord as any)[key] = value === 'true';
        } else {
          (updatedRecord as any)[key] = value;
        }
      });

      const result = onSave(updatedRecord);
      if (result instanceof Promise) {
        await result;
      }
      
      setEditingKey('');
      editingRecordRef.current = null;
      
      if (validationTab) {
        clearErrors(validationTab);
      }
    } catch (error: any) {
      if (error.errorFields) {
        const errors: ValidationError[] = error.errorFields.map((field: any) => ({
          field: field.name[0],
          message: field.errors[0],
          tab: validationTab,
          rowKey: record[rowKey],
          severity: 'error',
        }));
        
        addErrors(errors);
        
        const fieldNames = error.errorFields.map((f: any) => f.name[0]).join(', ');
        message.error(`Validation failed for: ${fieldNames}`);
      } else {
        message.error('Validation failed. Please check the highlighted fields.');
      }
    } finally {
      setSaving(false);
    }
  };

  const enhancedColumns = columns.map(col => {
    if (!col.editable) {
      return col;
    }

    const originalRender = col.render;

    return {
      ...col,
      render: (value: any, record: RecordType) => {
        const error = getFieldError(col.dataIndex, record[rowKey]);
        const hasError = !!error;
        
        const content = originalRender ? originalRender(value, record) : value;
        
        if (hasError && !isEditing(record)) {
          return (
            <Tooltip title={error.message} color="red">
              <div style={{ 
                borderBottom: '2px solid #ff4d4f', 
                display: 'inline-block',
                color: '#ff4d4f',
              }}>
                {content}
              </div>
            </Tooltip>
          );
        }
        
        return content;
      },
      onCell: (record: RecordType) => ({
        record,
        dataIndex: col.dataIndex,
        title: col.title,
        inputType: col.inputType,
        editing: isEditing(record),
        form,
        rules: col.rules,
        options: col.options,
        inputProps: col.inputProps,
      }),
    };
  });

  const actionColumn: EditableColumn | null = editable
    ? {
        title: 'Actions',
        dataIndex: 'operation',
        width: '150px',
        render: (_: any, record: RecordType) => {
          const editable = isEditing(record);
          const shouldShowDelete = showDeleteButton ? showDeleteButton(record) : true;
          const hasRowErrors = rowErrors[record[rowKey]]?.length > 0;

          return editable ? (
            <Space>
              <Tooltip title="Save">
                <Button
                  type="primary"
                  icon={<SaveOutlined />}
                  size="small"
                  onClick={() => save(record)}
                  loading={saving}
                />
              </Tooltip>
              <Tooltip title="Cancel">
                <Button icon={<CloseOutlined />} size="small" onClick={cancel} disabled={saving} />
              </Tooltip>
            </Space>
          ) : (
            <Space>
              {hasRowErrors && (
                <Tooltip title={`${rowErrors[record[rowKey]].length} validation error(s)`}>
                  <Badge count={rowErrors[record[rowKey]].length}>
                    <ExclamationCircleOutlined style={{ color: '#ff4d4f', fontSize: 16 }} />
                  </Badge>
                </Tooltip>
              )}
              <Tooltip title="Edit">
                <Button
                  type="text"
                  icon={<EditOutlined />}
                  size="small"
                  disabled={editingKey !== ''}
                  onClick={() => edit(record)}
                />
              </Tooltip>
              {onDelete && shouldShowDelete && (
                <Tooltip title="Delete">
                  <Popconfirm
                    title="Are you sure you want to delete this item?"
                    onConfirm={() => onDelete(record)}
                    okText="Yes"
                    cancelText="No"
                  >
                    <Button
                      type="text"
                      danger
                      icon={<DeleteOutlined />}
                      size="small"
                      disabled={editingKey !== ''}
                    />
                  </Popconfirm>
                </Tooltip>
              )}
            </Space>
          );
        },
      }
    : null;

  const mergedColumns = [...enhancedColumns, ...(actionColumn ? [actionColumn] : [])];

  return (
    <>
      {onAdd && (
        <Button
          type="dashed"
          onClick={() => onAdd(defaultValues)}
          icon={<PlusOutlined />}
          style={{ marginBottom: 16, width: '100%' }}
        >
          {addButtonText}
        </Button>
      )}
      <Form form={form} component={false}>
        <Table
          {...restProps}
          bordered
          dataSource={data}
          columns={mergedColumns}
          rowClassName={(record) => {
            const hasErrors = rowErrors[record[rowKey]]?.length > 0;
            return hasErrors ? 'editable-row-error' : 'editable-row';
          }}
          pagination={{
            onChange: cancel,
            ...restProps.pagination,
          }}
          components={{
            body: {
              cell: EditableCell,
            },
          }}
        />
      </Form>
      <style jsx>{`
        .editable-row-error {
          background-color: #fff2f0 !important;
        }
        .editable-row-error:hover {
          background-color: #ffebe8 !important;
        }
      `}</style>
    </>
  );
}

export default ValidatedEditableTable;