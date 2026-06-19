import React from 'react';
import { ICellRendererParams } from 'ag-grid-community';
import type { NCAnalyticsRecord } from '../../../types/analytics.types';

// Sample ID Cell with primary styling
export const SampleIdCell: React.FC<ICellRendererParams<NCAnalyticsRecord>> = (params) => {
  const { value } = params;
  if (!value) return (
    <div className="flex items-center justify-start h-full">
      <span className="text-default-400">-</span>
    </div>
  );
  
  return (
    <div className="flex items-center justify-start h-full">
      <span className="font-mono font-medium text-primary-600">{value}</span>
    </div>
  );
};

// Status Cell with color coding
export const StatusCell: React.FC<ICellRendererParams<NCAnalyticsRecord>> = (params) => {
  const { value } = params;
  if (!value) return (
    <div className="flex items-center justify-start h-full">
      <span className="text-default-400">-</span>
    </div>
  );
  
  const isComplete = value === 'Complete';
  
  return (
    <div className="flex items-center justify-start h-full">
      <span className={`font-medium ${isComplete ? 'text-success-600' : 'text-danger-600'}`}>
        {value}
      </span>
    </div>
  );
};

// Final Status Cell with badge styling
export const FinalStatusCell: React.FC<ICellRendererParams<NCAnalyticsRecord>> = (params) => {
  const { value } = params;
  if (!value) return (
    <div className="flex items-center justify-start h-full">
      <span className="text-default-400">-</span>
    </div>
  );
  
  const isPassed = value === 'Pass';
  
  return (
    <div className="flex items-center justify-start h-full">
      <span className={`inline-flex items-center px-2 py-1 text-xs font-medium rounded-full ${
        isPassed ? 'bg-success-100 text-success-700' : 'bg-danger-100 text-danger-700'
      }`}>
        {value}
      </span>
    </div>
  );
};

// Safety Result Cell
export const SafetyResultCell: React.FC<ICellRendererParams<NCAnalyticsRecord>> = (params) => {
  const { value } = params;
  if (!value) return (
    <div className="flex items-center justify-start h-full">
      <span className="text-default-400">-</span>
    </div>
  );
  
  const isPassed = value === 'Pass';
  
  return (
    <div className="flex items-center justify-start h-full">
      <span className={`text-xs font-medium ${isPassed ? 'text-success-600' : 'text-danger-600'}`}>
        {value}
      </span>
    </div>
  );
};

// Percentage Cell with monospace font
export const PercentageCell: React.FC<ICellRendererParams<NCAnalyticsRecord>> = (params) => {
  const { value } = params;
  if (!value) return (
    <div className="flex items-center justify-start h-full">
      <span className="text-default-400">-</span>
    </div>
  );
  
  return (
    <div className="flex items-center justify-start h-full">
      <span className="font-mono text-sm">{value}</span>
    </div>
  );
};

// Date Cell
export const DateCell: React.FC<ICellRendererParams<NCAnalyticsRecord>> = (params) => {
  const { value } = params;
  if (!value) return (
    <div className="flex items-center justify-start h-full">
      <span className="text-default-400">-</span>
    </div>
  );
  
  return (
    <div className="flex items-center justify-start h-full">
      <span className="text-sm text-default-600">{value}</span>
    </div>
  );
};

// Default text cell with proper alignment
export const DefaultTextCell: React.FC<ICellRendererParams<NCAnalyticsRecord>> = (params) => {
  const { value } = params;
  if (!value) return (
    <div className="flex items-center justify-start h-full">
      <span className="text-default-400">-</span>
    </div>
  );
  
  return (
    <div className="flex items-center justify-start h-full">
      <span className="text-sm">{value}</span>
    </div>
  );
};