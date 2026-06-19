import { AgGridReact } from 'ag-grid-react';
import type { ColDef } from 'ag-grid-community';
import { useAGGridTheme } from '../../../hooks/useAGGridTheme';
import type { NCSample } from '../../../types/samples.types';
import { NCButton } from '../../../components/base';
import { COACell, TestsCell, MonospaceCell } from '../../samples/components/SampleCellRenderers';
import React from 'react';

interface OrderSamplesGridProps {
  rows: NCSample[];
}

const NameStrainCell: React.FC<{ value: any; data: NCSample } & any> = (params) => {
  const name = params.data?.name;
  const strain = params.data?.strain;
  if (!name && !strain) return <span className="text-default-400">-</span>;
  return (
    <div className="flex flex-col">
      <span className="text-foreground font-medium">{name || '-'}</span>
      <span className="text-xs text-default-500">{strain ? `(${strain})` : ''}</span>
    </div>
  );
};

const CategoryTypeCell: React.FC<{ data: NCSample } & any> = (params) => {
  const { category, type } = params.data || {};
  if (!category && !type) return <span className="text-default-400">-</span>;
  return <span className="text-sm text-foreground">{category || '-'}{type ? ` (${type})` : ''}</span>;
};

const ExternalBatchSizeCell: React.FC<{ data: NCSample } & any> = (params) => {
  const { externalBatchId, batchSize } = params.data || {};
  if (!externalBatchId && !batchSize) return <span className="text-default-400">-</span>;
  return <span className="text-sm text-foreground">{externalBatchId || '-'}{batchSize ? ` (${batchSize})` : ''}</span>;
};

const ActionsCell: React.FC<{ data: NCSample } & any> = (params) => {
  const id = params.data?.id;
  return (
    <div className="flex items-center h-full">
      <a href={id ? `/samples/${id}` : undefined} onClick={(e) => { if (!id) e.preventDefault(); }}>
        <NCButton size="sm" variant="bordered">View</NCButton>
      </a>
    </div>
  );
};

const OrderSamplesGrid = ({ rows }: OrderSamplesGridProps) => {
  const { gridClassName } = useAGGridTheme();

  const columnDefs: ColDef<NCSample>[] = [
    { headerName: 'Actions', colId: 'actions', width: 120, sortable: false, filter: false, cellRenderer: ActionsCell },
    { headerName: 'COA', field: 'coa', width: 110, cellRenderer: COACell },
    { headerName: 'Sample ID', field: 'sampleNumber', width: 180, cellRenderer: MonospaceCell },
    { headerName: 'Sample Name (Strain)', field: 'name', width: 260, cellRenderer: NameStrainCell },
    { headerName: 'Category (Type)', field: 'category', width: 200, cellRenderer: CategoryTypeCell },
    { headerName: 'Tests', field: 'tests', width: 260, cellRenderer: TestsCell },
    { headerName: 'METRC Sample #', field: 'metrcSample', width: 220, cellRenderer: MonospaceCell },
    { headerName: 'External Batch ID (Size)', field: 'externalBatchId', width: 220, cellRenderer: ExternalBatchSizeCell },
  ];

  const defaultColDef: ColDef = { sortable: true, filter: true, resizable: true };

  return (
    <div className={`w-full h-96 ${gridClassName}`}>
      <AgGridReact
        theme="legacy"
        rowData={rows}
        columnDefs={columnDefs}
        defaultColDef={defaultColDef}
        rowSelection="single"
        animateRows
        pagination
        paginationPageSize={10}
        domLayout="normal"
      />
    </div>
  );
};

export default OrderSamplesGrid;
