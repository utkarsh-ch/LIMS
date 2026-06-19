import React from 'react';
import { ICellRendererParams } from 'ag-grid-community';
import { Link } from 'react-router-dom';
import type { NCOrder } from '../../../types/orders.types';
import { useOrdersNavStore } from '../../../stores/useOrdersNavStore';

type OrdersNavState = ReturnType<typeof useOrdersNavStore.getState>;

export const OrderNumberCell: React.FC<ICellRendererParams<NCOrder>> = (params) => {
  const { value, data } = params;
  if (!value) {
    return (
      <div className="flex items-center justify-start h-full">
        <span className="text-default-400">-</span>
      </div>
    );
  }
  const id = data?.id;
  const setList = useOrdersNavStore((s: OrdersNavState) => s.setList);
  const prepareNavList = () => {
    try {
      const ids: number[] = [];
      params.api?.forEachNodeAfterFilterAndSort((node) => {
        const row = node.data as NCOrder;
        if (row && typeof row.id === 'number') ids.push(row.id);
      });
      if (ids.length) setList(ids);
    } catch {}
  };
  return (
    <div className="flex items-center justify-start h-full">
      {id ? (
        <Link to={`/orders/${id}`} onClick={prepareNavList} className="font-mono text-sm font-medium text-primary hover:underline focus:underline">
          {value}
        </Link>
      ) : (
        <span className="font-mono text-sm font-medium text-primary">{value}</span>
      )}
    </div>
  );
};
