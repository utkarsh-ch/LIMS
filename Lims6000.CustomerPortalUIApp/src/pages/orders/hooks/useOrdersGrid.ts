import { useRef, useMemo, useCallback } from 'react';
import { AgGridReact } from 'ag-grid-react';
import { GridReadyEvent } from 'ag-grid-community';
import { useAGGridTheme } from '../../../hooks/useAGGridTheme';
import { getClientColumnDefs, getLabColumnDefs, defaultColDef, getServerSideDatasource } from '../Orders.util';
import type { NCOrder } from '../../../types/orders.types';

export const useOrdersGrid = (isClientFacing: boolean = true) => {
  const gridRef = useRef<AgGridReact<NCOrder>>(null);
  
  // Use shared AG-Grid theme hook for consistent styling
  const { gridClassName, sideBar, containerStyle } = useAGGridTheme();
  
  const columnDefs = useMemo(() => {
    return isClientFacing ? getClientColumnDefs() : getLabColumnDefs();
  }, [isClientFacing]);

  const onGridReady = useCallback((params: GridReadyEvent) => {
    const datasource = getServerSideDatasource();
    params.api!.setGridOption('serverSideDatasource', datasource);
  }, []);

  const getRowId = useCallback((p: { data: NCOrder }) => String(p.data.id), []);

  const handleExport = useCallback(() => {
    gridRef.current?.api?.exportDataAsCsv({ fileName: `orders-export-${new Date().toISOString().split('T')[0]}.csv` });
  }, []);

  const handleRefresh = useCallback(() => {
    gridRef.current?.api?.refreshServerSide({ purge: true });
  }, []);

  const handleToggleFilters = useCallback(() => {
    const api = gridRef.current?.api;
    if (api) api.setSideBarVisible(!api.isSideBarVisible());
  }, []);

  const handleQuickFilter = useCallback((value: string) => {
    gridRef.current?.api?.setGridOption('quickFilterText', value);
  }, []);

  return {
    gridRef,
    columnDefs,
    defaultColDef,
    containerStyle,
    gridClassName,
    sideBar,
    onGridReady,
    getRowId,
    handleExport,
    handleRefresh,
    handleToggleFilters,
    handleQuickFilter,
  };
};
