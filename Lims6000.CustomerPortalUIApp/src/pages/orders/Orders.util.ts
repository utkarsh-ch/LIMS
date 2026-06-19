import type { ColDef, IServerSideDatasource } from 'ag-grid-community';
import type { NCOrder } from '../../types/orders.types'; 
import { PadTopDateCell, PadTopMonoCell } from './components/CellPadding';
import { OrderNumberCell } from './components/OrderCellRenderers';
import { PadTopStatusChipCell, PadTopDeliveryChipCell, PadTopPaidChipCell } from './components/OrderStatusChips';
import { ordersService, type GridFilterRequest } from './services/ordersService';

export const getServerSideDatasource = (): IServerSideDatasource => {
  return {
    getRows: async (params) => {
      try {
        const pageSize = params.request.endRow! - params.request.startRow!;
        const page = Math.floor(params.request.startRow! / pageSize) + 1;

        // Build filter model from AG-Grid filters
        const filterModel: Record<string, any> = {};
        
        // Add quick filter if present
        const quickFilter = params.api?.getQuickFilter();
        if (quickFilter) {
          filterModel.quickFilter = quickFilter;
        }

        // Add column filters
        if (params.request.filterModel) {
          Object.assign(filterModel, params.request.filterModel);
        }

        // Build sort model
        const sortModel = params.request.sortModel?.map(sort => ({
          colId: sort.colId,
          sort: sort.sort as 'asc' | 'desc'
        })) || [];

        const request: GridFilterRequest = {
          page,
          pageSize,
          filterModel,
          sortModel
        };

        const response = await ordersService.getOrdersGrid(request);

        if (response.success) {
          params.success({ 
            rowData: response.data.items, 
            rowCount: response.data.totalCount 
          });
        } else {
          console.error('Orders API error:', response.message);
          params.fail();
        }
      } catch (error) {
        console.error('Error fetching orders:', error);
        params.fail();
      }
    },
  };
};

// Client facing column definitions
export const getClientColumnDefs = (): ColDef<NCOrder>[] => [
  {
    field: 'orderNumber',
    headerName: 'Order ID',
    pinned: 'left',
    width: 150,
    checkboxSelection: true,
    headerCheckboxSelection: true,
    cellClass: 'border-r border-divider',
    filter: 'agTextColumnFilter',
    cellRenderer: OrderNumberCell,
  },
  {
    field: 'manifest',
    headerName: 'Manifest',
    width: 140,
    filter: 'agTextColumnFilter',
    cellRenderer: PadTopMonoCell,
  },
  {
    field: 'status',
    headerName: 'Status',
    width: 130,
    filter: 'agSetColumnFilter',
    cellRenderer: PadTopStatusChipCell,
    filterParams: {
      values: ['Placed', 'In Progress', 'Processing', 'Completed', 'Cancelled'],
      suppressSorting: false,
    },
  },
  {
    field: 'dueDate',
    headerName: 'Due',
    width: 120,
    filter: 'agDateColumnFilter',
    cellRenderer: PadTopDateCell,
  },
  {
    field: 'samplesCount',
    headerName: '#Samples',
    width: 100,
    filter: 'agNumberColumnFilter',
    cellRenderer: PadTopMonoCell,
    cellClass: 'text-center',
  },
  {
    field: 'completedCount',
    headerName: '#Completed',
    width: 110,
    filter: 'agNumberColumnFilter',
    cellRenderer: PadTopMonoCell,
    cellClass: 'text-center',
  },
  {
    field: 'paid',
    headerName: 'Paid',
    width: 100,
    filter: 'agSetColumnFilter',
    cellRenderer: PadTopPaidChipCell,
    filterParams: {
      values: ['Paid', 'Not Paid'],
      suppressSorting: false,
    },
    valueFormatter: (params) => params.value ? 'Paid' : 'Not Paid',
  },
  {
    field: 'delivery',
    headerName: 'Delivery',
    width: 120,
    filter: 'agSetColumnFilter',
    cellRenderer: PadTopDeliveryChipCell,
    filterParams: {
      values: ['Pickup', 'Delivery'],
      suppressSorting: false,
    },
  },
  {
    field: 'lastUpdated',
    headerName: 'Last Updated',
    width: 140,
    filter: 'agDateColumnFilter',
    cellRenderer: PadTopDateCell,
  },
  {
    field: 'dateCreated',
    headerName: 'Created',
    width: 120,
    filter: 'agDateColumnFilter',
    cellRenderer: PadTopDateCell,
  },
  {
    field: 'dateCompleted',
    headerName: 'Completed',
    minWidth: 130,
    flex: 1,
    filter: 'agDateColumnFilter',
    cellRenderer: PadTopDateCell,
  },
];

// Lab facing column definitions  
export const getLabColumnDefs = (): ColDef<NCOrder>[] => [
  {
    field: 'orderNumber',
    headerName: 'Order ID',
    pinned: 'left',
    width: 150,
    checkboxSelection: true,
    headerCheckboxSelection: true,
    cellClass: 'border-r border-divider',
    filter: 'agTextColumnFilter',
    cellRenderer: OrderNumberCell,
  },
  {
    field: 'manifest',
    headerName: 'Manifest',
    width: 140,
    filter: 'agTextColumnFilter',
    cellRenderer: PadTopMonoCell,
  },
  {
    field: 'clientName',
    headerName: 'Client',
    width: 180,
    filter: 'agTextColumnFilter',
  },
  {
    field: 'status',
    headerName: 'Status',
    width: 130,
    filter: 'agSetColumnFilter',
    cellRenderer: PadTopStatusChipCell,
    filterParams: {
      values: ['Placed', 'In Progress', 'Processing', 'Completed', 'Cancelled'],
      suppressSorting: false,
    },
  },
  {
    field: 'dueDate',
    headerName: 'Due',
    width: 120,
    filter: 'agDateColumnFilter',
    cellRenderer: PadTopDateCell,
  },
  {
    field: 'samplesCount',
    headerName: '#Samples',
    width: 100,
    filter: 'agNumberColumnFilter',
    cellRenderer: PadTopMonoCell,
    cellClass: 'text-center',
  },
  {
    field: 'completedCount',
    headerName: '#Completed',
    width: 110,
    filter: 'agNumberColumnFilter',
    cellRenderer: PadTopMonoCell,
    cellClass: 'text-center',
  },
  {
    field: 'paid',
    headerName: 'Paid',
    width: 100,
    filter: 'agSetColumnFilter',
    cellRenderer: PadTopPaidChipCell,
    filterParams: {
      values: ['Paid', 'Not Paid'],
      suppressSorting: false,
    },
    valueFormatter: (params) => params.value ? 'Paid' : 'Not Paid',
  },
  {
    field: 'delivery',
    headerName: 'Delivery',
    width: 120,
    filter: 'agSetColumnFilter',
    cellRenderer: PadTopDeliveryChipCell,
    filterParams: {
      values: ['Pickup', 'Delivery'],
      suppressSorting: false,
    },
  },
  {
    field: 'orderDue',
    headerName: 'Order Due',
    width: 130,
    filter: 'agDateColumnFilter',
    cellRenderer: PadTopDateCell,
  },
  {
    field: 'rushDue',
    headerName: 'Rush Due',
    width: 120,
    filter: 'agDateColumnFilter',
    cellRenderer: PadTopDateCell,
  },
  {
    field: 'dateCompleted',
    headerName: 'Completed',
    minWidth: 130,
    flex: 1,
    filter: 'agDateColumnFilter',
    cellRenderer: PadTopDateCell,
  },
];

// Legacy function for backward compatibility
export const getColumnDefs = (): ColDef<NCOrder>[] => getClientColumnDefs();

export const defaultColDef: ColDef = {
  sortable: true,
  filter: true,
  resizable: true,
};
