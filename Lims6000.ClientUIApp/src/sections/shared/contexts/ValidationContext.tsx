import React, { createContext, useContext, useState, useCallback, ReactNode } from 'react';

export interface ValidationError {
  field: string;
  message: string;
  tab?: string;
  rowKey?: string | number;
  rowIndex?: number;
  severity?: 'error' | 'warning';
}

export interface ValidationState {
  errors: ValidationError[];
  tabErrors: Record<string, number>;
}

interface ValidationContextValue {
  validationState: ValidationState;
  addError: (error: ValidationError) => void;
  addErrors: (errors: ValidationError[]) => void;
  removeError: (field: string, rowKey?: string | number) => void;
  clearErrors: (tab?: string) => void;
  clearAllErrors: () => void;
  getFieldError: (field: string, rowKey?: string | number) => ValidationError | undefined;
  getTabErrors: (tab: string) => ValidationError[];
  hasErrors: () => boolean;
}

const ValidationContext = createContext<ValidationContextValue | undefined>(undefined);

export const ValidationProvider: React.FC<{ children: ReactNode }> = ({ children }) => {
  const [validationState, setValidationState] = useState<ValidationState>({
    errors: [],
    tabErrors: {},
  });

  const updateTabErrors = useCallback((errors: ValidationError[]) => {
    const tabErrors: Record<string, number> = {};
    errors.forEach(error => {
      if (error.tab) {
        tabErrors[error.tab] = (tabErrors[error.tab] || 0) + 1;
      }
    });
    return tabErrors;
  }, []);

  const addError = useCallback((error: ValidationError) => {
    setValidationState(prev => {
      const newErrors = [...prev.errors.filter(e => 
        !(e.field === error.field && e.rowKey === error.rowKey)
      ), error];
      return {
        errors: newErrors,
        tabErrors: updateTabErrors(newErrors),
      };
    });
  }, [updateTabErrors]);

  const addErrors = useCallback((errors: ValidationError[]) => {
    setValidationState(prev => {
      const errorMap = new Map<string, ValidationError>();
      
      prev.errors.forEach(e => {
        const key = `${e.field}-${e.rowKey || 'none'}`;
        errorMap.set(key, e);
      });
      
      errors.forEach(e => {
        const key = `${e.field}-${e.rowKey || 'none'}`;
        errorMap.set(key, e);
      });
      
      const newErrors = Array.from(errorMap.values());
      return {
        errors: newErrors,
        tabErrors: updateTabErrors(newErrors),
      };
    });
  }, [updateTabErrors]);

  const removeError = useCallback((field: string, rowKey?: string | number) => {
    setValidationState(prev => {
      const newErrors = prev.errors.filter(e => 
        !(e.field === field && e.rowKey === rowKey)
      );
      return {
        errors: newErrors,
        tabErrors: updateTabErrors(newErrors),
      };
    });
  }, [updateTabErrors]);

  const clearErrors = useCallback((tab?: string) => {
    setValidationState(prev => {
      const newErrors = tab 
        ? prev.errors.filter(e => e.tab !== tab)
        : [];
      return {
        errors: newErrors,
        tabErrors: updateTabErrors(newErrors),
      };
    });
  }, [updateTabErrors]);

  const clearAllErrors = useCallback(() => {
    setValidationState({
      errors: [],
      tabErrors: {},
    });
  }, []);

  const getFieldError = useCallback((field: string, rowKey?: string | number) => {
    return validationState.errors.find(e => 
      e.field === field && e.rowKey === rowKey
    );
  }, [validationState.errors]);

  const getTabErrors = useCallback((tab: string) => {
    return validationState.errors.filter(e => e.tab === tab);
  }, [validationState.errors]);

  const hasErrors = useCallback(() => {
    return validationState.errors.length > 0;
  }, [validationState.errors]);

  const value: ValidationContextValue = {
    validationState,
    addError,
    addErrors,
    removeError,
    clearErrors,
    clearAllErrors,
    getFieldError,
    getTabErrors,
    hasErrors,
  };

  return (
    <ValidationContext.Provider value={value}>
      {children}
    </ValidationContext.Provider>
  );
};

export const useValidation = () => {
  const context = useContext(ValidationContext);
  if (!context) {
    throw new Error('useValidation must be used within a ValidationProvider');
  }
  return context;
};