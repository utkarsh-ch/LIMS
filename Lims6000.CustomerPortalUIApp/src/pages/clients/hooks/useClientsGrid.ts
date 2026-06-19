import { useRef, useMemo, useCallback, useState } from 'react';
import { AgGridReact } from 'ag-grid-react';
import { useAGGridTheme } from '../../../hooks/useAGGridTheme';
import type { Client } from '../components/ClientsGrid';

export const useClientsGrid = () => {
  const gridRef = useRef<AgGridReact<Client>>(null);
  
  // Use shared AG-Grid theme hook for consistent styling
  const { gridClassName } = useAGGridTheme();
  
  // Search and filtering state
  const [searchQuery, setSearchQuery] = useState('');
  
  // Mock data - in a real app, this would come from an API
  const mockClients: Client[] = useMemo(() => [
    { 
      id: 1, 
      name: 'Ohio Processing Plant', 
      openOrders: 2, 
      completedOrders: 268, 
      lastActivity: '4 hours ago',
      email: 'info@ohioprocessing.com',
      phone: '(614) 555-0123',
      contactAddress: '1234 Industrial Blvd, Columbus, OH 43215',
      pickupAddress: '1234 Industrial Blvd, Columbus, OH 43215',
    },
    { 
      id: 2, 
      name: 'Riviera Creek Holdings, LLC', 
      openOrders: 1, 
      completedOrders: 114, 
      lastActivity: '4 hours ago',
      email: 'kate@greenleafohio.com',
      phone: '(440) 221-8128',
      contactAddress: '15335 Madison Rd. Middlefield, OH 44062',
      pickupAddress: '15335 Madison Rd. Middlefield, OH 44062',
      teamMembers: [
        { id: 1, name: 'Daniel Kessler', email: 'dkessler@rivieracreek.com', role: 'Owner' },
        { id: 2, name: 'Kaitlyn Rasmussen', email: 'krasmussen@rivieracreek.com', role: 'Admin' },
        { id: 3, name: 'Sam Brenkus', role: 'User' },
        { id: 4, name: 'Joey Bernron', role: 'User' },
        { id: 5, name: 'AJ Thomas', role: 'User' },
        { id: 6, name: 'Christian Walker', role: 'User' },
        { id: 7, name: 'Elizabeth Jorge', role: 'Viewer' },
        { id: 8, name: 'Jacob Brady', role: 'User', status: 'pending' },
      ],
      licenses: [
        { id: 1, name: 'Ohio Cultivation License', number: 'MMCPP00015', type: 'Other' },
        { id: 2, name: 'Ohio Processor License', number: 'MMCPP00024', type: 'Processing' },
      ],
      recentOrders: [
        { id: '2401NCTL0131', sampleCount: 9, status: 'In Progress' },
        { id: '2401NCTL0130', sampleCount: 4, status: 'In Progress' },
        { id: '2401NCTL0064', sampleCount: 1, status: 'Completed' },
        { id: '2401NCTL0063', sampleCount: 10, status: 'Completed' },
        { id: '2401NCTL0028', sampleCount: 20, status: 'Completed' },
      ],
      notes: [
        { id: 1, date: '11/21/23', content: 'This is an example of a note' },
      ]
    },
    { id: 3, name: 'Green Investment Partners', openOrders: 10, completedOrders: 213, lastActivity: '4 hours ago' },
    { id: 4, name: 'Buckeye Relief', openOrders: 3, completedOrders: 89, lastActivity: '6 hours ago' },
    { id: 5, name: 'Klutch Cannabis', openOrders: 5, completedOrders: 156, lastActivity: '8 hours ago' },
    { id: 6, name: 'Standard Wellness', openOrders: 2, completedOrders: 98, lastActivity: '1 day ago' },
    { id: 7, name: 'PharmaCann Ohio', openOrders: 7, completedOrders: 203, lastActivity: '2 days ago' },
    { id: 8, name: 'Ancient Roots', openOrders: 1, completedOrders: 67, lastActivity: '3 days ago' },
  ], []);
  
  // Filtered data based on search
  const filteredClients = useMemo(() => {
    if (!searchQuery.trim()) {
      return mockClients;
    }
    return mockClients.filter(client =>
      client.name.toLowerCase().includes(searchQuery.toLowerCase())
    );
  }, [mockClients, searchQuery]);

  // Grid ready handler - NO auto-sizing to prevent dancing
  const onGridReady = useCallback(() => {
    // Don't auto-size - use exact fixed column widths to prevent any shifting
    // params.api.sizeColumnsToFit();
  }, []);

  // Quick filter for search functionality
  const handleSearch = useCallback((query: string) => {
    setSearchQuery(query);
    // Also apply AG-Grid's quick filter for additional filtering
    if (gridRef.current?.api) {
      gridRef.current.api.setGridOption('quickFilterText', query);
    }
  }, []);

  // Export functionality
  const handleExport = useCallback(() => {
    gridRef.current?.api?.exportDataAsCsv({
      fileName: `clients-export-${new Date().toISOString().split('T')[0]}.csv`,
    });
  }, []);

  // Fixed container style to eliminate all dancing - exact width for columns
  const clientsContainerStyle = useMemo(() => ({ 
    width: '1010px', 
    height: '100%',
    minWidth: '1010px',
    maxWidth: '1010px'
  }), []);

  return {
    // Refs
    gridRef,

    // State
    searchQuery,
    filteredClients,
    containerStyle: clientsContainerStyle,
    gridClassName,

    // Handlers
    onGridReady,
    handleSearch,
    handleExport,
  };
};