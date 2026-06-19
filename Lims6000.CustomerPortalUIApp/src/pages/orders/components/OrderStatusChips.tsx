import React from 'react';
import type { ICellRendererParams } from 'ag-grid-community';
import type { NCOrder } from '../../../types/orders.types';

// Status Chip Cell - Handles: 'Placed', 'In Progress', 'Completed', 'Cancelled'
export const StatusChipCell: React.FC<ICellRendererParams<NCOrder>> = ({ value }) => {
  if (!value || value === 'TBD' || value === '-' || value === '') {
    return (
      <div className="flex items-center justify-center h-full">
        <span className="text-default-400 text-sm">TBD</span>
      </div>
    );
  }

  let colorClasses = '';

  switch (value.toLowerCase()) {
    case 'placed':
      colorClasses = 'bg-blue-100 text-blue-800 dark:bg-blue-900/30 dark:text-blue-300';
      break;
    case 'in progress':
    case 'processing':
      colorClasses = 'bg-amber-100 text-amber-800 dark:bg-amber-900/30 dark:text-amber-300';
      break;
    case 'completed':
    case 'complete':
      colorClasses = 'bg-emerald-100 text-emerald-800 dark:bg-emerald-900/30 dark:text-emerald-300';
      break;
    case 'cancelled':
    case 'canceled':
      colorClasses = 'bg-red-100 text-red-800 dark:bg-red-900/30 dark:text-red-300';
      break;
    default:
      colorClasses = 'bg-gray-100 text-gray-800 dark:bg-gray-700/30 dark:text-gray-300';
  }

  return (
    <div className="flex items-center justify-center h-full">
      <span className={`inline-flex items-center px-2.5 py-1 rounded-md text-xs font-medium ${colorClasses}`}>
        {value}
      </span>
    </div>
  );
};

// Delivery Chip Cell - Handles: 'Pickup', 'Delivery'
export const DeliveryChipCell: React.FC<ICellRendererParams<NCOrder>> = ({ value }) => {
  if (!value || value === 'TBD' || value === '-' || value === '') {
    return (
      <div className="flex items-center justify-center h-full">
        <span className="text-default-400 text-sm">TBD</span>
      </div>
    );
  }

  let colorClasses = '';

  switch (value.toLowerCase()) {
    case 'pickup':
      colorClasses = 'bg-purple-100 text-purple-800 dark:bg-purple-900/30 dark:text-purple-300';
      break;
    case 'delivery':
      colorClasses = 'bg-indigo-100 text-indigo-800 dark:bg-indigo-900/30 dark:text-indigo-300';
      break;
    default:
      colorClasses = 'bg-gray-100 text-gray-800 dark:bg-gray-700/30 dark:text-gray-300';
  }

  return (
    <div className="flex items-center justify-center h-full">
      <span className={`inline-flex items-center px-2.5 py-1 rounded-md text-xs font-medium ${colorClasses}`}>
        {value}
      </span>
    </div>
  );
};

// Paid Status Chip Cell - Handles: boolean true/false or string 'Paid'/'Not Paid'
export const PaidChipCell: React.FC<ICellRendererParams<NCOrder>> = ({ value }) => {
  // Handle both boolean and string values
  let isPaid = false;
  let displayText = '';

  if (typeof value === 'boolean') {
    isPaid = value;
    displayText = value ? 'Paid' : 'Not Paid';
  } else if (typeof value === 'string') {
    if (value === 'TBD' || value === '-' || value === '') {
      return (
        <div className="flex items-center justify-center h-full">
          <span className="text-default-400 text-sm">TBD</span>
        </div>
      );
    }
    isPaid = value.toLowerCase() === 'paid';
    displayText = value;
  }

  if (value === null || value === undefined) {
    return (
      <div className="flex items-center justify-center h-full">
        <span className="text-default-400 text-sm">TBD</span>
      </div>
    );
  }

  const colorClasses = isPaid
    ? 'bg-green-100 text-green-800 dark:bg-green-900/30 dark:text-green-300'
    : 'bg-red-100 text-red-800 dark:bg-red-900/30 dark:text-red-300';

  return (
    <div className="flex items-center justify-center h-full">
      <span className={`inline-flex items-center px-2.5 py-1 rounded-md text-xs font-medium ${colorClasses}`}>
        {displayText}
      </span>
    </div>
  );
};

// Wrapper components with proper height alignment for AG-Grid
export const PadTopStatusChipCell: React.FC<ICellRendererParams<NCOrder>> = (params) => (
  <div className="flex items-center h-full">
    <StatusChipCell {...params} />
  </div>
);

export const PadTopDeliveryChipCell: React.FC<ICellRendererParams<NCOrder>> = (params) => (
  <div className="flex items-center h-full">
    <DeliveryChipCell {...params} />
  </div>
);

export const PadTopPaidChipCell: React.FC<ICellRendererParams<NCOrder>> = (params) => (
  <div className="flex items-center h-full">
    <PaidChipCell {...params} />
  </div>
);