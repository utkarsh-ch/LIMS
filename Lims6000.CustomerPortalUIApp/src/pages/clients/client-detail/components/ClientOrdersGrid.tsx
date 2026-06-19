import { useRef, useMemo, useCallback, useEffect } from 'react';
import { AgGridReact } from 'ag-grid-react';
import { themeQuartz, colorSchemeDark, ColDef, GridReadyEvent } from 'ag-grid-community';
import { useTheme } from '../../../../contexts/ThemeContext';
import { NCStatusChip } from '../../../../components/base';
import type { ClientOrderRow } from '../hooks/useClientDetail';

interface ClientOrdersGridProps {
  rows: ClientOrderRow[];
  selectedClientId: number | null;
  isLoading?: boolean;
}

const ClientOrdersGrid: React.FC<ClientOrdersGridProps> = ({ rows, selectedClientId, isLoading = false }) => {
  const gridRef = useRef<AgGridReact<ClientOrderRow>>(null);
  const { theme } = useTheme();

  const containerStyle = useMemo(() => ({ width: '100%', height: '100%' }), []);

  // Grid theme with proper dark/light mode support
  const gridTheme = useMemo(() => {
    const base = theme === 'dark' ? themeQuartz.withPart(colorSchemeDark) : themeQuartz;
    const params = theme === 'dark' ? {
      headerBackgroundColor: '#212225',
      headerTextColor: '#b0b4ba',
      oddRowBackgroundColor: '#111113',
      backgroundColor: '#000000',
      modalOverlayBackgroundColor: '#111113',
      panelBackgroundColor: '#111113',
    } : {
      headerBackgroundColor: '#f0f0f3',
      headerTextColor: '#60646c',
      oddRowBackgroundColor: '#fcfcfd',
      backgroundColor: '#f9f9fb',
      modalOverlayBackgroundColor: '#fcfcfd',
      panelBackgroundColor: '#fcfcfd',
    };
    
    return base.withParams(params);
  }, [theme]);

  // Status chip renderer
  const StatusCellRenderer = useCallback((params: any) => {
    const status = params.value;
    switch (status) {
      case 'In Progress':
        return <NCStatusChip status="warning">In Progress</NCStatusChip>;
      case 'Placed':
        return <NCStatusChip status="success">Placed</NCStatusChip>;
      case 'Canceled':
        return <NCStatusChip status="default">Canceled</NCStatusChip>;
      default:
        return <NCStatusChip status="default">{status}</NCStatusChip>;
    }
  }, []);

  // Paid status chip renderer
  const PaidCellRenderer = useCallback((params: any) => {
    const paid = params.value;
    return paid === 'Paid'
      ? <NCStatusChip status="success">Paid</NCStatusChip>
      : <NCStatusChip status="danger">Not Paid</NCStatusChip>;
  }, []);

  // Delivery chip renderer
  const DeliveryCellRenderer = useCallback((params: any) => {
    return <NCStatusChip status="warning">{params.value}</NCStatusChip>;
  }, []);

  // Column definitions
  const columnDefs = useMemo(() => ([
    {
      headerName: 'Order',
      field: 'orderNumber',
      width: 120,
      pinned: 'left' as const,
      cellStyle: { fontWeight: 'bold' }
    },
    {
      headerName: '# Samples',
      field: 'samplesCount',
      width: 100,
      type: 'numericColumn' as const,
    },
    {
      headerName: 'Status',
      field: 'status',
      width: 120,
      cellRenderer: StatusCellRenderer,
    },
    {
      headerName: 'Paid',
      field: 'paid',
      width: 100,
      cellRenderer: PaidCellRenderer,
    },
    {
      headerName: 'Delivery',
      field: 'delivery',
      width: 100,
      cellRenderer: DeliveryCellRenderer,
    },
    {
      headerName: 'Invoice',
      field: 'invoiceNumber',
      width: 120,
      cellStyle: { fontFamily: 'monospace' }
    },
    {
      headerName: 'CoC',
      field: 'coc',
      width: 100,
      cellStyle: { fontFamily: 'monospace' }
    },
    {
      headerName: 'Created',
      field: 'created',
      width: 120,
    },
    {
      headerName: 'Verified',
      field: 'verified',
      width: 120,
    },
    {
      headerName: 'Completed',
      field: 'completed',
      width: 120,
    },
    {
      headerName: 'Last Updated',
      field: 'lastUpdated',
      width: 130,
    },
  ] as ColDef<ClientOrderRow>[]), [StatusCellRenderer, PaidCellRenderer, DeliveryCellRenderer]);

  // Default column definition
  const defaultColDef = useMemo<ColDef>(() => ({
    sortable: true,
    filter: true,
    resizable: true,
    minWidth: 80,
  }), []);

  // Update grid data when rows change
  useEffect(() => {
    console.log('🔄 ClientOrdersGrid useEffect triggered with rows:', rows.length, 'items, selectedClientId:', selectedClientId);
    if (gridRef.current?.api) {
      console.log('📊 Setting grid row data:', rows);
      gridRef.current.api.setGridOption('rowData', rows);
    }
  }, [rows, selectedClientId]);

  const onGridReady = useCallback((params: GridReadyEvent) => {
    console.log('⚡ Grid ready, setting initial row data:', rows.length, 'items');
    params.api.setGridOption('rowData', rows);
  }, [rows]);

  const getRowId = useCallback((params: { data: ClientOrderRow }) => {
    return params.data.orderNumber;
  }, []);

  // Show loading state
  if (isLoading) {
    return (
      <div style={containerStyle} className="client-orders-grid flex items-center justify-center">
        <div className="text-center">
          <div className="text-lg text-default-500">Loading orders...</div>
        </div>
      </div>
    );
  }

  // Show empty state
  if (!rows || rows.length === 0) {
    return (
      <div style={containerStyle} className="client-orders-grid flex items-center justify-center">
        <div className="text-center">
          <div className="text-lg text-default-500 mb-2">No orders found</div>
          <div className="text-sm text-default-400">
            {selectedClientId ? 'This client has no orders yet.' : 'Select a client to view orders.'}
          </div>
        </div>
      </div>
    );
  }

  return (
    <div style={containerStyle} className="client-orders-grid">
      <AgGridReact<ClientOrderRow>
        ref={gridRef}
        theme={gridTheme}
        columnDefs={columnDefs}
        defaultColDef={defaultColDef}
        rowData={rows}
        animateRows={true}
        pagination={true}
        paginationPageSize={50}
        enableCellTextSelection={true}
        ensureDomOrder={true}
        domLayout="normal"
        getRowId={getRowId}
        suppressRowClickSelection={false}
        onGridReady={onGridReady}
        rowSelection="single"
      />
    </div>
  );
};

export default ClientOrdersGrid;