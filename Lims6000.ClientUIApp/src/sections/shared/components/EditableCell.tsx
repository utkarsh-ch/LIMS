// src/features/shared/components/EditableCell.tsx
import React, { ReactNode, useState, useEffect, useRef } from 'react';

import { Form, Input, Select, DatePicker, InputNumber, Checkbox } from 'antd';
import { FormInstance } from 'antd/lib/form';
import dayjs from 'dayjs';

// Import event management system
import { MenuUpdateEventManager, EVENT_TYPES, FieldChangeEvent } from '../../../utils/MenuUpdateEventManager';

// Define the missing interfaces
interface InputProps {
  placeholder?: string;
  disabled?: boolean;
  autoSize?: boolean | { minRows: number; maxRows: number };
  [key: string]: any;
}

interface SelectProps {
  mode?: 'multiple' | 'tags';
  placeholder?: string;
  disabled?: boolean;
  showSearch?: boolean;
  style?: React.CSSProperties;
  [key: string]: any;
}

interface DatePickerProps {
  format?: string;
  disabled?: boolean;
  showTime?: boolean | object;
  style?: React.CSSProperties;
  [key: string]: any;
}

interface EditableCellProps {
  editing: boolean;
  dataIndex: string;
  title: string;
  inputType: 'text' | 'select' | 'date' | 'number' | 'textarea' | 'checkbox';
  record: any;
  index: number;
  children: ReactNode;
  form: FormInstance;
  rules?: any[];
  inputProps?: InputProps | SelectProps | DatePickerProps | any;
  options?: { value: string | number; label: string }[];
  editOnFocus?: boolean; // New prop for click-to-edit functionality
  onEdit?: () => void; // New prop to trigger edit mode
  onFieldChange?: (record: any, field: string, newValue: any, oldValue: any) => void; // Field-level change tracking
  onCellClick?: (dataIndex: string) => void; // New prop to handle cell click
  shouldFocus?: boolean; // New prop to indicate if this field should be focused
  onTabCycle?: (e: React.KeyboardEvent, currentElement: HTMLElement) => void; // Tab cycling handler
  [key: string]: any; // Allow for additional properties
}

/**
 * A cell component that can be switched between display mode and edit mode.
 * Used for in-place table editing.
 */
const EditableCell: React.FC<EditableCellProps> = props => {
  const {
    editing,
    dataIndex,
    title,
    inputType,
    record,
    index,
    children,
    form,
    rules,
    inputProps = {},
    options,
    editOnFocus = false,
    onEdit,
    onFieldChange,
    onCellClick,
    shouldFocus = false,
    onTabCycle,
    ...restProps
  } = props;

  const [initialValue, setInitialValue] = useState<any>(null);
  const inputRef = useRef<any>(null);

  useEffect(() => {
    if (editing && record && record[dataIndex] !== undefined) {
      let value = record[dataIndex];

      // Safely convert date strings to dayjs for DatePicker
      if (inputType === 'date' && value) {
        if (typeof value === 'string') {
          try {
            // Use a safer way to convert to dayjs
            value = dayjs(value);

            // Verify it's a valid date
            if (!value.isValid()) {
                value = dayjs(); // Fallback to current date if invalid
            }
          } catch (err) {
            value = dayjs(); // Fallback to current date on error
          }
        } else if (!dayjs.isDayjs(value)) {
          // If it's not a string or dayjs object, use current date
          value = dayjs();
        }
      }

      // Normalize the initial value (ensure consistent null/undefined/empty handling)
      const normalizedInitialValue = (value === null || value === undefined || value === '') ? null : value;

      // Only update form values when entering edit mode or switching records
      // Don't update if we're already editing and the current form value is different
      const currentFormValue = form.getFieldValue(dataIndex);
      const shouldUpdateForm = initialValue === null ||
                              (currentFormValue === initialValue) ||
                              (currentFormValue === undefined && initialValue !== normalizedInitialValue);

      // Update initial value for comparison in change detection
      setInitialValue(normalizedInitialValue);

      // Only update form field if not actively editing or switching between records
      if (shouldUpdateForm) {
        form.setFieldsValue({ [dataIndex]: normalizedInitialValue });
      }

    } else if (editing && record && record[dataIndex] === undefined) {
      // Handle case where field doesn't exist on record
      const normalizedInitialValue = null;
      const currentFormValue = form.getFieldValue(dataIndex);

      setInitialValue(normalizedInitialValue);

      // Only update form if the field is empty or matches the previous initial value
      if (currentFormValue === initialValue || currentFormValue === undefined) {
        form.setFieldsValue({ [dataIndex]: normalizedInitialValue });
      }
    }
  }, [editing, record, dataIndex, form, inputType]);

  // Focus the input when entering edit mode and this field was specifically clicked
  useEffect(() => {
    if (editing && shouldFocus && inputRef.current) {
      // Use setTimeout to ensure the input is rendered before focusing
      setTimeout(() => {
        if (inputRef.current) {
          let inputElement = null;
          
          // Get the actual DOM input element
          if (inputRef.current.input) {
            // For Input components wrapped in other components (Input, InputNumber, etc.)
            inputElement = inputRef.current.input;
          } else if (inputRef.current.focus) {
            // For direct input elements
            inputElement = inputRef.current;
          }
          
          if (inputElement) {
            inputElement.focus();
            
            // Select all text for text-based inputs
            if (inputType === 'text' || inputType === 'textarea' || inputType === 'number') {
              // Use setTimeout to ensure focus completes before selecting
              setTimeout(() => {
                if (inputElement.select) {
                  inputElement.select();
                } else if (inputElement.setSelectionRange) {
                  // Alternative method for inputs that don't support .select()
                  const length = inputElement.value?.length || 0;
                  inputElement.setSelectionRange(0, length);
                }
              }, 10);
            }
          }
        }
      }, 50); // Slightly longer delay to ensure proper rendering
    }
  }, [editing, shouldFocus, inputType]);

  // Emit field change event for decoupled listeners
  const emitFieldChangeEvent = (value: any, isFromBlur: boolean = false) => {

    // Normalize values for comparison (treat null, undefined, and empty string as equivalent)
    const normalizeValue = (val: any) => {
      if (val === null || val === undefined || val === '') {
        return null;
      }
      return val;
    };

    const normalizedValue = normalizeValue(value);
    const normalizedInitialValue = normalizeValue(initialValue);

    // Only emit if values actually changed
    if (normalizedValue !== normalizedInitialValue && record) {
      const eventData: FieldChangeEvent = {
        recordId: record.navMenuItemId || record.id || 0,
        field: dataIndex,
        newValue: normalizedValue,
        oldValue: normalizedInitialValue,
        timestamp: Date.now(),
        source: 'EditableCell'
      };

      const eventManager = MenuUpdateEventManager.getInstance();
      eventManager.emit(EVENT_TYPES.FIELD_CHANGED, eventData);
    } else {
    }
  };

  // Handle field change tracking on blur with forensic tracking
  const handleFieldChange = (value: any, isFromBlur: boolean = false) => {
    // Skip all processing if no external onFieldChange handler provided
    if (!onFieldChange) {
      // Even if no onFieldChange handler, emit event for decoupled listeners
      emitFieldChangeEvent(value, isFromBlur);
      return;
    }

    const timestamp = Date.now();
    const eventId = `FIELD_CHANGE_${timestamp}_${Math.random().toString(36).substr(2, 9)}`;


    // Normalize values for comparison (treat null, undefined, and empty string as equivalent)
    const normalizeValue = (val: any) => {
      if (val === null || val === undefined || val === '') {
        return null;
      }
      return val;
    };

    const normalizedValue = normalizeValue(value);
    const normalizedInitialValue = normalizeValue(initialValue);


    if (onFieldChange && record) {
      // Only trigger change if normalized values actually changed
      if (normalizedValue !== normalizedInitialValue) {
        // Emit event for decoupled listeners
        emitFieldChangeEvent(value, isFromBlur);

        if (isFromBlur) {

          // Check if the relatedTarget is another input within editing context (tab navigation)
          const isTabNavigation = document.activeElement &&
            (document.activeElement.tagName === 'INPUT' ||
             document.activeElement.tagName === 'TEXTAREA' ||
             document.activeElement.tagName === 'SELECT') &&
            (document.activeElement.closest('.editing-row') ||
             document.activeElement.closest('.edit-inline-row'));

          if (isTabNavigation) {
            return; // Don't trigger field change during tab navigation
          }


          // For blur events, delay the field change to allow tab navigation to complete
          setTimeout(() => {
            onFieldChange(record, dataIndex, normalizedValue, normalizedInitialValue);

            // Monitor focus after field change
            setTimeout(() => {
            }, 50);
          }, 200);
        } else {
          // For other events (like explicit saves), trigger immediately
          onFieldChange(record, dataIndex, normalizedValue, normalizedInitialValue);
        }
      } else {
      }
    } else {
    }

  };

  let inputNode: ReactNode;

  switch (inputType) {
    case 'select':
      // Handle select inputs, supporting both standard select and search functionality
      inputNode = (
        <Select
          ref={inputRef}
          {...inputProps}
          style={{ width: '100%' }}
          showSearch={inputProps.showSearch !== false}
          data-editing="true"
          onBlur={(e) => {
            // Always get current value and emit events for decoupled listeners
            const currentValue = form.getFieldValue(dataIndex);

            // Emit event for decoupled listeners even without onFieldChange
            if (!onFieldChange) {
              emitFieldChangeEvent(currentValue, true);
              inputProps.onBlur?.(e);
              return;
            }

            const blurTimestamp = Date.now();
            const blurEventId = `BLUR_${blurTimestamp}_${Math.random().toString(36).substr(2, 9)}`;


            const value = form.getFieldValue(dataIndex);

            handleFieldChange(value, true);
            inputProps.onBlur?.(e);

          }}
          onKeyDown={(e) => {
            // Handle tab cycling within edit context
            if (e.key === 'Tab' && onTabCycle) {
              onTabCycle(e, e.currentTarget);
              return;
            }
            
            if (e.key === 'Enter') {
              e.preventDefault(); // Prevent form submission
              // Move to next field using tab cycling logic
              if (onTabCycle) {
                const fakeTabEvent = { ...e, key: 'Tab', shiftKey: false } as React.KeyboardEvent<HTMLSelectElement>;
                onTabCycle(fakeTabEvent, e.currentTarget);
              }
            }
          }}
        >
          {options?.map(option => (
            <Select.Option key={option.value} value={option.value}>
              {option.label}
            </Select.Option>
          ))}
        </Select>
      );
      break;
    case 'date':
      inputNode = (
        <DatePicker 
          ref={inputRef}
          {...inputProps} 
          style={{ width: '100%' }}
          data-editing="true"
          onBlur={(e) => {
            // Always get current value and emit events for decoupled listeners
            const currentValue = form.getFieldValue(dataIndex);

            // Emit event for decoupled listeners even without onFieldChange
            if (!onFieldChange) {
              emitFieldChangeEvent(currentValue, true);
              inputProps.onBlur?.(e);
              return;
            }

            const blurTimestamp = Date.now();
            const blurEventId = `BLUR_${blurTimestamp}_${Math.random().toString(36).substr(2, 9)}`;


            const value = form.getFieldValue(dataIndex);

            handleFieldChange(value, true);
            inputProps.onBlur?.(e);

          }}
          onKeyDown={(e) => {
            // Handle tab cycling within edit context
            if (e.key === 'Tab' && onTabCycle) {
              onTabCycle(e, e.currentTarget);
              return;
            }
            
            if (e.key === 'Enter') {
              e.preventDefault(); // Prevent form submission
              // Move to next field using tab cycling logic
              if (onTabCycle) {
                const fakeTabEvent = { ...e, key: 'Tab', shiftKey: false } as React.KeyboardEvent<HTMLInputElement>;
                onTabCycle(fakeTabEvent, e.currentTarget);
              }
            }
          }}
        />
      );
      break;
    case 'number':
      inputNode = (
        <InputNumber 
          ref={inputRef}
          style={{ width: '100%' }} 
          min={0} 
          {...inputProps}
          data-editing="true"
          onFocus={(e) => {
            // Select all text when focusing via tab or click
            setTimeout(() => {
              if (e.target.select) {
                e.target.select();
              }
            }, 10);
            inputProps.onFocus?.(e);
          }}
          onBlur={(e) => {
            // Always get current value and emit events for decoupled listeners
            const currentValue = form.getFieldValue(dataIndex);

            // Emit event for decoupled listeners even without onFieldChange
            if (!onFieldChange) {
              emitFieldChangeEvent(currentValue, true);
              inputProps.onBlur?.(e);
              return;
            }

            const blurTimestamp = Date.now();
            const blurEventId = `BLUR_${blurTimestamp}_${Math.random().toString(36).substr(2, 9)}`;


            const value = form.getFieldValue(dataIndex);

            handleFieldChange(value, true);
            inputProps.onBlur?.(e);

          }}
          onKeyDown={(e) => {
            // Handle tab cycling within edit context
            if (e.key === 'Tab' && onTabCycle) {
              onTabCycle(e, e.currentTarget);
              return;
            }
            
            if (e.key === 'Enter') {
              e.preventDefault(); // Prevent form submission
              // Move to next field using tab cycling logic
              if (onTabCycle) {
                const fakeTabEvent = { ...e, key: 'Tab', shiftKey: false } as React.KeyboardEvent<HTMLInputElement>;
                onTabCycle(fakeTabEvent, e.currentTarget);
              }
            }
          }}
        />
      );
      break;
    case 'textarea':
      inputNode = (
        <Input.TextArea 
          ref={inputRef}
          {...inputProps} 
          autoSize={{ minRows: 2, maxRows: 6 }}
          data-editing="true"
          onFocus={(e) => {
            // Select all text when focusing via tab or click
            setTimeout(() => {
              if (e.target.select) {
                e.target.select();
              }
            }, 10);
            inputProps.onFocus?.(e);
          }}
          onBlur={(e) => {
            // Always get current value and emit events for decoupled listeners
            const currentValue = form.getFieldValue(dataIndex);

            // Emit event for decoupled listeners even without onFieldChange
            if (!onFieldChange) {
              emitFieldChangeEvent(currentValue, true);
              inputProps.onBlur?.(e);
              return;
            }

            const blurTimestamp = Date.now();
            const blurEventId = `BLUR_${blurTimestamp}_${Math.random().toString(36).substr(2, 9)}`;


            const value = form.getFieldValue(dataIndex);

            handleFieldChange(value, true);
            inputProps.onBlur?.(e);

          }}
          onKeyDown={(e) => {
            // Handle tab cycling within edit context
            if (e.key === 'Tab' && onTabCycle) {
              onTabCycle(e, e.currentTarget);
              return;
            }
            
            // Handle Enter differently for textarea - Shift+Enter adds new line, Enter moves to next field
            if (e.key === 'Enter' && !e.shiftKey) {
              e.preventDefault();
              if (onTabCycle) {
                const fakeTabEvent = { ...e, key: 'Tab', shiftKey: false } as React.KeyboardEvent<HTMLTextAreaElement>;
                onTabCycle(fakeTabEvent, e.currentTarget);
              }
            }
          }}
        />
      );
      break;
    case 'checkbox':
      inputNode = (
        <Checkbox 
          ref={inputRef}
          {...inputProps}
          data-editing="true"
          onBlur={(e) => {
            // Always get current value and emit events for decoupled listeners
            const currentValue = form.getFieldValue(dataIndex);

            // Emit event for decoupled listeners even without onFieldChange
            if (!onFieldChange) {
              emitFieldChangeEvent(currentValue, true);
              inputProps.onBlur?.(e);
              return;
            }

            const blurTimestamp = Date.now();
            const blurEventId = `BLUR_${blurTimestamp}_${Math.random().toString(36).substr(2, 9)}`;


            const value = form.getFieldValue(dataIndex);

            handleFieldChange(value, true);
            inputProps.onBlur?.(e);

          }}
          onKeyDown={(e) => {
            // Handle tab cycling within edit context
            if (e.key === 'Tab' && onTabCycle) {
              onTabCycle(e, e.currentTarget);
              return;
            }
            
            if (e.key === 'Enter') {
              e.preventDefault(); // Prevent form submission
              // Move to next field using tab cycling logic
              if (onTabCycle) {
                const fakeTabEvent = { ...e, key: 'Tab', shiftKey: false } as React.KeyboardEvent<HTMLInputElement>;
                onTabCycle(fakeTabEvent, e.currentTarget);
              }
            }
          }}
        />
      );
      break;
    default:
      inputNode = (
        <Input
          ref={inputRef}
          {...inputProps}
          data-editing="true"
          onFocus={(e) => {
            // Select all text when focusing via tab or click
            setTimeout(() => {
              if (e.target.select) {
                e.target.select();
              }
            }, 10);
            inputProps.onFocus?.(e);
          }}
          onBlur={(e) => {
            // Always get current value and emit events for decoupled listeners
            const currentValue = form.getFieldValue(dataIndex);

            // Emit event for decoupled listeners even without onFieldChange
            if (!onFieldChange) {
              emitFieldChangeEvent(currentValue, true);
              inputProps.onBlur?.(e);
              return;
            }

            const blurTimestamp = Date.now();
            const blurEventId = `BLUR_${blurTimestamp}_${Math.random().toString(36).substr(2, 9)}`;


            const value = form.getFieldValue(dataIndex);

            handleFieldChange(value, true);
            inputProps.onBlur?.(e);

          }}
          onKeyDown={(e) => {
            // Handle tab cycling within edit context
            if (e.key === 'Tab' && onTabCycle) {
              onTabCycle(e, e.currentTarget);
              return;
            }
            
            if (e.key === 'Enter') {
              e.preventDefault(); // Prevent form submission
              // Move to next field using tab cycling logic
              if (onTabCycle) {
                const fakeTabEvent = { ...e, key: 'Tab', shiftKey: false } as React.KeyboardEvent<HTMLInputElement>;
                onTabCycle(fakeTabEvent, e.currentTarget);
              }
            }
          }}
        />
      );
  }

  return (
    <td {...restProps}>
      {editing ? (
        <Form.Item 
          name={dataIndex} 
          style={{ margin: 0 }} 
          rules={rules} 
          initialValue={initialValue}
          valuePropName={inputType === 'checkbox' ? 'checked' : 'value'}
          data-editing="true"
        >
          {inputNode}
        </Form.Item>
      ) : (
        <div
          onClick={editOnFocus && onCellClick ? () => {
            onCellClick(dataIndex);
          } : undefined}
          style={editOnFocus ? { cursor: 'pointer', minHeight: '22px', padding: '4px 0' } : undefined}
        >
          {children}
        </div>
      )}
    </td>
  );
};

export default EditableCell;
