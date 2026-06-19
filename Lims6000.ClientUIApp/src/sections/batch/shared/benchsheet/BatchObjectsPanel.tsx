import React, { useState, useCallback } from 'react';
import { Card, Divider, Alert } from 'antd';
import { BatchObjectGrid } from './BatchObjectsPanel/BatchObjectGrid';
import { BatchObjectRenderer } from './BatchObjectsPanel/BatchObjectRenderer';
import { useBatchObjects } from './hooks/useBatchObjects';
import { useValidation } from './hooks/useValidation';
import { SingleValueBatchObjectVm } from '../../prepBatch/types';

interface BatchObjectsPanelProps {
  batchObjects: SingleValueBatchObjectVm[];
  batchId: number;
  disabled?: boolean;
  values?: Record<number, any>;
  onChange?: (batchObjectId: number, value: any) => void;
  benchSheetVm?: any; // To access batch info like SOP, status, etc.
  showValidation?: boolean; // Control whether validation is displayed
  onValidationChange?: (isValid: boolean, errors: { field: string; message: string }[]) => void;
}

/**
 * Panel component for rendering BatchObjects in organized sections
 * Following the Preliminary Plan architecture with dynamic categorization
 */
export const  BatchObjectsPanel: React.FC<BatchObjectsPanelProps> = ({
  batchObjects,
  batchId,
  disabled = false,
  values: externalValues,
  onChange: externalOnChange,
  benchSheetVm,
  showValidation = true,
  onValidationChange
}) => {
  const [internalValues, setInternalValues] = useState<Record<number, any>>({});
  const [touchedFields, setTouchedFields] = useState<Set<number>>(new Set());
  
  const { groupedBatchObjects, sections } = useBatchObjects(batchObjects);

  // Use external values/onChange if provided, otherwise use internal state
  const values = externalValues || internalValues;
  
  // Initialize validation
  const { 
    validate,
    validateField,
    getFieldError,
    hasFieldError,
    getAllErrors,
    isValid 
  } = useValidation(batchObjects, values);

  const handleValueChange = useCallback((batchObjectId: number, value: any) => {
    // Mark field as touched
    setTouchedFields(prev => new Set(prev).add(batchObjectId));
    
    if (externalOnChange) {
      externalOnChange(batchObjectId, value);
    } else {
      setInternalValues(prev => ({
        ...prev,
        [batchObjectId]: value
      }));
    }
    
    // Validate field after value change if validation is enabled
    if (showValidation) {
      // Immediate validation since we're passing the value directly
      setTimeout(() => {
        // Pass the current value directly to avoid stale state issues
        validateField(batchObjectId, value);
        if (onValidationChange) {
          // Recalculate validation state fresh instead of using captured values
          const currentErrors = getAllErrors();
          const currentIsValid = currentErrors.length === 0;
          onValidationChange(currentIsValid, currentErrors);
        }
      }, 0); // Minimal timeout just to allow React to process state updates
    }
  }, [externalOnChange, showValidation, validateField, onValidationChange, getAllErrors]);

  if (!batchObjects || batchObjects.length == 0) {
    return (
      <Card title="Batch Information" style={{ marginBottom: '16px' }}>
        <div style={{ 
          padding: '16px',
          textAlign: 'center',
          color: '#999',
          fontSize: '14px'
        }}>
          No batch objects available
        </div>
      </Card>
    );
  }

  return (
    <div className="batch-objects-panel" style={{ 
      backgroundColor: 'white',
      padding: '24px',
      borderRadius: '8px',
      border: '1px solid #f0f0f0',
      marginBottom: '24px'
    }}>
      {/* SOP and Status Section */}
      <div style={{ 
        marginBottom: '24px',
        backgroundColor: '#f5f5f5',
        padding: '12px 16px',
        borderRadius: '6px',
        border: '1px solid #e8e8e8'
      }}>
        <div style={{
          display: 'grid',
          gridTemplateColumns: 'repeat(2, 1fr)',
          gap: '8px 24px',
          fontSize: '13px',
          color: '#595959',
          lineHeight: '1.6'
        }}>
          <div>
            <strong style={{ color: '#262626' }}>SOP:</strong>{' '}
            {benchSheetVm?.fullName || `${benchSheetVm?.sop || 'SOP'}-v${benchSheetVm?.version || '1.0'}`}
          </div>
          <div>
            <strong style={{ color: '#262626' }}>Status:</strong>{' '}
            <span style={{ color: '#fa8c16' }}>
              {benchSheetVm?.prepBatchStateDescription || benchSheetVm?.status || 'Open'}
            </span>
          </div>
          <div>
            <strong style={{ color: '#262626' }}>Created:</strong>{' '}
            {(() => {
              // Use batch creation date from benchSheetVm
              const batchCreatedDate = benchSheetVm?.createdOn || benchSheetVm?.batchCreatedOn || benchSheetVm?.createdDate;
              if (batchCreatedDate) {
                try {
                  const date = new Date(batchCreatedDate);
                  return date.toLocaleDateString('en-US') + ' ' + 
                         date.toLocaleTimeString('en-US', {hour: 'numeric', minute:'2-digit', hour12: true});
                } catch (e) {
                  return batchCreatedDate;
                }
              }
              return 'Not available';
            })()}
          </div>
          <div>
            <strong style={{ color: '#262626' }}>Samples:</strong>{' '}
            {benchSheetVm?.prepBatchSamples?.length || benchSheetVm?.sampleCount || benchSheetVm?.samplesCount || '0'} (incl. QCs)
          </div>
        </div>
      </div>

      {/* Validation Error Summary - Only show after user interaction */}

      {/* Dynamic Sections */}
      {sections.map((sectionName, index) => {
        const sectionObjects = groupedBatchObjects[sectionName] || [];
        if (sectionObjects.length === 0) return null;

        // Get section display name and layout - fully dynamic
        const getSectionConfig = (name: string) => {
          const lower = name.toLowerCase();
          // Only adjust layout based on content type, use actual section name as title
          let columns = 2; // default
          
          // Header/info/equipment/reagent sections get more columns to fit more fields
          if (lower.includes('header') || lower.includes('basic') || lower.includes('equipment') || lower.includes('reagent')) {
            columns = 4;
          }
          
          return { title: name, columns }; // Use actual section name as title
        };

        const config = getSectionConfig(sectionName);
        const isReagentSection = config.columns === 1;

        return (
          <div key={sectionName}>
            {index > 0 && <Divider style={{ margin: '24px 0', borderColor: '#f0f0f0' }} />}
            
            <div style={{ marginBottom: '24px' }}>
              <h3 style={{ 
                fontSize: '14px', 
                fontWeight: '600', 
                color: '#000000d9', 
                marginBottom: '16px',
                fontFamily: '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif'
              }}>
                {config.title}
              </h3>
              
              <div style={isReagentSection ? {
                display: 'flex',
                flexDirection: 'column',
                gap: '16px'
              } : {
                display: 'grid',
                gridTemplateColumns: `repeat(${config.columns}, 1fr)`,
                gap: '16px 24px',
                alignItems: 'start'
              }}>
                {sectionObjects.map((batchObject) => {
              if (!batchObject.batchObjectId) return null;
              
              const fieldError = showValidation && touchedFields.has(batchObject.batchObjectId) ? getFieldError(batchObject.batchObjectId) : undefined;
              const hasError = showValidation && touchedFields.has(batchObject.batchObjectId) && hasFieldError(batchObject.batchObjectId);
              
              return (
                <div key={batchObject.batchObjectId} style={{
                  display: 'flex',
                  flexDirection: 'column',
                  gap: '6px'
                }}>
                  <label style={{
                    fontSize: '13px',
                    fontWeight: '400',
                    color: hasError ? '#ff4d4f' : '#000000a6',
                    lineHeight: '1.4'
                  }}>
                    {batchObject.displayName}
                    {batchObject.required && (
                      <span style={{ color: '#ff4d4f', marginLeft: '2px' }}>*</span>
                    )}
                  </label>
                  
                  <BatchObjectRenderer
                    batchObject={batchObject}
                    value={values[batchObject.batchObjectId]}
                    onChange={(value) => handleValueChange(batchObject.batchObjectId, value)}
                    disabled={disabled || batchObject.readOnly}
                    hasError={hasError}
                  />
                  
                  {fieldError && (
                    <div style={{
                      fontSize: '12px',
                      color: '#ff4d4f',
                      lineHeight: '1.4',
                      marginTop: '2px'
                    }}>
                      {fieldError}
                    </div>
                  )}
                </div>
              );
                })}
              </div>
            </div>
          </div>
        );
      })}

    </div>
  );
};