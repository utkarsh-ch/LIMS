import { useState, useCallback, useMemo } from 'react';
import { SingleValueBatchObjectVm } from '../../../prepBatch/types';

// Validation rule type
type ValidationRule = (value: any, batchObject: SingleValueBatchObjectVm) => string | null;

// Validation rules by BatchObject type
const validators: Record<string, ValidationRule> = {
  'TextBatchObjectVm': (value, batchObject) => {
    if (batchObject.required && (!value || value.toString().trim() === '')) {
      return `${batchObject.displayName} is required`;
    }
    if (value && value.toString().length < 2) {
      return `${batchObject.displayName} must be at least 2 characters`;
    }
    return null;
  },
  
  'LabAssetBatchObjectVm': (value, batchObject) => {
    if (batchObject.required && (value === null || value === undefined || value === '')) {
      return `${batchObject.displayName} is required`;
    }
    return null;
  },
  
  'DateTimeBatchObjectVm': (value, batchObject) => {
    if (batchObject.required && (value === null || value === undefined || value === '')) {
      return `${batchObject.displayName} is required`;
    }
    if (value && new Date(value) > new Date()) {
      return `${batchObject.displayName} cannot be in the future`;
    }
    return null;
  },
  
  'DoubleBatchObjectVm': (value, batchObject: any) => {
    if (batchObject.required && (value === null || value === undefined || value === '')) {
      return `${batchObject.displayName} is required`;
    }
    const numValue = Number(value);
    if (value !== null && value !== undefined && value !== '' && isNaN(numValue)) {
      return `${batchObject.displayName} must be a valid number`;
    }
    if (!isNaN(numValue) && batchObject.minDoubleValue !== undefined && numValue < batchObject.minDoubleValue) {
      return `${batchObject.displayName} must be at least ${batchObject.minDoubleValue}`;
    }
    if (!isNaN(numValue) && batchObject.maxDoubleValue !== undefined && numValue > batchObject.maxDoubleValue) {
      return `${batchObject.displayName} must be at most ${batchObject.maxDoubleValue}`;
    }
    // Precision validation - check number of decimal places
    if (!isNaN(numValue) && batchObject.precision !== undefined && value !== null && value !== undefined && value !== '') {
      const valueStr = value.toString();
      const decimalIndex = valueStr.indexOf('.');
      if (decimalIndex !== -1) {
        const decimalPlaces = valueStr.length - decimalIndex - 1;
        if (decimalPlaces > batchObject.precision) {
          return `${batchObject.displayName} must have at most ${batchObject.precision} decimal places`;
        }
      }
    }
    return null;
  },

  'UserBatchObjectVm': (value, batchObject) => {
    if (batchObject.required && (value === null || value === undefined || value === '')) {
      return `${batchObject.displayName} is required`;
    }
    return null;
  },

  'SopEnumSelectionBatchObjectVm': (value, batchObject) => {
    if (batchObject.required && (value === null || value === undefined || value === '')) {
      return `${batchObject.displayName} is required`;
    }
    return null;
  },

  'InstrumentBatchObjectVm': (value, batchObject) => {
    if (batchObject.required && (value === null || value === undefined || value === '')) {
      return `${batchObject.displayName} is required`;
    }
    return null;
  },

  'InstrumentPeripheralBatchObjectVm': (value, batchObject) => {
    if (batchObject.required && (value === null || value === undefined || value === '')) {
      return `${batchObject.displayName} is required`;
    }
    return null;
  }
};

// Validation hook following the preliminary documentation pattern
export const useValidation = (batchObjects: SingleValueBatchObjectVm[] = [], values: Record<number, any> = {}) => {
  const [errors, setErrors] = useState<Map<number, string>>(new Map());

  // Convert values to Map format for compatibility
  const valuesMap = useMemo(() => {
    const map = new Map<number, any>();
    Object.entries(values).forEach(([key, value]) => {
      map.set(Number(key), value);
    });
    return map;
  }, [values]);

  const validate = useCallback(() => {
    const newErrors = new Map<number, string>();
    
    batchObjects.forEach(bo => {
      if (!bo.batchObjectId) return;
      
      const value = valuesMap.get(bo.batchObjectId);
      const validator = validators[bo.$type];
      
      if (validator) {
        const error = validator(value, bo);
        if (error) {
          newErrors.set(bo.batchObjectId, error);
        }
      }
    });
    
    setErrors(newErrors);
    return newErrors.size === 0;
  }, [batchObjects, valuesMap]);

  // Validate a specific batch object
  const validateField = useCallback((batchObjectId: number, currentValue?: any) => {
    const batchObject = batchObjects.find(bo => bo.batchObjectId === batchObjectId);
    if (!batchObject) return true;

    // Use provided value or look it up from current valuesMap
    const value = currentValue !== undefined ? currentValue : valuesMap.get(batchObjectId);
    const validator = validators[batchObject.$type];
    
    if (validator) {
      const error = validator(value, batchObject);
      setErrors(prev => {
        const next = new Map(prev);
        if (error) {
          next.set(batchObjectId, error);
        } else {
          next.delete(batchObjectId);
        }
        return next;
      });
      return !error;
    }
    
    return true;
  }, [batchObjects, valuesMap]);

  // Get error for specific field
  const getFieldError = useCallback((batchObjectId: number): string | undefined => {
    return errors.get(batchObjectId);
  }, [errors]);

  // Check if field has error
  const hasFieldError = useCallback((batchObjectId: number): boolean => {
    return errors.has(batchObjectId);
  }, [errors]);

  // Get all errors as array for display
  const getAllErrors = useCallback((): { field: string; message: string }[] => {
    const errorList: { field: string; message: string }[] = [];
    
    errors.forEach((message, batchObjectId) => {
      const batchObject = batchObjects.find(bo => bo.batchObjectId === batchObjectId);
      if (batchObject) {
        errorList.push({
          field: batchObject.displayName,
          message
        });
      }
    });
    
    return errorList;
  }, [errors, batchObjects]);

  // Clear all errors
  const clearErrors = useCallback(() => {
    setErrors(new Map());
  }, []);

  // Clear error for specific field
  const clearFieldError = useCallback((batchObjectId: number) => {
    setErrors(prev => {
      const next = new Map(prev);
      next.delete(batchObjectId);
      return next;
    });
  }, []);

  return {
    errors: errors,
    validate,
    validateField,
    getFieldError,
    hasFieldError,
    getAllErrors,
    clearErrors,
    clearFieldError,
    isValid: errors.size === 0,
    errorCount: errors.size
  };
};