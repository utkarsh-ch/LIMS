import { AgGridReact } from 'ag-grid-react';
import type { ColDef, GridReadyEvent, SideBarDef, RowDoubleClickedEvent } from 'ag-grid-community';
import type { NCOrder } from '../../../types/orders.types';
import { RefObject } from 'react';

interface OrdersGridProps {
  gridRef: RefObject<AgGridReact<NCOrder> | null>;
  columnDefs: ColDef<NCOrder>[];
  defaultColDef: ColDef;
  containerStyle: { width: string; height: string };
  gridClassName: string;
  sideBar: SideBarDef | boolean;
  onGridReady: (params: GridReadyEvent) => void;
  getRowId: (params: { data: NCOrder }) => string;
  onRowDoubleClicked?: (event: RowDoubleClickedEvent<NCOrder>) => void;
}

const OrdersGrid = ({
  gridRef,
  columnDefs,
  defaultColDef,
  containerStyle,
  gridClassName,
  sideBar,
  onGridReady,
  getRowId,
  onRowDoubleClicked,
}: OrdersGridProps) => {
  return (
    <div className={gridClassName} style={containerStyle}>
      <AgGridReact
        ref={gridRef}
        theme="legacy"
        columnDefs={columnDefs}
        defaultColDef={defaultColDef}
        rowModelType="serverSide"
        rowSelection={{
          mode: 'multiRow',
          enableClickSelection: false
        }}
        animateRows={true}
        pagination={true}
        paginationPageSize={50}
        cacheBlockSize={50}
        enableCellTextSelection={true}
        ensureDomOrder={true}
        domLayout="normal"
        getRowId={getRowId}
        sideBar={sideBar}
        onGridReady={onGridReady}
        onRowDoubleClicked={onRowDoubleClicked}
      />
    </div>
  );
};

export default OrdersGrid;
