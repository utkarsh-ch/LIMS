import React from 'react';
import { BatchObjectRenderer } from './BatchObjectRenderer';
import { SingleValueBatchObjectVm } from '../../../prepBatch/types';

interface BatchObjectGridProps {
  batchObjects: SingleValueBatchObjectVm[];
  values: Record<number, any>;
  onChange: (batchObjectId: number, value: any) => void;
  disabled?: boolean;
  columns?: number;
}

/**
 * Grid Layout System for BatchObjects following the Preliminary Plan
 * Uses CSS Grid based on row/column properties from BatchObjects
 */
export const BatchObjectGrid: React.FC<BatchObjectGridProps> = ({
  batchObjects,
  values,
  onChange,
  disabled = false,
  columns = 3
}) => {
  if (!batchObjects || batchObjects.length === 0) {
    return (
      <div style={{ 
        padding: '16px',
        textAlign: 'center',
        color: '#999',
        fontSize: '14px'
      }}>
        No batch objects to display
      </div>
    );
  }

  // Simple responsive grid layout

  return (
    <div style={{ width: '100%' }}>
      <div style={{
        display: 'grid',
        gridTemplateColumns: `repeat(${columns || 3}, 1fr)`,
        gap: '16px'
      }}>
        {batchObjects.map((batchObject) => {
          if (!batchObject.batchObjectId) return null;

          return (
            <div key={batchObject.batchObjectId} style={{
              display: 'flex',
              flexDirection: 'column',
              gap: '6px'
            }}>
              <div style={{
                fontSize: '14px',
                fontWeight: '500',
                color: '#262626',
                lineHeight: '1.4'
              }}>
                {batchObject.displayName}
                {batchObject.isRequired && (
                  <span style={{ color: '#ff4d4f', marginLeft: '4px' }}>*</span>
                )}
              </div>
              
              <BatchObjectRenderer
                batchObject={batchObject}
                value={values[batchObject.batchObjectId]}
                onChange={(value) => onChange(batchObject.batchObjectId, value)}
                disabled={disabled}
              />
            </div>
          );
        })}
      </div>
    </div>
  );
};