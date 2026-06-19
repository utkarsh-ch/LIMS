import { useCallback } from 'react';

import { FormInstance } from 'antd/lib/form';
import { message } from 'antd';

import { useValidation, ValidationError } from '../contexts/ValidationContext';

interface UseFormValidationOptions {
  form: FormInstance;
  tab?: string;
  onSuccess?: () => void;
  onError?: (errors: ValidationError[]) => void;
}

export const useFormValidation = ({
  form,
  tab,
  onSuccess,
  onError,
}: UseFormValidationOptions) => {
  const { addErrors, clearErrors } = useValidation();

  const validateAndSubmit = useCallback(async (
    submitFn: () => Promise<void> | void,
    options?: {
      clearOnSuccess?: boolean;
      showSuccessMessage?: string;
      showErrorMessage?: string;
    }
  ) => {
    try {
      await form.validateFields();
      
      const result = submitFn();
      if (result instanceof Promise) {
        await result;
      }
      
      if (options?.clearOnSuccess !== false && tab) {
        clearErrors(tab);
      }
      
      if (options?.showSuccessMessage) {
        message.success(options.showSuccessMessage);
      }
      
      onSuccess?.();
      return true;
    } catch (error: any) {
      const errors: ValidationError[] = [];
      
      if (error.errorFields) {
        error.errorFields.forEach((field: any) => {
          const fieldName = Array.isArray(field.name) ? field.name.join('.') : field.name;
          field.errors.forEach((errorMsg: string) => {
            errors.push({
              field: fieldName,
              message: errorMsg,
              tab,
              severity: 'error',
            });
          });
        });
      } else if (error.message) {
        errors.push({
          field: 'general',
          message: error.message,
          tab,
          severity: 'error',
        });
      }
      
      if (errors.length > 0) {
        addErrors(errors);
        
        if (options?.showErrorMessage !== false) {
          const errorMessage = options?.showErrorMessage || 
            `Validation failed. ${errors.length} issue${errors.length !== 1 ? 's' : ''} found.`;
          message.error(errorMessage);
        }
        
        onError?.(errors);
      }
      
      return false;
    }
  }, [form, tab, clearErrors, addErrors, onSuccess, onError]);

  const clearTabErrors = useCallback(() => {
    if (tab) {
      clearErrors(tab);
    }
  }, [tab, clearErrors]);

  const validateField = useCallback(async (fieldName: string | string[]) => {
    try {
      await form.validateFields([fieldName].flat());
      return true;
    } catch (error: any) {
      if (error.errorFields) {
        const errors: ValidationError[] = error.errorFields.map((field: any) => ({
          field: Array.isArray(field.name) ? field.name.join('.') : field.name,
          message: field.errors[0],
          tab,
          severity: 'error',
        }));
        
        addErrors(errors);
      }
      return false;
    }
  }, [form, tab, addErrors]);

  return {
    validateAndSubmit,
    clearTabErrors,
    validateField,
  };
};