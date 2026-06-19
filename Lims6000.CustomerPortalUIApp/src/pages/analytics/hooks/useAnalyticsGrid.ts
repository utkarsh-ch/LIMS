import { useRef, useCallback } from 'react';
import { AgGridReact } from 'ag-grid-react';
import { GridReadyEvent } from 'ag-grid-community';
import { useAGGridTheme } from '../../../hooks/useAGGridTheme';
import type { NCAnalyticsRecord } from '../../../types/analytics.types';

export const useAnalyticsGrid = () => {
  const gridRef = useRef<AgGridReact<NCAnalyticsRecord>>(null);
  
  // Use shared AG-Grid theme hook for consistent styling
  const { gridClassName, sideBar, containerStyle } = useAGGridTheme();

  // Grid ready handler - no params needed
  const onGridReady = useCallback((_params: GridReadyEvent) => {
    // Grid ready logic can be passed as prop if needed
  }, []);

  // Get row ID
  const getRowId = useCallback((params: { data: NCAnalyticsRecord }) => String(params.data.id), []);

  // Handle export functionality
  const handleExport = useCallback(() => {
    gridRef.current?.api?.exportDataAsCsv({
      fileName: `analytics-export-${new Date().toISOString().split('T')[0]}.csv`,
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

  // Handle quick filter
  const handleQuickFilter = useCallback((value: string) => {
    gridRef.current?.api?.setGridOption('quickFilterText', value);
  }, []);

  return {
    // Refs
    gridRef,

    // State
    containerStyle,
    gridClassName,
    sideBar,

    // Handlers
    onGridReady,
    getRowId,
    handleExport,
    handleRefresh,
    handleToggleFilters,
    handleQuickFilter,
  };
};