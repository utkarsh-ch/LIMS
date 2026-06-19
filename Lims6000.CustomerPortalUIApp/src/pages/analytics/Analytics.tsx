import { useMemo, useRef, useCallback, useState } from 'react';
import { AgGridReact } from 'ag-grid-react';
import { SideBarDef } from 'ag-grid-community';
import { useAGGridTheme } from '../../hooks/useAGGridTheme';
import { Filter, RefreshCw, Download, RotateCcw } from 'lucide-react';
import { NCButton, NCSecondaryButton } from '../../components/base';
import type { ColDef } from 'ag-grid-community';
import type { NCAnalyticsRecord } from '../../types/analytics.types';
import type { DateValue } from '../../components/base';
import { TextInputHeader, SelectInputHeader, DateInputHeader } from './components/AnalyticsHeaderComponents';

interface AnalyticsFilters {
  sampleId: string;
  clientName: string;
  category: string;
  type: string;
  sampleName: string;
  strain: string;
  dateCompleted: DateValue | null;
  lastModified: DateValue | null;
  testPackages: string;
  assays: string;
}

const Analytics = () => {
  const gridRef = useRef<AgGridReact<NCAnalyticsRecord>>(null);
  const { gridClassName } = useAGGridTheme();
  const [sidebarVisible, setSidebarVisible] = useState(false);
  
  // Filter state
  const [filters, setFilters] = useState<AnalyticsFilters>({
    sampleId: '',
    clientName: '',
    category: '',
    type: '',
    sampleName: '',
    strain: '',
    dateCompleted: null,
    lastModified: null,
    testPackages: '',
    assays: ''
  });

  // Sample data with all requested columns
  const rowData = useMemo(() => [
    {
      id: 1,
      sampleId: "24BTG21C0001",
      clientName: "Green Innovations",
      clientId: "AB1234",
      category: "Flower",
      type: "Sativa",
      sampleName: "Sunset Dream",
      strain: "Blue Dream x OG Kush",
      dateCompleted: "2025-07-15",
      lastModified: "2025-07-18",
      testPackages: "Potency Profile, Safety Panel",
      assays: "THC, CBD, CBG, CBN, Terpenes",
      totalCannabinoids: "24.3%",
      totalThc: "18.7%",
      totalCbd: "0.6%",
      cbn: "0.1%",
      cbg: "2.3%",
      cbc: "0.4%",
      cbdv: "0.2%",
      d9Thc: "18.6%",
      thca: "21.2%",
      thcv: "0.4%",
      totalTerpenes: "2.3%",
      myrcene: "0.3%",
      caryophyllene: "0.8%",
      terpinolene: "0.2%",
      limonene: "0.5%",
      pinene: "0.6%",
      linalool: "0.2%",
      sLimonene: "0.1%",
      moisture: "8.2%",
      moistureStatus: "Pass",
      pesticideStatus: "Pass",
      microbialsStatus: "Pass",
      solventsStatus: "Pass",
      homogeneityStatus: "Pass",
      waterActivityStatus: "Pass",
      metalsStatus: "Pass",
      mycotoxinsStatus: "Pass",
      foreignMatterStatus: "Pass",
      regulatorSampleNumber: "REG-001-2025",
      regulatorBatchNumber: "BATCH-ABC-123",
      regulatorManifestNumber: "MAN-2025-001"
    },
    {
      id: 2,
      sampleId: "24BTG21C0002",
      clientName: "Herbal Corp",
      clientId: "AB5678",
      category: "Oil",
      type: "Hybrid",
      sampleName: "Lemon Haze",
      strain: "Lemon Skunk x Silver Haze",
      dateCompleted: "2025-07-13",
      lastModified: "2025-07-15",
      testPackages: "Full Spectrum Test",
      assays: "THC, CBD, CBN, Safety Panel",
      totalCannabinoids: "21.9%",
      totalThc: "16.3%",
      totalCbd: "1.2%",
      cbn: "0.3%",
      cbg: "1.8%",
      cbc: "0.2%",
      cbdv: "0.2%",
      d9Thc: "16.1%",
      thca: "18.5%",
      thcv: "0.5%",
      totalTerpenes: "1.9%",
      myrcene: "0.2%",
      caryophyllene: "0.6%",
      terpinolene: "0.3%",
      limonene: "0.4%",
      pinene: "0.5%",
      linalool: "0.3%",
      sLimonene: "0.05%",
      moisture: "7.8%",
      moistureStatus: "Pass",
      pesticideStatus: "Fail",
      microbialsStatus: "Pass",
      solventsStatus: "Pass",
      homogeneityStatus: "Pass",
      waterActivityStatus: "Pass",
      metalsStatus: "Pass",
      mycotoxinsStatus: "Pass",
      foreignMatterStatus: "Pass",
      regulatorSampleNumber: "REG-002-2025",
      regulatorBatchNumber: "BATCH-XYZ-456",
      regulatorManifestNumber: "MAN-2025-002"
    }
  ], []);

  // All requested column definitions with custom header components
  const columnDefs = useMemo<ColDef<NCAnalyticsRecord>[]>(() => [
    // Core identification columns - Custom Header Components
    { 
      field: 'sampleId', 
      headerName: 'Sample ID', 
      width: 170, 
      pinned: 'left',
      headerHeight: 80,
      headerComponent: TextInputHeader,
      headerComponentParams: {
        filterValue: filters.sampleId,
        onFilterChange: (value: string) => handleFilterChange('sampleId', value),
        placeholder: 'Search sample ID...'
      }
    },
    { 
      field: 'clientName', 
      headerName: 'Client Name', 
      width: 190,
      headerHeight: 80,
      headerComponent: TextInputHeader,
      headerComponentParams: {
        filterValue: filters.clientName,
        onFilterChange: (value: string) => handleFilterChange('clientName', value),
        placeholder: 'Search client...'
      }
    },
    { field: 'clientId', headerName: 'Client ID', width: 110 },
    { 
      field: 'category', 
      headerName: 'Category', 
      width: 120,
      headerHeight: 80,
      headerComponent: SelectInputHeader,
      headerComponentParams: {
        filterValue: filters.category,
        onFilterChange: (value: string) => handleFilterChange('category', value),
        options: [
          { key: 'Flower', label: 'Flower' },
          { key: 'Oil', label: 'Oil' },
          { key: 'Concentrate', label: 'Concentrate' },
          { key: 'Edible', label: 'Edible' },
          { key: 'Topical', label: 'Topical' }
        ]
      }
    },
    { 
      field: 'type', 
      headerName: 'Type', 
      width: 120,
      headerHeight: 80,
      headerComponent: SelectInputHeader,
      headerComponentParams: {
        filterValue: filters.type,
        onFilterChange: (value: string) => handleFilterChange('type', value),
        options: [
          { key: 'Sativa', label: 'Sativa' },
          { key: 'Indica', label: 'Indica' },
          { key: 'Hybrid', label: 'Hybrid' }
        ]
      }
    },
    { 
      field: 'sampleName', 
      headerName: 'Sample Name', 
      width: 220,
      headerHeight: 80,
      headerComponent: TextInputHeader,
      headerComponentParams: {
        filterValue: filters.sampleName,
        onFilterChange: (value: string) => handleFilterChange('sampleName', value),
        placeholder: 'Search name...'
      }
    },
    { 
      field: 'strain', 
      headerName: 'Strain', 
      width: 220,
      headerHeight: 80,
      headerComponent: TextInputHeader,
      headerComponentParams: {
        filterValue: filters.strain,
        onFilterChange: (value: string) => handleFilterChange('strain', value),
        placeholder: 'Search strain...'
      }
    },
    
    // Date columns - Custom Header Components
    { 
      field: 'dateCompleted', 
      headerName: 'Date Completed', 
      width: 150,
      headerHeight: 80,
      headerComponent: DateInputHeader,
      headerComponentParams: {
        filterValue: filters.dateCompleted,
        onFilterChange: (value: DateValue | null) => handleFilterChange('dateCompleted', value)
      }
    },
    { 
      field: 'lastModified', 
      headerName: 'Last Modified', 
      width: 150,
      headerHeight: 80,
      headerComponent: DateInputHeader,
      headerComponentParams: {
        filterValue: filters.lastModified,
        onFilterChange: (value: DateValue | null) => handleFilterChange('lastModified', value)
      }
    },
    
    // Test information - Custom Header Components
    { 
      field: 'testPackages', 
      headerName: 'Test Packages', 
      width: 180,
      headerHeight: 80,
      headerComponent: TextInputHeader,
      headerComponentParams: {
        filterValue: filters.testPackages,
        onFilterChange: (value: string) => handleFilterChange('testPackages', value),
        placeholder: 'Search packages...'
      }
    },
    { 
      field: 'assays', 
      headerName: 'Assays', 
      width: 250,
      headerHeight: 80,
      headerComponent: TextInputHeader,
      headerComponentParams: {
        filterValue: filters.assays,
        onFilterChange: (value: string) => handleFilterChange('assays', value),
        placeholder: 'Search assays...'
      }
    },
    
    // Cannabinoid columns
    { field: 'totalCannabinoids', headerName: 'Total Cannabinoids', width: 170 },
    { field: 'totalThc', headerName: 'Total THC', width: 90 },
    { field: 'totalCbd', headerName: 'Total CBD', width: 90 },
    { field: 'cbn', headerName: 'CBN', width: 80 },
    { field: 'cbg', headerName: 'CBG', width: 80 },
    { field: 'cbc', headerName: 'CBC', width: 80 },
    { field: 'cbdv', headerName: 'CBDV', width: 80 },
    { field: 'd9Thc', headerName: 'D9 THC', width: 90 },
    { field: 'thca', headerName: 'THCA', width: 85 },
    { field: 'thcv', headerName: 'THCV', width: 85 },
    
    // Terpene columns
    { field: 'totalTerpenes', headerName: 'Total Terpenes', width: 150 },
    { field: 'myrcene', headerName: 'Myrcene', width: 90 },
    { field: 'caryophyllene', headerName: 'Caryophyllene', width: 130 },
    { field: 'terpinolene', headerName: 'Terpinolene', width: 100 },
    { field: 'limonene', headerName: 'Limonene', width: 100 },
    { field: 'pinene', headerName: 'Pinene', width: 90 },
    { field: 'linalool', headerName: 'Linalool', width: 90 },
    { field: 'sLimonene', headerName: 'S(-) Limonene', width: 135 },
    
    // Physical test columns
    { field: 'moisture', headerName: 'Moisture', width: 95 },
    { field: 'moistureStatus', headerName: 'Moisture Status', width: 125 },
    
    // Safety status columns
    { field: 'pesticideStatus', headerName: 'Pesticide Status', width: 125 },
    { field: 'microbialsStatus', headerName: 'Microbials Status', width: 130 },
    { field: 'solventsStatus', headerName: 'Solvents Status', width: 125 },
    { field: 'homogeneityStatus', headerName: 'Homogeneity Status', width: 140 },
    { field: 'waterActivityStatus', headerName: 'Water Activity Status', width: 150 },
    { field: 'metalsStatus', headerName: 'Metals Status', width: 115 },
    { field: 'mycotoxinsStatus', headerName: 'Mycotoxins Status', width: 130 },
    { field: 'foreignMatterStatus', headerName: 'Foreign Matter Status', width: 150 },
    
    // Regulatory columns
    { field: 'regulatorSampleNumber', headerName: 'Regulator Sample #', width: 190 },
    { field: 'regulatorBatchNumber', headerName: 'Regulator Batch #', width: 180 },
    { field: 'regulatorManifestNumber', headerName: 'Regulator Manifest #', width: 200 }
  ], [filters]);

  const defaultColDef = useMemo(() => ({
    sortable: true,
    filter: true,
    resizable: true,
  }), []);


  // Sidebar configuration for filters
  const sideBar = useMemo<SideBarDef>(() => ({
    toolPanels: [
      {
        id: 'filters',
        labelDefault: 'Filters',
        labelKey: 'filters',
        iconKey: 'filter',
        toolPanel: 'agFiltersToolPanel',
        minWidth: 200,
        width: 280,
        maxWidth: 400,
      },
      {
        id: 'columns',
        labelDefault: 'Columns',
        labelKey: 'columns',
        iconKey: 'columns',
        toolPanel: 'agColumnsToolPanel',
        minWidth: 200,
        width: 250,
        maxWidth: 350,
      },
    ],
    defaultToolPanel: 'filters',
    hiddenByDefault: !sidebarVisible,
    position: 'left',
  }), [sidebarVisible]);

  const getRowId = useCallback((params: { data: NCAnalyticsRecord }) => String(params.data.id), []);

  // Filter handlers
  const handleFilterChange = useCallback((field: keyof AnalyticsFilters, value: any) => {
    setFilters(prev => ({
      ...prev,
      [field]: value
    }));
  }, []);

  const handleResetFilters = useCallback(() => {
    setFilters({
      sampleId: '',
      clientName: '',
      category: '',
      type: '',
      sampleName: '',
      strain: '',
      dateCompleted: null,
      lastModified: null,
      testPackages: '',
      assays: ''
    });
  }, []);

  // Handler functions
  const handleToggleFilters = useCallback(() => {
    setSidebarVisible(!sidebarVisible);
    setTimeout(() => {
      gridRef.current?.api?.setSideBarVisible(!sidebarVisible);
    }, 100);
  }, [sidebarVisible]);

  const handleRefresh = useCallback(() => {
    // In a real implementation, this would refresh the server data
    console.log('Refreshing analytics data...');
  }, []);

  const handleExport = useCallback(() => {
    gridRef.current?.api?.exportDataAsCsv({
      fileName: `analytics-export-${new Date().toISOString().split('T')[0]}.csv`,
    });
  }, []);

  return (
    <div className="flex flex-col h-full">
      {/* Header with Filter Controls */}
      <div className="flex items-center justify-between p-4 bg-content1 border-b border-divider">
        <div>
          <h1 className="text-xl font-semibold text-foreground">Analytics Summary</h1>
          <p className="text-sm text-default-500">Comprehensive test results and analysis data</p>
        </div>
        
        <div className="flex items-center gap-2">
          {/* Reset Filters Button */}
          <NCButton
            variant="light" 
            size="sm"
            startContent={<RotateCcw className="w-4 h-4" />}
            onPress={handleResetFilters}
            className="text-default-600 hover:text-default-800"
          >
            Reset Filters
          </NCButton>
          
          {/* Toggle AG-Grid Filters Button */}
          <NCSecondaryButton
            size="sm"
            onPress={handleToggleFilters}
            startContent={<Filter className="w-4 h-4" />}
            variant={sidebarVisible ? "solid" : "bordered"}
          >
            {sidebarVisible ? 'Hide Grid Filters' : 'Show Grid Filters'}
          </NCSecondaryButton>
          
          {/* Refresh Button */}
          <NCSecondaryButton
            size="sm"
            onPress={handleRefresh}
            startContent={<RefreshCw className="w-4 h-4" />}
          >
            Refresh
          </NCSecondaryButton>
          
          {/* Export Button */}
          <NCButton
            size="sm"
            color="primary"
            onPress={handleExport}
            startContent={<Download className="w-4 h-4" />}
          >
            Export CSV
          </NCButton>
        </div>
      </div>
      
      {/* Grid Container */}
      <div className="flex-1 overflow-hidden">
        <div style={{ height: '100%', width: '100%' }} className={`${gridClassName} analytics-grid`}>
          <AgGridReact
            ref={gridRef}
            theme="legacy"
            rowData={rowData}
            columnDefs={columnDefs}
            defaultColDef={defaultColDef}
            sideBar={sideBar}
            animateRows={true}
            getRowId={getRowId}
            domLayout="normal"
            enableRangeSelection={true}
            suppressMenuHide={false}
            allowContextMenuWithControlKey={true}
          />
        </div>
      </div>
    </div>
  );
};

export default Analytics;