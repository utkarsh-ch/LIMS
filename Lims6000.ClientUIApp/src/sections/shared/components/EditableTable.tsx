// src/features/shared/components/EditableTable.tsx
import React, { useState, useEffect, useRef, useContext, startTransition, useCallback } from 'react';

import {
  EditOutlined,
  SaveOutlined,
  CloseOutlined,
  DeleteOutlined,
  PlusOutlined,
} from '@ant-design/icons';
import { Table, Form, Button, Space, Tooltip, Popconfirm, Input, InputNumber, message } from 'antd';
import { TableProps } from 'antd/lib/table';
import dayjs from 'dayjs';

import EditableCell from './EditableCell';
import DraggableTableRow from './DraggableTableRow';
import SortableTableRow from './SortableTableRow';
import { 
  RowDetectionUtils, 
  FormDataUtils, 
  EditStateUtils, 
  EventUtils, 
  TableHeightUtils,
  EditStateManager,
  ExpansionStateManager
} from './EditableTableUtils';

// Define the column interface with the additional properties we need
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
  [key: string]: any; // Allow for additional properties
}

interface EditableTableProps<RecordType extends Record<string, any>>
  extends Omit<TableProps<RecordType>, 'columns'> {
  columns: EditableColumn[];
  dataSource: RecordType[];
  onSave: (record: RecordType) => void;
  onDelete?: (record: RecordType) => void;
  onAdd?: (defaultValues?: any) => void;
  onCancel?: (record: RecordType) => void;
  rowKey: string;
  editable?: boolean;
  addButtonText?: string;
  defaultValues?: any;
  showDeleteButton?: (record: RecordType) => boolean;
  autoSaveOnUnmount?: boolean; // New prop to enable auto-save
  autoEditNewRecords?: boolean; // New prop to auto-edit new records
  showChangeIndicator?: (record: RecordType) => boolean; // New prop to show change indicator
  editOnFocus?: boolean; // New prop to enable click-to-edit
  showEditButton?: boolean; // New prop to show/hide edit buttons
  showSaveButton?: boolean; // New prop to show/hide save buttons
  onFieldChange?: (record: RecordType, field: string, newValue: any, oldValue: any) => void; // Field-level change tracking
  onCellClick?: (record: RecordType, dataIndex: string) => void; // Called when a cell is clicked to start editing
  isRecordEditing?: (record: RecordType) => boolean; // External function to check if a record is being edited
  editOnlyFields?: EditableColumn[]; // New prop for fields that only appear during editing as a second row
  dragEnabled?: boolean; // Enable drag-and-drop functionality
  canEdit?: (record: RecordType) => boolean; // External function to check if a record can be edited
}

function EditableTable<RecordType extends Record<string, any>>({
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
  autoSaveOnUnmount = true, // Default to true
  autoEditNewRecords = false, // Default to false
  showChangeIndicator, // New prop to show change indicator
  editOnFocus = false, // New prop to enable click-to-edit
  showEditButton = true, // New prop to show/hide edit buttons
  showSaveButton = true, // New prop to show/hide save buttons
  onFieldChange, // Field-level change tracking
  onCellClick, // Called when a cell is clicked to start editing
  isRecordEditing, // External function to check if a record is being edited
  editOnlyFields = [], // New prop for fields that only appear during editing as a second row
  dragEnabled = false, // Enable drag-and-drop functionality
  canEdit, // External function to check if a record can be edited
  ...restProps
}: EditableTableProps<RecordType>) {
  // Generate unique component ID for tracking mounting/remounting
  const componentId = useRef(`EditableTable_${Math.random().toString(36).substr(2, 9)}`).current;

  const [form] = Form.useForm();
  const [editingKey, setEditingKey] = useState<string | number>('');
  const [editingKeys, setEditingKeys] = useState<Set<string | number>>(() => {
    return new Set();
  }); // For multi-row editing
  const [data, setData] = useState<RecordType[]>([]);
  const [saving, setSaving] = useState(false);
  const [focusedField, setFocusedField] = useState<string | null>(null); // Track which field should be focused
  const [hasUnsavedChanges, setHasUnsavedChanges] = useState(false); // Track if current row has unsaved changes

  // Tab cycling functionality for edit rows with forensic tracking
  const handleTabCycling = (e: React.KeyboardEvent, currentElement: HTMLElement) => {
    const timestamp = Date.now();
    const eventId = `TAB_${timestamp}_${Math.random().toString(36).substr(2, 9)}`;


    if (e.key !== 'Tab') {
      return;
    }

    // Find the editing context (main row + second row if it exists)
    const editingRow = currentElement.closest('.editing-row');
    const editInlineRow = currentElement.closest('.edit-inline-row');


    if (!editingRow && !editInlineRow) {
      return;
    }

    // Get all focusable elements within the editing context
    const editingContext = editingRow?.parentElement || editInlineRow?.parentElement;
    if (!editingContext) {
      return;
    }

    const focusableSelector =
      '.editing-row input:not([disabled]), ' +
      '.editing-row textarea:not([disabled]), ' +
      '.editing-row select:not([disabled]), ' +
      '.editing-row [tabindex]:not([tabindex="-1"]), ' +
      '.edit-inline-row input:not([disabled]), ' +
      '.edit-inline-row textarea:not([disabled]), ' +
      '.edit-inline-row select:not([disabled]), ' +
      '.edit-inline-row [tabindex]:not([tabindex="-1"])';

    const focusableElements = editingContext.querySelectorAll(focusableSelector) as NodeListOf<HTMLElement>;


    if (focusableElements.length <= 1) {
      return;
    }

    // Find current element index
    const currentIndex = Array.from(focusableElements).findIndex(el => el === currentElement);

    if (currentIndex === -1) {
      return;
    }

    // Let browser handle tab navigation naturally - don't preventDefault
    // e.preventDefault(); // Disabled custom tab behavior

    let targetIndex;
    if (e.shiftKey) {
      // Shift+Tab: go to previous element, wrap to last if at first
      targetIndex = currentIndex === 0 ? focusableElements.length - 1 : currentIndex - 1;
    } else {
      // Tab: go to next element, wrap to first if at last
      targetIndex = currentIndex === focusableElements.length - 1 ? 0 : currentIndex + 1;
    }


    // Focus the target element with a slight delay to handle any re-renders
    const targetElement = focusableElements[targetIndex];
    if (targetElement) {

      // Use requestAnimationFrame to ensure DOM updates are complete
      requestAnimationFrame(() => {

        // Re-query the elements in case the DOM was updated
        const updatedFocusableElements = editingContext.querySelectorAll(focusableSelector) as NodeListOf<HTMLElement>;


        // Find the target element by position (more reliable after re-render)
        const updatedTargetElement = updatedFocusableElements[targetIndex];
        if (updatedTargetElement) {

          updatedTargetElement.focus();

          // Verify focus was successful
          setTimeout(() => {
            const actualActiveElement = document.activeElement;
            const focusSuccessful = actualActiveElement === updatedTargetElement;


            // If it's an input element, select all text for easier editing
            if (focusSuccessful && updatedTargetElement instanceof HTMLInputElement && updatedTargetElement.type === 'text') {
              updatedTargetElement.select();
            }
          }, 10);
        } else {
        }
      });
    } else {
    }

  };

  // Simple wrapper for field changes that tracks unsaved changes without delays
  const handleFieldChangeWithTracking = (record: RecordType, field: string, newValue: any, oldValue: any) => {
    // Signal that edit mode activity is happening
    const editManager = EditStateManager.getInstance();
    editManager.setEditing();

    // Mark that we have unsaved changes when a field is modified (immediate)
    if (newValue !== oldValue) {
      setHasUnsavedChanges(true);
    }

    // Pass directly to parent handler (no delays or debouncing at this level)
    if (onFieldChange) {
      onFieldChange(record, field, newValue, oldValue);
    }
  };

  // Keep track of the currently editing record for auto-save
  const editingRecordRef = useRef<RecordType | null>(null);
  const tableRef = useRef<HTMLDivElement>(null);
  const [tableHeight, setTableHeight] = useState<number>(400);

  // Calculate dynamic table height based on viewport - but only for main tables
  useEffect(() => {
    // Check if this is a nested table by looking for parent tables
    const parentTables = tableRef.current?.closest('.ant-table-expanded-row');
    const isNestedTable = !!parentTables;
    
    if (isNestedTable) {
      return; // Don't set up auto height for nested tables
    }
    
    return TableHeightUtils.setupAutoHeight(tableRef, setTableHeight);
  }, []);

  useEffect(() => {
    setData(dataSource);

    // Only clear editing states for major data changes (like complete refreshes)
    // Don't clear for minor field updates that preserve record structure
    const shouldClearEditState = () => {
      const debugInfo = {
        editOnFocus,
        dataLength: data.length,
        dataSourceLength: dataSource.length,
        editingKeysSize: editingKeys.size,
        editingKeysArray: Array.from(editingKeys),
        dataSourceKeys: dataSource.map(record => record[rowKey]?.toString()),
      };


      // For navigation menu management with editOnFocus, NEVER auto-clear edit state
      // Edit mode should only exit on explicit user actions (click other row, expand row)
      if (editOnFocus) {
        return false; // Never auto-clear in editOnFocus mode
      }

      if (!editOnFocus) {
        return true; // Always clear in traditional mode
      }

      // Check if any currently editing records no longer exist
      if (editingKeys.size > 0) {
        const editingKeyArray = Array.from(editingKeys);
        const stillExists = editingKeyArray.every(key =>
          dataSource.some(record => record[rowKey]?.toString() === key.toString())
        );


        if (!stillExists) {
          return true;
        }

        return false;
      }

      return false;
    };

    if (shouldClearEditState()) {
      if (editOnFocus) {
        setEditingKeys(new Set());
        setFocusedField(null);
      } else {
        setEditingKey('');
        editingRecordRef.current = null;
      }
    } else {
    }
  }, [dataSource, editOnFocus, editingKeys, rowKey]); // Temporarily removed data.length

  // Auto-edit new records if enabled
  useEffect(() => {
    if (autoEditNewRecords && dataSource.length > 0) {
      // Find the first record with negative ID (new record)
      const newRecord = dataSource.find(record => EditStateUtils.shouldAutoEdit(record, rowKey));
      
      if (newRecord) {
        const shouldAutoEdit = editOnFocus 
          ? editingKeys.size === 0  // In multi-edit mode, auto-edit if no rows are being edited
          : editingKey === '';      // In single-edit mode, auto-edit if no row is being edited
          
        if (shouldAutoEdit) {
          edit(newRecord);
        }
      }
    }
  }, [dataSource, autoEditNewRecords, editingKey, editingKeys.size, rowKey, editOnFocus]);

  const cancel = useCallback((specificRecord?: RecordType) => {
    // Signal that edit mode transition is happening
    const editManager = EditStateManager.getInstance();
    editManager.setEditing();
    
    if (editOnFocus) {
      // In editOnFocus mode, we exit edit mode for a specific record when it loses focus
      // This is handled automatically by the field change logic
      startTransition(() => {
        if (specificRecord) {
          const key = specificRecord[rowKey]?.toString();
          setEditingKeys(prev => {
            const newSet = new Set(prev);
            newSet.delete(key);
            return newSet;
          });
        } else {
          // Clear all editing states
          setEditingKeys(new Set());
        }
      });
    } else {
      // Traditional single-row editing mode
      // If we're canceling a new record (negative ID), notify parent to remove it
      if (editingRecordRef.current && onCancel) {
        const record = editingRecordRef.current;
        if (EditStateUtils.canHardDelete(record, rowKey)) {
          onCancel(record);
        }
      }
      
      // Batch state updates
      startTransition(() => {
        setEditingKey('');
      });
      editingRecordRef.current = null;
      form.resetFields();
    }
  }, [editOnFocus, onCancel, rowKey, form]);

  // Handle escape key to exit edit mode with validation
  useEffect(() => {
    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === 'Escape') {
        const hasEditingState = editOnFocus ? editingKeys.size > 0 : editingKey !== '';
        
        if (hasEditingState) {
          // Always perform validation before allowing escape from edit mode
          form.validateFields()
            .then(() => {
              // Validation passed - allow escape from edit mode
              if (editOnFocus) {
                setEditingKeys(new Set());
                setFocusedField(null);
                setHasUnsavedChanges(false);
              } else {
                cancel();
                setHasUnsavedChanges(false);
              }
            })
            .catch((errorInfo) => {
              // Validation failed - prevent escape from edit mode
              message.warning('Please fix validation errors before canceling.');
              return;
            });
        }
      }
    };

    document.addEventListener('keydown', handleKeyDown);
    
    return () => {
      document.removeEventListener('keydown', handleKeyDown);
    };
  }, [editOnFocus, editingKeys, editingKey, hasUnsavedChanges, form, cancel]);

  // Generate unique table ID for global tracking
  const tableId = useRef(`table-${Math.random().toString(36).substr(2, 9)}`).current;

  // Add lifecycle and editingKeys change logging
  useEffect(() => {
  }, [componentId, tableId]);

  // Log editingKeys changes
  useEffect(() => {
  }, [editingKeys, componentId]);

  // Register/unregister this table with the global edit state manager
  useEffect(() => {
    const editManager = EditStateManager.getInstance();
    const hasEditingState = editOnFocus ? editingKeys.size > 0 : editingKey !== '';
    
    if (hasEditingState) {
      // Register this table as actively editing
      editManager.registerEditingTable(tableId, {
        form,
        editingKeys: editOnFocus ? editingKeys : undefined,
        editingKey: editOnFocus ? undefined : editingKey,
        onExitEdit: () => {
          if (editOnFocus) {
            setEditingKeys(new Set());
            setFocusedField(null);
            setHasUnsavedChanges(false);
          } else {
            cancel();
            setHasUnsavedChanges(false);
          }
        }
      });
    } else {
      // Unregister this table if not editing
      editManager.unregisterEditingTable(tableId);
    }
    
    // Cleanup on unmount
    return () => {
      editManager.unregisterEditingTable(tableId);
    };
  }, [editOnFocus, editingKeys, editingKey, form, cancel, tableId]);

  // Parent orchestration approach - the parent component now handles edit-to-expansion coordination

  // Enhanced focus handling that preserves edit mode when tabbing within edit context
  useEffect(() => {
    const handleFocusOut = (event: FocusEvent) => {
      // Check if focus is moving to another element within the same edit context
      const relatedTarget = event.relatedTarget as Element;
      const currentTarget = event.target as Element;
      
      if (relatedTarget) {
        // Check if the new focus target is within any editing context
        const isMovingToEditContext = relatedTarget.closest && (
          relatedTarget.closest('.editing-row') ||
          relatedTarget.closest('.edit-inline-row') ||
          relatedTarget.closest('.ant-form-item') ||
          relatedTarget.closest('[data-editing="true"]') ||
          relatedTarget.closest('input') ||
          relatedTarget.closest('textarea')
        );
        
        // Check if current target is within an editing context
        const isFromEditContext = currentTarget.closest && (
          currentTarget.closest('.editing-row') ||
          currentTarget.closest('.edit-inline-row') ||
          currentTarget.closest('.ant-form-item') ||
          currentTarget.closest('[data-editing="true"]')
        );
        
        if (isFromEditContext && isMovingToEditContext) {
          return; // Don't exit edit mode when tabbing within edit context
        }
      }
      
      // Note: We still don't exit edit mode here, only the click outside handler does that
      // This is just for logging and potential future enhancements
    };

    document.addEventListener('focusout', handleFocusOut);
    
    return () => {
      document.removeEventListener('focusout', handleFocusOut);
    };
  }, []);

  // Auto-save on unmount if there are unsaved changes
  useEffect(() => {
    return () => {
      if (autoSaveOnUnmount && editingKey !== '' && editingRecordRef.current) {
        // Try to save the current edit
        form
          .validateFields()
          .then(values => {
            const updatedRecord = FormDataUtils.processFormValues(
              editingRecordRef.current!,
              values,
              columns
            );

            onSave(updatedRecord);
          })
          .catch(error => {
          });
      }
    };
  }, []); // Empty dependency array - this runs only on unmount

  const isEditing = (record: RecordType): boolean => {
    const key = record[rowKey]?.toString();
    
    if (editOnFocus) {
      // In editOnFocus mode, allow multiple rows to be editing
      return editingKeys.has(key);
    } else {
      // In traditional mode, only one row can be editing
      return key === editingKey.toString();
    }
  };

  // Handle cell click to focus specific field
  const handleCellClick = (record: RecordType, dataIndex: string) => {
    const key = record[rowKey]?.toString();
    
    // Check if editing is allowed for this record
    if (canEdit && !canEdit(record)) {
      return; // Exit early if editing is not allowed
    }
    
    if (editOnFocus) {
      // Set focused field for this specific cell
      setFocusedField(EditStateUtils.generateFocusFieldKey(key, dataIndex));
      
      // Add this row to editing keys if not already there
      setEditingKeys(prev => {
        const currentlyEditingKeys = Array.from(prev);
        const isCurrentlyEditing = prev.has(key);
        
        let newEditingKeys;
        if (isCurrentlyEditing) {
          // Same row - just update focus, don't change editing keys
          newEditingKeys = prev;
        } else {
          // Different row - collapse old rows and edit only this new row
          newEditingKeys = new Set([key]); // Only edit the new row, collapse all others
          
          // Clear unsaved changes flag when switching to a new row
          setHasUnsavedChanges(false);
          
          // CRITICAL FIX: When switching to a different row, we must refresh the form values
          // This ensures the edit fields show the correct values for the new row
            const formValues = FormDataUtils.recordToFormValues(record, columns);
          form.setFieldsValue(formValues);
          }
        
        // Call the custom onCellClick handler AFTER setting editing state
        if (onCellClick) {
          // Use setTimeout to ensure the editing state has been updated
          setTimeout(() => {
            onCellClick(record, dataIndex);
          }, 0);
        }
        
        return newEditingKeys;
      });
      
      // Clear the focused field after a short delay to allow focus to happen
      setTimeout(() => {
        setFocusedField(null);
      }, 100);
    } else {
      // Call the custom onCellClick handler immediately if not using editOnFocus
      if (onCellClick) {
        onCellClick(record, dataIndex);
      }
    }
  };

  const edit = (record: RecordType) => {
    const key = record[rowKey]?.toString();
    
    // Check if editing is allowed for this record
    if (canEdit && !canEdit(record)) {
      return; // Exit early if editing is not allowed
    }
    
    // Signal that edit mode transition is happening
    const editManager = EditStateManager.getInstance();
    editManager.setEditing();
    
    if (editOnFocus) {
      // Batch non-urgent state updates to reduce re-renders
      startTransition(() => {
        // In editOnFocus mode, set only this row as editing (clear all others)
        setEditingKeys(new Set([key]));
        
        // Clear unsaved changes flag when entering edit mode on a row
        setHasUnsavedChanges(false);
        
        // Auto-focus the first editable column when entering edit mode
        const firstEditableColumn = columns.find(col => col.editable);
        if (firstEditableColumn) {
          setFocusedField(EditStateUtils.generateFocusFieldKey(key, firstEditableColumn.dataIndex));
        }
      });
      
      // Form updates happen immediately to avoid input lag
      const formValues = FormDataUtils.recordToFormValues(record, columns);
      form.setFieldsValue(formValues);
    } else {
      // Traditional single-row editing mode
      // Store reference to the record being edited
      editingRecordRef.current = record;

      // Form updates happen immediately to avoid input lag
      const formValues = FormDataUtils.recordToFormValues(record, columns);
      form.setFieldsValue(formValues);
      
      // Batch other state updates
      startTransition(() => {
        setEditingKey(key);
        
        // Auto-focus the first editable column when entering edit mode
        const firstEditableColumn = columns.find(col => col.editable);
        if (firstEditableColumn) {
          setFocusedField(EditStateUtils.generateFocusFieldKey(key, firstEditableColumn.dataIndex));
        }
      });
    }
  };

  const save = async (record: RecordType) => {
    try {
      setSaving(true);

      const values = await form.validateFields();
      const updatedRecord = FormDataUtils.processFormValues(record, values, columns);
      await onSave(updatedRecord);
      setEditingKey('');
      editingRecordRef.current = null;
    } catch (error) {
    } finally {
      setSaving(false);
    }
  };

  // Enhanced columns with cell rendering logic
  const enhancedColumns = columns.map(col => {
    if (!col.editable) {
      return col;
    }

    return {
      ...col,
      onCell: (record: RecordType) => {
        const key = record[rowKey]?.toString();
        const shouldFocus = editOnFocus && focusedField === EditStateUtils.generateFocusFieldKey(key, col.dataIndex);
        
        return {
          record,
          dataIndex: col.dataIndex,
          title: col.title,
          inputType: col.inputType,
          editing: isEditing(record),
          form,
          rules: col.rules,
          options: col.options,
          inputProps: col.inputProps,
          editOnFocus,
          onEdit: () => edit(record),
          // onFieldChange: handleFieldChangeWithTracking, // Disabled for pure visual editing
          onCellClick: (dataIndex: string) => handleCellClick(record, dataIndex),
          shouldFocus, // Pass whether this specific field should be focused
          onTabCycle: handleTabCycling, // Pass tab cycling handler
        };
      },
    };
  });

  // Add action column for edit/save/cancel buttons if editable
  const actionColumn: EditableColumn | null = editable
    ? {
        title: 'Actions',
        dataIndex: 'operation',
        width: '150px',
        render: (_: any, record: RecordType) => {
          const editable = isEditing(record);
          const shouldShowDelete = showDeleteButton ? showDeleteButton(record) : true;
          const shouldShowChangeIndicator = showChangeIndicator ? showChangeIndicator(record) : false;

          return (
            <Space>
              {editable && showSaveButton && (
                <>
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
                </>
              )}
              {!editable && showEditButton && (
                <Tooltip title="Edit">
                  <Button
                    type="text"
                    icon={<EditOutlined />}
                    size="small"
                    disabled={!editOnFocus && editingKey !== ''}
                    onClick={() => edit(record)}
                  />
                </Tooltip>
              )}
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
                      disabled={!editOnFocus && editingKey !== ''}
                    />
                  </Popconfirm>
                </Tooltip>
              )}
              {shouldShowChangeIndicator && (
                <Tooltip title="Pending Changes">
                  <span style={{
                    display: 'inline-flex',
                    alignItems: 'center',
                    justifyContent: 'center',
                    width: '16px',
                    height: '16px',
                    backgroundColor: '#faad14',
                    borderRadius: '50%',
                    color: 'white',
                    fontSize: '10px',
                    fontWeight: 'bold',
                    marginLeft: '4px'
                  }}>
                    Δ
                  </span>
                </Tooltip>
              )}
            </Space>
          );
        },
      }
    : null;

  // Add action column if editable
  const mergedColumns = [...enhancedColumns, ...(actionColumn ? [actionColumn] : [])];

  // Action buttons for the table (like Add button)
  const renderTableActions = () => {
    if (!editable || !onAdd) return null;

    return (
      <div style={{ marginBottom: 16 }}>
        <Button
          onClick={() => {
            onAdd(defaultValues);
          }}
          type="primary"
          icon={<PlusOutlined />}
          disabled={editingKey !== ''}
        >
          {addButtonText}
        </Button>
      </div>
    );
  };

  // Custom row component that can render inline additional fields when editing
  const EditableRow = (props: any) => {
    const { children, className, ...otherProps } = props;
    
    // Extract record from row props - Ant Design passes record info through data-row-key
    const rowKeyValue = otherProps['data-row-key'];
    const record = data.find(item => item[rowKey]?.toString() === rowKeyValue?.toString());
    const isEditingRow = record ? isEditing(record) : false;
    
    // Split children into main cells
    const mainCells = React.Children.toArray(children);
    
    // Render main row - use SortableTableRow if drag is enabled, otherwise regular tr
    const MainRow = dragEnabled ? (
      <SortableTableRow 
        id={rowKeyValue}
        className={className} 
        {...otherProps} 
        data-editing={isEditingRow ? "true" : "false"}
      >
        {mainCells}
      </SortableTableRow>
    ) : (
      <tr className={className} {...otherProps} data-editing={isEditingRow ? "true" : "false"}>
        {mainCells}
      </tr>
    );
    
    return (
      <>
        {/* Main row */}
        {MainRow}
        {/* Additional fields row - only shown when editing */}
        {isEditingRow && editOnlyFields.length > 0 && (
          <tr className="edit-inline-row" data-editing="true">
            {/* Empty cell for Move buttons column */}
            <td style={{ 
              padding: '8px',
              border: 'none'
            }}></td>
            {/* Empty cell for Name column */}
            <td style={{ 
              padding: '8px',
              border: 'none'
            }}></td>
            {/* Additional fields spanning Slug, URL, URL Args columns */}
            <td colSpan={3} style={{ 
              padding: '8px 16px 12px 16px',
              border: 'none'
            }}>
              <div style={{ 
                display: 'grid', 
                gridTemplateColumns: 'repeat(auto-fit, minmax(150px, 1fr))', 
                gap: '12px',
                alignItems: 'end' 
              }}>
                {editOnlyFields.map((field, fieldIndex) => {
                  const currentValue = record ? (record[field.dataIndex] || '') : '';
                  const recordKey = record ? record[rowKey] : 'unknown';
                  const uniqueKey = `inline_${field.dataIndex}_${recordKey}`;
                  
                  return (
                    <Form.Item
                      key={`${uniqueKey}_${recordKey}`} // Force re-render when record changes
                      name={uniqueKey}
                      label={field.title}
                      style={{ margin: 0 }}
                      initialValue={currentValue}
                    >
                      <Input
                        key={`input_${uniqueKey}_${record ? record[rowKey] : 'unknown'}`} // Force input re-render when record changes
                        size="small"
                        placeholder={`Enter ${field.title.toLowerCase()}`}
                        defaultValue={currentValue as string} // Use defaultValue instead of controlled value
                        data-editing="true"
                        onFocus={(e) => {
                          // Select all text when focusing via tab or click
                          setTimeout(() => {
                            if (e.target.select) {
                              e.target.select();
                            }
                          }, 10);
                        }}
                        onBlur={(e) => {
                          const value = e.target.value;
                          if (value !== currentValue && onFieldChange && record) {
                            handleFieldChangeWithTracking(record, field.dataIndex, value, currentValue);
                          }
                        }}
                        onKeyDown={(e) => {
                          // Handle tab cycling within edit context
                          if (e.key === 'Tab') {
                            // Let browser handle natural tab navigation
                            return;
                          }
                          
                          // Prevent form submission on Enter, allow natural tab navigation
                          if (e.key === 'Enter') {
                            e.preventDefault();
                            // Move to next field using tab cycling logic
                            const fakeTabEvent = { ...e, key: 'Tab', shiftKey: false } as React.KeyboardEvent<HTMLInputElement>;
                            handleTabCycling(fakeTabEvent, e.currentTarget);
                          }
                        }}
                      />
                    </Form.Item>
                  );
                })}
              </div>
            </td>
            {/* Empty cell for Icon column */}
            <td style={{ 
              padding: '8px',
              border: 'none'
            }}></td>
            {/* Empty cell for Actions column */}
            <td style={{ 
              padding: '8px',
              border: 'none'
            }}></td>
          </tr>
        )}
      </>
    );
  };

  // Use our custom EditableCell component for table cells and custom row
  const components = {
    body: {
      cell: EditableCell,
      row: EditableRow,
    },
  };

  // Enhanced rowClassName that combines editing state with any provided rowClassName
  const enhancedRowClassName = (record: RecordType, index?: number) => {
    let className = '';
    
    // Add editing class if row is being edited
    if (isEditing(record)) {
      className += 'editing-row ';
      }
    
    // Add any custom rowClassName from props
    if (restProps.rowClassName) {
      if (typeof restProps.rowClassName === 'function') {
        const customClassName = restProps.rowClassName(record, index);
        if (customClassName) {
          className += customClassName + ' ';
        }
      } else {
        className += restProps.rowClassName + ' ';
      }
    }
    
    return className.trim();
  };

  // Render edit-only fields as an expanded row
  const renderEditOnlyFields = (record: RecordType) => {
    if (editOnlyFields.length === 0) return null;
    
    return (
      <div style={{ padding: '16px', backgroundColor: '#f9f9f9', borderTop: '1px dashed #d9d9d9' }}>
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(250px, 1fr))', gap: '16px' }}>
          {editOnlyFields.map(field => (
            <Form.Item
              key={field.dataIndex}
              name={field.dataIndex}
              label={field.title}
              rules={field.rules}
              style={{ margin: 0 }}
              initialValue={record[field.dataIndex]}
            >
              {field.inputType === 'text' ? (
                <Input
                  placeholder={`Enter ${field.title.toLowerCase()}`}
                  onBlur={(e) => {
                    const value = e.target.value;
                    onFieldChange && handleFieldChangeWithTracking(record, field.dataIndex, value, record[field.dataIndex]);
                  }}
                  onKeyDown={(e) => {
                    if (e.key === 'Tab') {
                      // Let browser handle natural tab navigation
                      return;
                    }
                    if (e.key === 'Enter') {
                      e.preventDefault();
                      const fakeTabEvent = { ...e, key: 'Tab', shiftKey: false } as React.KeyboardEvent<HTMLInputElement>;
                      handleTabCycling(fakeTabEvent, e.currentTarget);
                    }
                  }}
                />
              ) : field.inputType === 'textarea' ? (
                <Input.TextArea
                  placeholder={`Enter ${field.title.toLowerCase()}`}
                  autoSize={{ minRows: 2, maxRows: 4 }}
                  onBlur={(e) => {
                    const value = e.target.value;
                    onFieldChange && handleFieldChangeWithTracking(record, field.dataIndex, value, record[field.dataIndex]);
                  }}
                  onKeyDown={(e) => {
                    if (e.key === 'Tab') {
                      // Let browser handle natural tab navigation
                      return;
                    }
                  }}
                />
              ) : field.inputType === 'number' ? (
                <InputNumber
                  style={{ width: '100%' }}
                  placeholder={`Enter ${field.title.toLowerCase()}`}
                  onBlur={(value) => {
                    onFieldChange && handleFieldChangeWithTracking(record, field.dataIndex, value, record[field.dataIndex]);
                  }}
                  onKeyDown={(e) => {
                    if (e.key === 'Tab') {
                      // Let browser handle natural tab navigation
                      return;
                    }
                    if (e.key === 'Enter') {
                      e.preventDefault();
                      const fakeTabEvent = { ...e, key: 'Tab', shiftKey: false } as React.KeyboardEvent<HTMLInputElement>;
                      handleTabCycling(fakeTabEvent, e.currentTarget);
                    }
                  }}
                />
              ) : (
                <Input
                  placeholder={`Enter ${field.title.toLowerCase()}`}
                  onBlur={(e) => {
                    const value = e.target.value;
                    onFieldChange && handleFieldChangeWithTracking(record, field.dataIndex, value, record[field.dataIndex]);
                  }}
                  onKeyDown={(e) => {
                    if (e.key === 'Tab') {
                      // Let browser handle natural tab navigation
                      return;
                    }
                    if (e.key === 'Enter') {
                      e.preventDefault();
                      const fakeTabEvent = { ...e, key: 'Tab', shiftKey: false } as React.KeyboardEvent<HTMLInputElement>;
                      handleTabCycling(fakeTabEvent, e.currentTarget);
                    }
                  }}
                />
              )}
            </Form.Item>
          ))}
        </div>
      </div>
    );
  };

  // Don't use expandable for edit-only fields if there's already an expandable config
  // Instead, we'll render edit-only fields differently
  
  // Destructure rowClassName and scroll from restProps to avoid override  
  const { rowClassName: _, scroll: customScroll, ...otherProps } = restProps;

  return (
    <>
      {renderTableActions()}
      <div ref={tableRef}>
        <Form form={form} component="div">
          <Table
            components={components}
            bordered
            size="small"
            dataSource={data}
            columns={mergedColumns}
            rowKey={rowKey}
            scroll={customScroll === false ? undefined : (customScroll || { y: tableHeight })}
            pagination={false}
            rowClassName={enhancedRowClassName}
            {...otherProps}
        />
      </Form>
      </div>
    </>
  );
}

export default EditableTable;
