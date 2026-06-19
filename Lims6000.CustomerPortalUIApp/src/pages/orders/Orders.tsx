import OrdersGrid from './components/OrdersGrid';
import OrdersToolbar from './components/OrdersToolbar';
import { useOrdersGrid } from './hooks/useOrdersGrid';
import { useOrdersView } from './hooks/useOrdersView';
import { useCallback } from 'react';
import { useNavigate } from 'react-router-dom';
import type { RowDoubleClickedEvent } from 'ag-grid-community';
import type { NCOrder } from '../../types/orders.types';
import { useOrdersNavStore } from '../../stores/useOrdersNavStore';

const Orders = () => {
  type OrdersNavState = ReturnType<typeof useOrdersNavStore.getState>;
  const { isClientFacing, setIsClientFacing } = useOrdersView();
  
  const {
    gridRef,
    columnDefs,
    defaultColDef,
    containerStyle,
    gridClassName,
    sideBar,
    onGridReady,
    getRowId,
    handleExport,
    handleRefresh,
  } = useOrdersGrid(isClientFacing);

  const navigate = useNavigate();
  const setList = useOrdersNavStore((s: OrdersNavState) => s.setList);
  const handleRowDoubleClicked = useCallback((e: RowDoubleClickedEvent<NCOrder>) => {
    try {
      const ids: number[] = [];
      e.api.forEachNodeAfterFilterAndSort((node) => {
        const row = node.data as NCOrder;
        if (row && typeof row.id === 'number') ids.push(row.id);
      });
      if (ids.length) setList(ids);
      const row = e.data as NCOrder;
      if (row && typeof row.id === 'number') navigate(`/orders/${row.id}`);
    } catch {}
  }, [navigate, setList]);

  return (
    <div className="flex flex-col flex-1 w-full min-h-0">
      <div>
        <OrdersToolbar
          onRefresh={handleRefresh}
          onExport={handleExport}
          isClientFacing={isClientFacing}
          onViewChange={setIsClientFacing}
        />
      </div>
      <div className="flex-1 min-h-0 relative">
        <OrdersGrid
          gridRef={gridRef}
          columnDefs={columnDefs}
          defaultColDef={defaultColDef}
          containerStyle={containerStyle}
          gridClassName={gridClassName}
          sideBar={sideBar}
          onGridReady={onGridReady}
          getRowId={getRowId}
          onRowDoubleClicked={handleRowDoubleClicked}
        />
      </div>
    </div>
  );
};

export default Orders;
