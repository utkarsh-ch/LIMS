import type { ColDef, IServerSideDatasource } from 'ag-grid-community';
import type { NCSample, SamplesPagedResult } from '../../types/samples.types';
import type { ServiceResponse } from '../../types/api.types';
import agent from '../../api/agent';
import {
  SampleNumberCell,
  COACell,
  ProductNameCell,
  StrainCell,
  ClientNameCell,
  OrderNumberCell,
  StatusCell,
  TestsCell,
  DateCell,
  BadgeCell,
  MonospaceCell
} from './components/SampleCellRenderers';
// Server-side datasource for AG-Grid (real API)
export const getServerSideDatasource = (): IServerSideDatasource => {
  return {
    getRows: (params) => {
      // Calculate page and pageSize from startRow and endRow
      const pageSize = params.request.endRow! - params.request.startRow!;
      const page = Math.floor(params.request.startRow! / pageSize) + 1;

      // Build request body for POST endpoint
      const requestBody = {
        page,
        pageSize,
        filterModel: params.request.filterModel || {},
        sortModel: params.request.sortModel || []
      };

      // Using POST endpoint with filter and sort support
      agent.post<ServiceResponse<SamplesPagedResult>>('/api/client-portal/samples/grid', requestBody)
          .then(response => {
            if (response.success && response.data) {
              params.success({
                rowData: response.data.items || [],
                rowCount: response.data.totalCount || 0,
              });
            } else {
              console.error('API returned unsuccessful response:', response.message);
              params.fail();
            }
          })
          .catch(error => {
            console.error('Error fetching samples from API:', error);
            params.fail();
          });
    },
  };
};

// Column definitions for AG-Grid with filtering enabled (no floating filters - using sidebar)
export const getColumnDefs = (categoryOptions: string[] = []): ColDef<NCSample>[] => [
  {
    field: 'sampleNumber',
    headerName: 'Sample #',
    width: 190,
    filter: 'agTextColumnFilter',
    cellRenderer: SampleNumberCell,
  },
  {
    field: 'coa',
    headerName: 'COA',
    width: 110,
    filter: 'agSetColumnFilter',
    filterParams: {
      values: ['Available', 'Pending'],
      suppressMiniFilter: true,
      buttons: [], // No buttons - applies instantly
    },
    cellRenderer: COACell,
  },
  {
    field: 'name',
    headerName: 'Product Name',
    width: 250,
    filter: 'agTextColumnFilter',
    wrapText: true,
    autoHeight: true,
    cellRenderer: ProductNameCell,
  },
  {
    field: 'strain',
    headerName: 'Strain',
    width: 180,
    filter: 'agTextColumnFilter',
    wrapText: true,
    autoHeight: true,
    cellRenderer: StrainCell,
  },
  {
    field: 'clientName',
    headerName: 'Client',
    width: 220,
    filter: 'agTextColumnFilter',
    cellRenderer: ClientNameCell,
  },
  {
    field: 'order',
    headerName: 'Order #',
    width: 150,
    filter: 'agTextColumnFilter',
    cellRenderer: OrderNumberCell,
  },
  {
    field: 'orderStatus',
    headerName: 'Order Status',
    width: 140,
    filter: 'agSetColumnFilter',
    filterParams: {
      suppressMiniFilter: true,
      buttons: [], // No buttons - applies instantly
    },
    cellRenderer: BadgeCell,
  },
  {
    field: 'status',
    headerName: 'Status',
    width: 130,
    filter: 'agSetColumnFilter',
    filterParams: {
      values: ['In Progress', 'Pass', 'Fail'],
      suppressMiniFilter: true,
      buttons: [], // No buttons - applies instantly
    },
    cellRenderer: StatusCell,
  },
  {
    field: 'tests',
    headerName: 'Tests',
    width: 280,
    filter: 'agTextColumnFilter',
    cellRenderer: TestsCell,
  },
  {
    field: 'lastUpdated',
    headerName: 'Last Updated',
    width: 160,
    filter: 'agDateColumnFilter',
    cellRenderer: DateCell,
  },
  // Compliance columns
  {
    field: 'compliance',
    headerName: 'Compliance',
    width: 140,
    filter: 'agSetColumnFilter',
    filterParams: {
      suppressMiniFilter: true,
      buttons: [], // No buttons - applies instantly
    },
    cellRenderer: BadgeCell,
  },
  {
    field: 'metrcSample',
    headerName: 'METRC Sample',
    width: 200,
    filter: 'agTextColumnFilter',
    cellRenderer: MonospaceCell,
  },
  {
    field: 'metrcStatus',
    headerName: 'METRC Status',
    width: 140,
    filter: 'agSetColumnFilter',
    filterParams: {
      suppressMiniFilter: true,
      buttons: [], // No buttons - applies instantly
    },
    cellRenderer: BadgeCell,
  },
  {
    field: 'secondaryClientName',
    headerName: 'Secondary Client',
    width: 200,
    cellRenderer: ClientNameCell,
  },
  {
    field: 'manifestId',
    headerName: 'Manifest ID',
    width: 150,
    cellRenderer: MonospaceCell,
  },
  {
    field: 'category',
    headerName: 'Category',
    width: 140,
    wrapText: true,
    autoHeight: true,
    filter: 'agSetColumnFilter',
    filterParams: {
      values: categoryOptions.length > 0 ? categoryOptions : undefined,
      suppressMiniFilter: true,
      buttons: [], // No buttons - applies instantly
    },
    cellRenderer: BadgeCell,
  },
  {
    field: 'type',
    headerName: 'Type',
    width: 120,
    wrapText: true,
    autoHeight: true,
    cellRenderer: BadgeCell,
  },
  {
    field: 'production',
    headerName: 'Production',
    width: 140,
    wrapText: true,
    autoHeight: true,
    cellRenderer: BadgeCell,
  },
  // Batch/Production columns
  {
    field: 'externalBatchId',
    headerName: 'External Batch ID',
    width: 170,
    cellRenderer: MonospaceCell,
  },
  {
    field: 'batchSize',
    headerName: 'Batch Size',
    width: 120,
    cellRenderer: BadgeCell,
  },
  {
    field: 'lotId',
    headerName: 'Lot ID',
    width: 120,
    cellRenderer: MonospaceCell,
  },
  {
    field: 'lotSize',
    headerName: 'Lot Size',
    width: 120,
    cellRenderer: BadgeCell,
  },
  {
    field: 'productionRunId',
    headerName: 'Production Run ID',
    width: 170,
    cellRenderer: MonospaceCell,
  },
  {
    field: 'productionRunSize',
    headerName: 'Production Run Size',
    width: 175,
    cellRenderer: BadgeCell,
  },
  {
    field: 'weightOnHand',
    headerName: 'Weight On Hand',
    width: 155,
    cellRenderer: BadgeCell,
  },
  // Date columns
  {
    field: 'dateCreated',
    headerName: 'Date Created',
    width: 160,
    filter: 'agDateColumnFilter',
    cellRenderer: DateCell,
  },
  {
    field: 'dateReceived',
    headerName: 'Date Received',
    width: 160,
    filter: 'agDateColumnFilter',
    cellRenderer: DateCell,
  },
  {
    field: 'dateCompleted',
    headerName: 'Date Completed',
    width: 160,
    filter: 'agDateColumnFilter',
    cellRenderer: DateCell,
  },
  {
    field: 'thcTotal',
    headerName: 'THC Total',
    width: 120,
    cellRenderer: BadgeCell,
    filter: 'agNumberColumnFilter',
  },
  {
    field: 'cbdTotal',
    headerName: 'CBD Total',
    width: 120,
    cellRenderer: BadgeCell,
    filter: 'agNumberColumnFilter',
  },
  {
    field: 'licenseNumber',
    headerName: 'License Number',
    width: 170,
    cellRenderer: MonospaceCell,
  },
  {
    field: 'labId',
    headerName: 'Lab ID',
    width: 140,
    cellRenderer: MonospaceCell,
  },
];

// Default column properties for all columns
export const defaultColDef: ColDef = {
  sortable: true,
  filter: true,
  resizable: true,
};

// Helper to format status with color
export const getStatusColor = (status: string): string => {
  switch (status?.toLowerCase()) {
    case 'pass':
      return 'success';
    case 'fail':
      return 'danger';
    case 'completed':
      return 'primary';
    case 'placed':
      return 'secondary';
    case 'incomplete':
      return 'warning';
    default:
      return 'default';
  }
};
