import { AgGridReact } from 'ag-grid-react';
import type { ColDef, GridReadyEvent, CellClickedEvent } from 'ag-grid-community';
import { RefObject } from 'react';
import { NCButton } from '../../../components/base';

// Client interface (matching the existing one)
export interface Client {
  id: number;
  name: string;
  openOrders: number;
  completedOrders: number;
  lastActivity: string;
  email?: string;
  phone?: string;
  contactAddress?: string;
  pickupAddress?: string;
  teamMembers?: TeamMember[];
  licenses?: License[];
  recentOrders?: RecentOrder[];
  notes?: Note[];
}

interface TeamMember {
  id: number;
  name: string;
  email?: string;
  role: 'Owner' | 'Admin' | 'User' | 'Viewer';
  status?: 'active' | 'pending';
}

interface License {
  id: number;
  name: string;
  number: string;
  type: string;
}

interface RecentOrder {
  id: string;
  sampleCount: number;
  status: 'In Progress' | 'Completed' | 'Cancelled';
}

interface Note {
  id: number;
  date: string;
  content: string;
}

interface ClientsGridProps {
  gridRef: RefObject<AgGridReact<Client> | null>;
  rowData: Client[];
  selectedClient: Client | null;
  onClientSelect: (client: Client) => void;
  onNewOrder: (client: Client) => void;
  containerStyle: { width: string; height: string };
  gridClassName: string;
  onGridReady?: (params: GridReadyEvent) => void;
}

// New Order Button Cell Renderer
const NewOrderButton: React.FC<{ data: Client; onNewOrder: (client: Client) => void }> = ({ 
  data, 
  onNewOrder 
}) => {
  if (!data) return null;
  
  return (
    <div className="flex justify-center">
      <NCButton
        size="sm"
        onPress={() => onNewOrder(data)}
        className="text-gray-800 font-medium transition-colors"
        style={{ backgroundColor: 'rgb(217 249 157 / var(--tw-bg-opacity, 1))' }}
      >
        New Order
      </NCButton>
    </div>
  );
};

const ClientsGrid = ({
  gridRef,
  rowData,
  selectedClient,
  onClientSelect,
  onNewOrder,
  containerStyle,
  gridClassName,
  onGridReady,
}: ClientsGridProps) => {
  
  // Column definitions with absolute fixed widths to eliminate dancing
  const columnDefs: ColDef<Client>[] = [
    {
      field: 'name',
      headerName: 'Client',
      width: 400,
      minWidth: 400,
      maxWidth: 400,
      cellStyle: { fontWeight: '500' },
      // Make the client name clickable for selection
      onCellClicked: (params: CellClickedEvent<Client>) => {
        if (params.data) {
          onClientSelect(params.data);
        }
      },
      cellClass: 'cursor-pointer hover:bg-primary-50'
    },
    {
      field: 'openOrders',
      headerName: 'Open Orders',
      width: 150,
      minWidth: 150,
      maxWidth: 150,
      cellStyle: { textAlign: 'center' },
      headerClass: 'text-center'
    },
    {
      field: 'completedOrders',
      headerName: 'Completed Orders',
      width: 180,
      minWidth: 180,
      maxWidth: 180,
      cellStyle: { textAlign: 'center' },
      headerClass: 'text-center'
    },
    {
      field: 'lastActivity',
      headerName: 'Last Activity',
      width: 150,
      minWidth: 150,
      maxWidth: 150,
      cellStyle: { textAlign: 'center', color: 'var(--default-600)' },
      headerClass: 'text-center'
    },
    {
      headerName: 'Order',
      width: 130,
      minWidth: 130,
      maxWidth: 130,
      cellRenderer: (params: any) => (
        <NewOrderButton data={params.data} onNewOrder={onNewOrder} />
      ),
      sortable: false,
      filter: false,
      cellStyle: { textAlign: 'center' },
      headerClass: 'text-center'
    }
  ];

  // Default column definition - disable resizing to maintain fixed layout
  const defaultColDef: ColDef = {
    sortable: true,
    filter: true,
    resizable: false,
  };

  // Row selection configuration to highlight selected row
  const getRowStyle = (params: any) => {
    if (selectedClient && params.data.id === selectedClient.id) {
      return { backgroundColor: 'var(--default-100)' };
    }
    return undefined;
  };

  return (
    <div className={gridClassName} style={containerStyle}>
      <AgGridReact
        ref={gridRef}
        theme="legacy"
        rowData={rowData}
        columnDefs={columnDefs}
        defaultColDef={defaultColDef}
        animateRows={true}
        rowHeight={48}
        headerHeight={40}
        domLayout="normal"
        suppressRowClickSelection={true}
        suppressHorizontalScroll={true}
        suppressColumnVirtualisation={true}
        suppressAutoSize={true}
        getRowStyle={getRowStyle}
        onGridReady={onGridReady}
        // Enable text selection
        enableCellTextSelection={true}
      />
    </div>
  );
};

export default ClientsGrid;