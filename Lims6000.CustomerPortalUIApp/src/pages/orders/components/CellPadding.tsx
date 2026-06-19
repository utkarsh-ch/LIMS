import React from 'react';
import type { ICellRendererParams } from 'ag-grid-community';
import { BadgeCell, DateCell, MonospaceCell } from '../../samples/components/SampleCellRenderers';
import type { NCOrder } from '../../../types/orders.types';

export const PadTopBadgeCell: React.FC<ICellRendererParams<NCOrder>> = (params) => (
  <div className="flex items-center h-full">
    <BadgeCell {...(params as any)} />
  </div>
);

export const PadTopDateCell: React.FC<ICellRendererParams<NCOrder>> = (params) => (
  <div className="flex items-center h-full">
    <DateCell {...(params as any)} />
  </div>
);

export const PadTopMonoCell: React.FC<ICellRendererParams<NCOrder>> = (params) => (
  <div className="flex items-center h-full">
    <MonospaceCell {...(params as any)} />
  </div>
);
