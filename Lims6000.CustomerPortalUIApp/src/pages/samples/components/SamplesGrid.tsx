import { AgGridReact } from 'ag-grid-react';
import type { ColDef, GridReadyEvent, SideBarDef } from 'ag-grid-community';
import type { NCSample } from '../../../types/samples.types';
import { RefObject } from 'react';

interface SamplesGridProps {
  gridRef: RefObject<AgGridReact<NCSample> | null>;
  columnDefs: ColDef<NCSample>[];
  defaultColDef: ColDef;
  containerStyle: { width: string; height: string };
  gridClassName: string;
  sideBar: SideBarDef | boolean;
  onGridReady: (params: GridReadyEvent) => void;
  getRowId: (params: { data: NCSample }) => string;
}

const SamplesGrid = ({
                       gridRef,
                       columnDefs,
                       defaultColDef,
                       containerStyle,
                       gridClassName,
                       sideBar,
                       onGridReady,
                       getRowId,
                     }: SamplesGridProps) => {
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
            paginationPageSize={100}
            cacheBlockSize={100}
            enableCellTextSelection={true}
            ensureDomOrder={true}
            domLayout="normal"
            getRowId={getRowId}
            sideBar={sideBar}
            onGridReady={onGridReady}
        />
      </div>
  );
};

export default SamplesGrid;
