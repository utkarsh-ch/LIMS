import { AgGridReact } from 'ag-grid-react';
import type { ColDef, GridReadyEvent, SideBarDef } from 'ag-grid-community';
import type { NCAnalyticsRecord } from '../../../types/analytics.types';
import { RefObject } from 'react';
import './AnalyticsGrid.css';

interface AnalyticsGridProps {
  gridRef: RefObject<AgGridReact<NCAnalyticsRecord> | null>;
  columnDefs: ColDef<NCAnalyticsRecord>[];
  defaultColDef: ColDef;
  containerStyle: { width: string; height: string };
  gridClassName: string;
  sideBar: SideBarDef | boolean;
  onGridReady: (params: GridReadyEvent) => void;
  getRowId: (params: { data: NCAnalyticsRecord }) => string;
}

const AnalyticsGrid = ({
  gridRef,
  columnDefs,
  defaultColDef,
  containerStyle,
  gridClassName,
  sideBar,
  onGridReady,
  getRowId,
}: AnalyticsGridProps) => {
  return (
    <div style={containerStyle} className={`analytics-grid ${gridClassName}`}>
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
        paginationPageSize={100}
        cacheBlockSize={100}
        enableCellTextSelection={true}
        ensureDomOrder={true}
        domLayout="normal"
        getRowId={getRowId}
        sideBar={sideBar}
        onGridReady={onGridReady}
        // Enhanced features for analytics
        enableRangeSelection={true}
        enableFillHandle={true}
        suppressMenuHide={false}
        suppressCopyRowsToClipboard={false}
        // Allow CSV export from context menu
        allowContextMenuWithControlKey={true}
      />
    </div>
  );
};

export default AnalyticsGrid;