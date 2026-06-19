import React from 'react';
import { ICellRendererParams } from 'ag-grid-community';
import { Link } from 'react-router-dom';
import { CheckCircle, XCircle, Circle, Clock, AlertCircle } from 'lucide-react';
import { Tooltip } from '@heroui/react';
import type { NCSample } from '../../../types/samples.types';

// Sample Number Cell
export const SampleNumberCell: React.FC<ICellRendererParams<NCSample>> = (params) => {
  const { value, data } = params;
  if (!value) return (
      <div className="flex items-center justify-start h-full">
        <span className="text-default-400">-</span>
      </div>
  );
  const id = data?.id;
  if (!id) {
    return (
        <div className="flex items-center justify-start h-full">
          <span className="font-mono text-sm font-medium text-primary">{value}</span>
        </div>
    );
  }
  return (
      <div className="flex items-center justify-start h-full">
        <Link
            to={`/samples/${id}`}
            className="font-mono text-sm font-medium text-primary hover:underline focus:underline"
        >
          {value}
        </Link>
      </div>
  );
};

// COA Status Cell
export const COACell: React.FC<ICellRendererParams<NCSample>> = ({ value }) => {
  const isAvailable = value === 'Available';
  return (
      <div className="flex items-center justify-center h-full">
      <span className={`inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-xs font-medium ${
          isAvailable
              ? 'bg-success-50 text-success-700 dark:bg-success-900/20 dark:text-success'
              : 'bg-default-100 text-default-600 dark:bg-default-100/10'
      }`}>
        {isAvailable ? <CheckCircle className="w-3 h-3" /> : <Clock className="w-3 h-3" />}
        {value || 'Pending'}
      </span>
      </div>
  );
};

// Product Name Cell
export const ProductNameCell: React.FC<ICellRendererParams<NCSample>> = ({ value }) => {
  if (!value || value === '-') return (
      <div className="flex items-start justify-start h-full">
        <span className="text-default-400">-</span>
      </div>
  );
  return (
      <div className="flex items-start justify-start h-full">
        <span className="font-medium text-foreground whitespace-normal break-words">{value}</span>
      </div>
  );
};

// Strain Cell
export const StrainCell: React.FC<ICellRendererParams<NCSample>> = ({ value }) => {
  if (!value || value === '-') return (
      <div className="flex items-start justify-start h-full">
        <span className="text-default-400">-</span>
      </div>
  );
  return (
      <div className="flex items-start justify-start h-full">
        <span className="text-secondary font-medium whitespace-normal break-words">{value}</span>
      </div>
  );
};

// Client Name Cell
export const ClientNameCell: React.FC<ICellRendererParams<NCSample>> = ({ value }) => {
  if (!value || value === '-') return (
      <div className="flex items-center justify-start h-full">
        <span className="text-default-400">-</span>
      </div>
  );
  return (
      <div className="flex items-center justify-start h-full">
        <span className="text-foreground">{value}</span>
      </div>
  );
};

// Order Number Cell
export const OrderNumberCell: React.FC<ICellRendererParams<NCSample>> = ({ value }) => {
  if (!value || value === '-') return (
      <div className="flex items-center justify-start h-full">
        <span className="text-default-400">-</span>
      </div>
  );
  return (
      <div className="flex items-center justify-start h-full">
        <span className="font-mono text-sm text-default-600">{value}</span>
      </div>
  );
};

// Status Cell with Icons
export const StatusCell: React.FC<ICellRendererParams<NCSample>> = ({ value }) => {
  let colorClasses = 'bg-default-100 text-default-600 dark:bg-default-100/10';
  let Icon = AlertCircle;

  switch(value?.toLowerCase()) {
    case 'pass':
      colorClasses = 'bg-success-50 text-success-700 dark:bg-success-900/20 dark:text-success';
      Icon = CheckCircle;
      break;
    case 'fail':
      colorClasses = 'bg-danger-50 text-danger-700 dark:bg-danger-900/20 dark:text-danger';
      Icon = XCircle;
      break;
    case 'complete':
      colorClasses = 'bg-primary-50 text-primary-700 dark:bg-primary-900/20 dark:text-primary';
      Icon = Circle;
      break;
    default:
      colorClasses = 'bg-warning-50 text-warning-700 dark:bg-warning-900/20 dark:text-warning';
      Icon = Clock;
  }

  return (
      <div className="flex items-center justify-center h-full">
      <span className={`inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-xs font-medium ${colorClasses}`}>
        <Icon className="w-3 h-3" />
        {value || 'In Progress'}
      </span>
      </div>
  );
};

// Tests Cell with Tooltip
export const TestsCell: React.FC<ICellRendererParams<NCSample>> = ({ value }) => {
  if (!value || value.length === 0) return (
      <div className="flex items-center justify-start h-full">
        <span className="text-default-400">No tests</span>
      </div>
  );

  const tests = value.slice(0, 2);
  const moreCount = value.length > 2 ? value.length - 2 : 0;
  const allTests = value.join(', ');

  return (
      <div className="flex items-center justify-start h-full gap-1">
        {tests.map((test: string, index: number) => (
            <span
                key={index}
                className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-primary-50 text-primary-700 dark:bg-primary-900/20 dark:text-primary"
            >
          {test}
        </span>
        ))}
        {moreCount > 0 && (
            <Tooltip
                content={
                  <div className="px-1 py-2 max-w-xs">
                    <div className="text-small font-bold">All Tests:</div>
                    <div className="text-tiny">{allTests}</div>
                  </div>
                }
            >
          <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-default-100 text-default-700 dark:bg-default-100/10 cursor-help">
            +{moreCount}
          </span>
            </Tooltip>
        )}
      </div>
  );
};

// Date Cell with relative time
export const DateCell: React.FC<ICellRendererParams<NCSample>> = ({ value }) => {
  if (!value) return (
      <div className="flex items-center justify-start h-full">
        <span className="text-default-400">-</span>
      </div>
  );

  const date = new Date(value);
  const today = new Date();
  const diffTime = Math.abs(today.getTime() - date.getTime());
  const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));

  let displayText = date.toLocaleDateString();
  let additionalInfo = '';

  if (diffDays === 0) {
    additionalInfo = 'Today';
  } else if (diffDays === 1) {
    additionalInfo = 'Yesterday';
  } else if (diffDays < 7) {
    additionalInfo = `${diffDays} days ago`;
  }

  // Single line layout for better vertical centering
  if (additionalInfo) {
    return (
        <div className="flex items-center justify-start h-full">
          <span className="text-sm text-foreground">{displayText}</span>
          <span className="text-xs text-default-500 ml-2">({additionalInfo})</span>
        </div>
    );
  }

  return (
      <div className="flex items-center justify-start h-full">
        <span className="text-sm text-foreground">{displayText}</span>
      </div>
  );
};

// Generic Badge Cell
export const BadgeCell: React.FC<ICellRendererParams<NCSample>> = ({ value }) => {
  if (!value || value === 'TBD' || value === '-') return (
      <div className="flex items-center justify-center h-full">
        <span className="text-default-400">-</span>
      </div>
  );

  return (
      <div className="flex items-center justify-center h-full">
      <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium bg-default-100 text-default-700 dark:bg-default-100/10">
        {value}
      </span>
      </div>
  );
};

// Monospace Cell for IDs
export const MonospaceCell: React.FC<ICellRendererParams<NCSample>> = ({ value }) => {
  if (!value || value === '-') return (
      <div className="flex items-center justify-start h-full">
        <span className="text-default-400">-</span>
      </div>
  );

  return (
      <div className="flex items-center justify-start h-full">
        <span className="font-mono text-xs text-default-600">{value}</span>
      </div>
  );
};
