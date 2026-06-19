import { useRef, useMemo, useCallback } from 'react';
import { AgGridReact } from 'ag-grid-react';
import { GridReadyEvent } from 'ag-grid-community';
import { useAGGridTheme } from '../../../hooks/useAGGridTheme';
import { getColumnDefs, defaultColDef, getServerSideDatasource } from '../Samples.util';
import type { NCSample } from '../../../types/samples.types';
import { useSampleCategories } from '../queries/useSampleCategories';

export const useSamplesGrid = () => {
  const gridRef = useRef<AgGridReact<NCSample>>(null);
  const { data: categories } = useSampleCategories();
  
  // Use shared AG-Grid theme hook for consistent styling
  const { gridClassName, sideBar, containerStyle } = useAGGridTheme();

  // Memoize column definitions with categories data
  const columnDefs = useMemo(() => {
    return getColumnDefs(categories?.map(c => c.name) || []);
  }, [categories]);


  // Handle grid ready - set up server-side datasource
  const onGridReady = useCallback((params: GridReadyEvent) => {
    const datasource = getServerSideDatasource();
    params.api!.setGridOption('serverSideDatasource', datasource);
  }, []);

  // Get row ID
  const getRowId = useCallback((params: { data: NCSample }) => String(params.data.id), []);

  // Handle export functionality
  const handleExport = useCallback(() => {
    gridRef.current?.api?.exportDataAsCsv({
      fileName: `samples-export-${new Date().toISOString().split('T')[0]}.csv`,
    });
  }, []);

  // Handle refresh
  const handleRefresh = useCallback(() => {
    gridRef.current?.api?.refreshServerSide({ purge: true });
  }, []);

  // Handle toggle filters sidebar
  const handleToggleFilters = useCallback(() => {
    const api = gridRef.current?.api;
    if (api) {
      api.setSideBarVisible(!api.isSideBarVisible());
    }
  }, []);

  return {
    // Refs
    gridRef,

    // State
    columnDefs,
    defaultColDef,
    containerStyle,
    gridClassName,
    sideBar,

    // Handlers
    onGridReady,
    getRowId,
    handleExport,
    handleRefresh,
    handleToggleFilters,
  };
};
