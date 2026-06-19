import React, { useState, useMemo, useRef, useCallback } from 'react';
import { FilePlus, Edit, X } from 'lucide-react';
import { AgGridReact } from 'ag-grid-react';
import { ColDef } from 'ag-grid-community';
import { NCButton, NCCard, NCCardHeader, NCCardBody } from '../../../components/base';
import { LicenseModal } from './LicenseModal';

interface License {
  id: string;
  nickname: string;
  licenseNumber: string;
  designation: string;
  type: string;
}

interface LicensesTabProps {}

export const LicensesTab: React.FC<LicensesTabProps> = () => {
  const gridRef = useRef<AgGridReact<License>>(null);
  const [licenses, setLicenses] = useState<License[]>([
    {
      id: '1',
      nickname: 'Testing Lab',
      licenseNumber: 'MMCP-L00010',
      designation: 'Medical',
      type: 'Testing'
    },
    {
      id: '2',
      nickname: 'Ohio Dual Use',
      licenseNumber: 'CCL000014-00',
      designation: 'Adult Use',
      type: 'Testing'
    }
  ]);

  const [modalOpen, setModalOpen] = useState(false);
  const [modalMode, setModalMode] = useState<'add' | 'edit'>('add');
  const [selectedLicense, setSelectedLicense] = useState<License | null>(null);

  const handleAddLicense = () => {
    setModalMode('add');
    setSelectedLicense(null);
    setModalOpen(true);
  };

  const handleEditLicense = (license: License) => {
    setModalMode('edit');
    setSelectedLicense(license);
    setModalOpen(true);
  };

  const handleDeleteLicense = (licenseId: string) => {
    if (window.confirm('Are you sure you want to delete this license?')) {
      setLicenses(licenses.filter(l => l.id !== licenseId));
    }
  };

  const handleSaveLicense = (data: { nickname: string; licenseNumber: string; designation: string; type: string }) => {
    if (modalMode === 'add') {
      const newLicense: License = {
        id: Date.now().toString(),
        ...data
      };
      setLicenses([...licenses, newLicense]);
    } else if (modalMode === 'edit' && selectedLicense) {
      setLicenses(licenses.map(l => 
        l.id === selectedLicense.id ? { ...l, ...data } : l
      ));
    }
    setModalOpen(false);
  };

  // Column definitions for AG-Grid
  const columnDefs = useMemo<ColDef<License>[]>(() => [
    { 
      field: 'nickname', 
      headerName: 'Nickname', 
      flex: 1,
      minWidth: 150,
      cellClass: 'font-medium text-foreground'
    },
    { 
      field: 'licenseNumber', 
      headerName: 'License Number', 
      flex: 1.2,
      minWidth: 180,
      cellClass: 'font-mono text-foreground'
    },
    { 
      field: 'designation', 
      headerName: 'Designation', 
      flex: 0.8,
      minWidth: 120,
      cellClass: 'text-foreground'
    },
    { 
      field: 'type', 
      headerName: 'License Type', 
      flex: 0.8,
      minWidth: 120,
      cellClass: 'text-foreground'
    },
    { 
      headerName: 'Actions', 
      flex: 1,
      minWidth: 200,
      cellRenderer: (params: any) => {
        const license = params.data as License;
        return (
          <div className="flex gap-2">
            <NCButton
              size="sm"
              variant="flat"
              onPress={() => handleEditLicense(license)}
              startContent={<Edit className="w-3 h-3" />}
              className="bg-default-100 hover:bg-default-200 text-default-700 dark:bg-default/20 dark:text-default-500 dark:hover:bg-default/30"
            >
              Edit
            </NCButton>
            <NCButton
              size="sm"
              variant="bordered"
              color="danger"
              onPress={() => handleDeleteLicense(license.id)}
              startContent={<X className="w-3 h-3" />}
              className="border-danger text-danger hover:bg-danger hover:text-danger-foreground"
            >
              Remove
            </NCButton>
          </div>
        );
      },
      suppressSorting: true,
      suppressFilter: true
    }
  ], [licenses]);

  const defaultColDef = useMemo(() => ({
    sortable: true,
    filter: true,
    resizable: true,
  }), []);

  const getRowId = useCallback((params: { data: License }) => params.data.id, []);

  return (
    <div className="h-fit bg-transparent">
      <NCCard>
        <NCCardHeader>
          <div className="flex justify-between items-center w-full">
            <h3 className="text-lg font-semibold text-foreground">Team Licenses</h3>
            <NCButton
              onPress={handleAddLicense}
              endContent={<FilePlus className="w-4 h-4" />}
              className="bg-lime-200 hover:bg-lime-300 text-gray-800 font-medium"
            >
              Add New License
            </NCButton>
          </div>
        </NCCardHeader>
        <NCCardBody>

            {/* Licenses AG-Grid */}
            <div className="h-80 w-full border border-divider rounded-lg overflow-hidden">
              <div className="ag-theme-quartz h-full w-full [&_.ag-row]:py-3 [&_.ag-cell]:flex [&_.ag-cell]:items-center [&_.ag-cell]:justify-center">
                <AgGridReact<License>
                  ref={gridRef}
                  rowData={licenses}
                  columnDefs={columnDefs}
                  defaultColDef={defaultColDef}
                  getRowId={getRowId}
                  animateRows={true}
                  rowHeight={60}
                  suppressMenuHide={false}
                  enableRangeSelection={false}
                  domLayout="normal"
                  rowSelection="single"
                  suppressHorizontalScroll={false}
                  noRowsOverlayComponent={() => (
                    <div className="flex items-center justify-center h-full">
                      <span className="text-default-500 text-sm">
                        No licenses configured. Click "Add New License" to get started.
                      </span>
                    </div>
                  )}
                />
              </div>
            </div>
        </NCCardBody>
      </NCCard>

      {/* License Modal */}
      <LicenseModal
        isOpen={modalOpen}
        onClose={() => setModalOpen(false)}
        onSave={handleSaveLicense}
        licenseData={selectedLicense}
        mode={modalMode}
      />
    </div>
  );
};