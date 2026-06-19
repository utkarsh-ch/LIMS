import { useState, useEffect } from 'react';
import { SingleValueBatchObjectVm } from '../../../prepBatch/types';

interface BenchsheetState {
  batchObjects: SingleValueBatchObjectVm[];
  values: Record<number, any>;
  isLoading: boolean;
  hasChanges: boolean;
  errors: Record<number, string>;
}

interface UseBenchsheetOptions {
  batchId?: number;
  autoSave?: boolean;
  autoSaveDelay?: number;
}

/**
 * Main hook for managing benchsheet state and operations
 * Centralizes BatchObject management, value tracking, and persistence
 * Following the Preliminary Plan architecture for shared state management
 */
export const useBenchsheet = (options: UseBenchsheetOptions = {}) => {
  const { batchId, autoSave = false, autoSaveDelay = 2000 } = options;

  const [state, setState] = useState<BenchsheetState>({
    batchObjects: [],
    values: {},
    isLoading: false,
    hasChanges: false,
    errors: {}
  });

  // Initialize BatchObject values from their polymorphic properties
  const initializeBatchObjectValues = (batchObjects: SingleValueBatchObjectVm[]): Record<number, any> => {
    const values: Record<number, any> = {};
    
    batchObjects.forEach(bo => {
      if (!bo.batchObjectId) return;
      // Initialize based on BatchObject type - matches Blazor polymorphic initialization
      switch (bo.$type) {
        case 'TextBatchObjectVm':
          const textBo = bo as any; // TextBatchObjectVm
          values[bo.batchObjectId] = textBo.textValue || '';
          break;
        case 'DateTimeBatchObjectVm':
          const dateBo = bo as any; // DateTimeBatchObjectVm
          values[bo.batchObjectId] = dateBo.dateTimeValue || null;
          break;
        case 'DoubleBatchObjectVm':
          const doubleBo = bo as any; // DoubleBatchObjectVm
          values[bo.batchObjectId] = doubleBo.doubleValue || 0;
          break;
        case 'LabAssetBatchObjectVm':
        case 'UserBatchObjectVm':
        case 'SopEnumSelectionBatchObjectVm':
        case 'InstrumentBatchObjectVm':
        case 'InstrumentPeripheralBatchObjectVm':
          const selectorBo = bo as any; // IdSelectionBatchObjectVm
          values[bo.batchObjectId] = selectorBo.selectedId || null;
          break;
        case 'TableColumnTextObjectVm':
        case 'TableColumnIntObjectVm':
        case 'TableColumnDoubleObjectVm':
        case 'TableColumnDateTimeObjectVm':
        case 'TableColumnSelectionObjectVm':
          // Table column types can be handled individually if needed
          const tableColBo = bo as any;
          values[bo.batchObjectId] = tableColBo.value || null;
          break;
        default:
          values[bo.batchObjectId] = null;
      }
    });
    
    return values;
  };

  // Load BatchObjects for the current batch
  const loadBatchObjects = async (batchId: number) => {
    setState(prev => ({ ...prev, isLoading: true }));
    
    try {
      // TODO: Replace with actual API call
      // const response = await batchService.getBatchObjects(batchId);
      // const batchObjects = response.data;
      
      // Mock for development - remove when API is ready
      const batchObjects: SingleValueBatchObjectVm[] = [];
      
      const initialValues = initializeBatchObjectValues(batchObjects);
      
      setState(prev => ({
        ...prev,
        batchObjects,
        values: initialValues,
        isLoading: false,
        hasChanges: false,
        errors: {}
      }));
    } catch (error) {
      console.error('Failed to load batch objects:', error);
      setState(prev => ({ 
        ...prev, 
        isLoading: false,
        errors: { 0: 'Failed to load batch objects' }
      }));
    }
  };

  // Update a single BatchObject value
  const updateValue = (batchObjectId: number, value: any) => {
    setState(prev => ({
      ...prev,
      values: {
        ...prev.values,
        [batchObjectId]: value
      },
      hasChanges: true,
      errors: {
        ...prev.errors,
        [batchObjectId]: undefined // Clear error for this field
      }
    }));
  };

  // Update multiple BatchObject values at once
  const updateValues = (newValues: Record<number, any>) => {
    setState(prev => ({
      ...prev,
      values: {
        ...prev.values,
        ...newValues
      },
      hasChanges: true
    }));
  };

  // Validate all BatchObject values
  const validate = (): boolean => {
    const newErrors: Record<number, string> = {};
    
    state.batchObjects.forEach(bo => {
      if (!bo.batchObjectId) return;
      
      const value = state.values[bo.batchObjectId];
      
      // Required field validation
      if (bo.isRequired && (value === null || value === undefined || value === '')) {
        newErrors[bo.batchObjectId] = `${bo.displayName} is required`;
      }
      
      // Type-specific validation
      switch (bo.$type) {
        case 'DoubleBatchObjectVm':
          const doubleObj = bo as any;
          if (value !== null && value !== undefined) {
            if (doubleObj.minDoubleValue !== undefined && value < doubleObj.minDoubleValue) {
              newErrors[bo.batchObjectId] = `Value must be at least ${doubleObj.minDoubleValue}`;
            }
            if (doubleObj.maxDoubleValue !== undefined && value > doubleObj.maxDoubleValue) {
              newErrors[bo.batchObjectId] = `Value must not exceed ${doubleObj.maxDoubleValue}`;
            }
          }
          break;
      }
    });
    
    setState(prev => ({ ...prev, errors: newErrors }));
    return Object.keys(newErrors).length === 0;
  };

  // Save changes to the server
  const save = async (): Promise<boolean> => {
    if (!validate()) {
      return false;
    }
    
    setState(prev => ({ ...prev, isLoading: true }));
    
    try {
      // TODO: Replace with actual API call
      // await batchService.updateBatchObjects(batchId, state.values);
      
      setState(prev => ({
        ...prev,
        isLoading: false,
        hasChanges: false
      }));
      
      return true;
    } catch (error) {
      console.error('Failed to save batch objects:', error);
      setState(prev => ({ 
        ...prev, 
        isLoading: false,
        errors: { 0: 'Failed to save changes' }
      }));
      return false;
    }
  };

  // Reset to last saved state
  const reset = () => {
    if (batchId) {
      loadBatchObjects(batchId);
    }
  };

  // Auto-save functionality
  useEffect(() => {
    if (!autoSave || !state.hasChanges || state.isLoading) return;
    
    const timeoutId = setTimeout(() => {
      save();
    }, autoSaveDelay);
    
    return () => clearTimeout(timeoutId);
  }, [state.hasChanges, state.values, autoSave, autoSaveDelay]);

  // Load initial data when batchId changes
  useEffect(() => {
    if (batchId) {
      loadBatchObjects(batchId);
    }
  }, [batchId]);

  return {
    // State
    batchObjects: state.batchObjects,
    values: state.values,
    isLoading: state.isLoading,
    hasChanges: state.hasChanges,
    errors: state.errors,
    
    // Actions
    updateValue,
    updateValues,
    validate,
    save,
    reset,
    loadBatchObjects
  };
};