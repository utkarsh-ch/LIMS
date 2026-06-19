import React, { useState, useMemo, useRef, useCallback } from 'react';
import { AgGridReact } from 'ag-grid-react';
import { ColDef } from 'ag-grid-community';
import { NCButton, NCCard, NCCardHeader, NCCardBody } from '../../../components/base';
import { EditPackageModal } from './EditPackageModal';
import { Pencil } from 'lucide-react';

interface MenuPackage {
  id: string;
  name: string;
  description: string;
  price: string;
  category: string;
  tests: string;
  minSize: string;
  compliance: string;
  status: string;
}

interface MenuTabProps {}

export const MenuTab: React.FC<MenuTabProps> = () => {
  const gridRef = useRef<AgGridReact<MenuPackage>>(null);
  const [modalOpen, setModalOpen] = useState(false);
  const [selectedPackage, setSelectedPackage] = useState<MenuPackage | null>(null);

  // Sample data - replace with actual data from API
  const [packages] = useState<MenuPackage[]>([
    { 
      id: '1', 
      name: 'Basic Testing Package', 
      description: 'Standard potency testing', 
      price: '$99.00', 
      category: 'Potency', 
      tests: 'THC, CBD', 
      minSize: '1g', 
      compliance: 'State', 
      status: 'Active' 
    },
    { 
      id: '2', 
      name: 'Premium Testing Package', 
      description: 'Full panel testing with terpenes', 
      price: '$199.00', 
      category: 'Full Panel', 
      tests: 'Potency, Terpenes, Pesticides', 
      minSize: '2g', 
      compliance: 'State + Federal', 
      status: 'Active' 
    },
    { 
      id: '3', 
      name: 'Express Testing', 
      description: 'Fast turnaround testing', 
      price: '$149.00', 
      category: 'Express', 
      tests: 'THC, CBD, Moisture', 
      minSize: '1g', 
      compliance: 'State', 
      status: 'Inactive' 
    },
    { 
      id: '4', 
      name: 'Compliance Package', 
      description: 'Complete compliance testing suite', 
      price: '$299.00', 
      category: 'Compliance', 
      tests: 'Full Panel + Microbials', 
      minSize: '3g', 
      compliance: 'State + Federal + Local', 
      status: 'Active' 
    },
  ]);


  const handleEdit = (packageData: MenuPackage) => {
    setSelectedPackage(packageData);
    setModalOpen(true);
  };

  const handleSave = (data: any) => {
    console.log('Saving package data:', data);
    // TODO: API call to save data
    setModalOpen(false);
  };

  const handleAddPackage = () => {
    setSelectedPackage(null);
    setModalOpen(true);
  };

  // Column definitions for AG-Grid
  const columnDefs = useMemo<ColDef<MenuPackage>[]>(() => [
    { 
      field: 'name', 
      headerName: 'Name', 
      flex: 1,
      minWidth: 150,
      cellClass: 'font-medium'
    },
    { 
      field: 'description', 
      headerName: 'Description', 
      flex: 1.5,
      minWidth: 200,
      cellClass: 'text-default-600'
    },
    { 
      field: 'price', 
      headerName: 'Price', 
      flex: 0.6,
      minWidth: 100,
      cellClass: 'font-medium'
    },
    { 
      field: 'category', 
      headerName: 'Category', 
      flex: 0.8,
      minWidth: 110
    },
    { 
      field: 'tests', 
      headerName: 'Tests', 
      flex: 1.2,
      minWidth: 150
    },
    { 
      field: 'minSize', 
      headerName: 'Min Size', 
      flex: 0.6,
      minWidth: 90
    },
    { 
      field: 'compliance', 
      headerName: 'Compliance', 
      flex: 1,
      minWidth: 130
    },
    { 
      field: 'status', 
      headerName: 'Status', 
      flex: 0.7,
      minWidth: 100,
      cellRenderer: (params: any) => {
        const isActive = params.value === 'Active';
        return (
          <span className={`text-sm font-medium ${
            isActive ? 'text-success' : 'text-default-400'
          }`}>
            {params.value}
          </span>
        );
      }
    },
    { 
      headerName: 'Edit', 
      flex: 0.6,
      minWidth: 100,
      cellRenderer: (params: any) => (
        <NCButton
          size="sm"
          variant="flat"
          onPress={() => handleEdit(params.data)}
          startContent={<Pencil className="w-3 h-3" />}
        >
          Edit
        </NCButton>
      ),
      suppressSorting: true,
      suppressFilter: true
    }
  ], []);

  const defaultColDef = useMemo(() => ({
    sortable: true,
    filter: true,
    resizable: true,
  }), []);

  const getRowId = useCallback((params: { data: MenuPackage }) => params.data.id, []);

  return (
    <>
      <div className="h-fit bg-transparent">
        <NCCard>
          <NCCardHeader>
            <div className="flex justify-between items-center w-full">
              <h3 className="text-lg font-semibold text-foreground">Laboratory Menu</h3>
              <NCButton
                onPress={handleAddPackage}
                className="bg-lime-200 hover:bg-lime-300 text-gray-800 font-medium"
              >
                Add New Package
              </NCButton>
            </div>
          </NCCardHeader>
          <NCCardBody>

            {/* Packages AG-Grid */}
            <div className="h-96 w-full border border-divider rounded-lg overflow-hidden">
              <div className="ag-theme-quartz h-full w-full">
                <AgGridReact<MenuPackage>
                  ref={gridRef}
                  rowData={packages}
                  columnDefs={columnDefs}
                  defaultColDef={defaultColDef}
                  getRowId={getRowId}
                  animateRows={true}
                  suppressMenuHide={false}
                  enableRangeSelection={false}
                  domLayout="normal"
                  rowSelection="single"
                  noRowsOverlayComponent={() => (
                    <div className="flex items-center justify-center h-full">
                      <span className="text-default-500 text-sm">No packages available.</span>
                    </div>
                  )}
                />
              </div>
            </div>
          </NCCardBody>
        </NCCard>
      </div>

      {/* Modals */}
      <EditPackageModal
        isOpen={modalOpen}
        onClose={() => setModalOpen(false)}
        onSave={handleSave}
        packageData={selectedPackage}
      />
    </>
  );
};