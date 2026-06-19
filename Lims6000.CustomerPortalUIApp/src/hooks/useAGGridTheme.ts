import { useMemo } from 'react';
import { SideBarDef } from 'ag-grid-community';
import { useTheme } from '../contexts/ThemeContext';

/**
 * Shared AG-Grid theme hook that provides consistent theming across all grids
 * Uses legacy CSS class approach which is most reliable
 */
export const useAGGridTheme = () => {
  const { theme } = useTheme();

  // Use legacy CSS class approach with Alpine theme variants
  const gridClassName = useMemo(() => {
    return theme === 'dark' ? 'ag-theme-alpine-dark' : 'ag-theme-alpine';
  }, [theme]);

  // Standard sidebar configuration for all grids
  const sideBar = useMemo<SideBarDef>(() => ({
    toolPanels: [
      {
        id: 'filters',
        labelDefault: 'Filters',
        labelKey: 'filters',
        iconKey: 'filter',
        toolPanel: 'agFiltersToolPanel',
        minWidth: 180,
        width: 250,
        maxWidth: 400,
      },
      {
        id: 'columns',
        labelDefault: 'Columns',
        labelKey: 'columns',
        iconKey: 'columns',
        toolPanel: 'agColumnsToolPanel',
      },
    ],
    defaultToolPanel: 'filters',
    hiddenByDefault: false,
    position: 'left',
  }), []);

  // Standard container style for all grids
  const containerStyle = useMemo(() => ({ 
    width: '100%', 
    height: '100%' 
  }), []);

  return {
    gridClassName,
    sideBar,
    containerStyle,
  };
};