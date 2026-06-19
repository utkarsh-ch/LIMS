import React, { useState, useMemo, useRef, useCallback } from 'react';
import { FilePlus, Trash2 } from 'lucide-react';
import { AgGridReact } from 'ag-grid-react';
import { ColDef } from 'ag-grid-community';
import { NCButton, NCCard, NCCardHeader, NCCardBody } from '../../../components/base';
import { RegulatorCredentialModal } from './RegulatorCredentialModal';

interface RegulatorCredential {
  id: string;
  displayInfo: string;
  key: string;
}

interface RegulatorsTabProps {}

export const RegulatorsTab: React.FC<RegulatorsTabProps> = () => {
  const gridRef = useRef<AgGridReact<RegulatorCredential>>(null);
  const [credentials, setCredentials] = useState<RegulatorCredential[]>([
    {
      id: '1',
      displayInfo: 'North Coast Testing Laboratories, LLC(MMCPL00010)',
      key: '**********zweEU5Fp'
    },
    {
      id: '2',
      displayInfo: 'Dan Morrison Dual Use: North Coast Testing Laboratories, LLC(MMCPL00010)',
      key: '**********WlVGjepA'
    },
    {
      id: '3',
      displayInfo: 'Jess Bowersox: North Coast Testing Laboratories, LLC(MMCPL00010)',
      key: '**********mSAxuUc0'
    },
    {
      id: '4',
      displayInfo: 'Adam Scavone: North Coast Testing Laboratories, LLC(MMCPL00010)',
      key: '**********MJw0-977'
    },
    {
      id: '5',
      displayInfo: 'Brittany Polak – Dual Use: North Coast Testing Laboratories, LLC(MMCPL00010)',
      key: '**********rUslTft'
    },
    {
      id: '6',
      displayInfo: 'Nick Szabo – Dual Use: North Coast Testing Laboratories, LLC(MMCPL00010)',
      key: '**********F2EUrR6T'
    }
  ]);

  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingCredential, setEditingCredential] = useState<RegulatorCredential | null>(null);

  const handleAddCredential = () => {
    setEditingCredential(null);
    setIsModalOpen(true);
  };

  const handleSaveCredential = (data: any) => {
    const newCredential: RegulatorCredential = {
      id: Date.now().toString(),
      displayInfo: `${data.displayName}: ${data.licenseNumber}`,
      key: `**********${Math.random().toString(36).substr(2, 8)}`
    };
    setCredentials([...credentials, newCredential]);
    console.log('Added new credential:', newCredential);
    // TODO: API call to save credential
  };

  const handleRemoveCredential = (credentialId: string) => {
    if (window.confirm('Are you sure you want to remove this regulator credential?')) {
      setCredentials(credentials.filter(c => c.id !== credentialId));
      console.log('Removed credential:', credentialId);
      // TODO: API call to remove credential
    }
  };

  // Column definitions for AG-Grid
  const columnDefs = useMemo<ColDef<RegulatorCredential>[]>(() => [
    { 
      field: 'displayInfo', 
      headerName: 'Display Info', 
      flex: 2,
      minWidth: 300,
      cellClass: 'text-foreground'
    },
    { 
      field: 'key', 
      headerName: 'Key', 
      flex: 1,
      minWidth: 200,
      cellClass: 'font-mono text-default-600'
    },
    { 
      headerName: 'Action', 
      flex: 0.5,
      minWidth: 120,
      cellRenderer: (params: any) => {
        const credential = params.data as RegulatorCredential;
        return (
          <NCButton
            size="sm"
            variant="bordered"
            color="danger"
            onPress={() => handleRemoveCredential(credential.id)}
            startContent={<Trash2 className="w-3 h-3" />}
            className="border-danger text-danger hover:bg-danger hover:text-danger-foreground"
          >
            Remove
          </NCButton>
        );
      },
      suppressSorting: true,
      suppressFilter: true
    }
  ], [credentials]);

  const defaultColDef = useMemo(() => ({
    sortable: true,
    filter: true,
    resizable: true,
  }), []);

  const getRowId = useCallback((params: { data: RegulatorCredential }) => params.data.id, []);

  return (
    <div className="h-fit bg-transparent">
      <NCCard>
        <NCCardHeader>
          <div className="flex justify-between items-center w-full">
            <h3 className="text-lg font-semibold text-foreground">Regulators</h3>
            <NCButton
              onPress={handleAddCredential}
              endContent={<FilePlus className="w-4 h-4" />}
              className="bg-lime-200 hover:bg-lime-300 text-gray-800 font-medium"
            >
              Add New Regulator
            </NCButton>
          </div>
        </NCCardHeader>
        <NCCardBody>

          {/* Regulators AG-Grid */}
          <div className="h-80 w-full border border-divider rounded-lg overflow-hidden">
            <div className="ag-theme-quartz h-full w-full [&_.ag-row]:py-3 [&_.ag-cell]:flex [&_.ag-cell]:items-center">
              <AgGridReact<RegulatorCredential>
                ref={gridRef}
                rowData={credentials}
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
                      No regulator credentials configured. Click "Add New Regulator" to get started.
                    </span>
                  </div>
                )}
              />
            </div>
          </div>
        </NCCardBody>
      </NCCard>

      {/* Modal for adding/editing regulator credentials */}
      <RegulatorCredentialModal
        isOpen={isModalOpen}
        onClose={() => setIsModalOpen(false)}
        onSave={handleSaveCredential}
        credentialData={editingCredential ? {
          displayName: editingCredential.displayInfo,
          licenseNumber: '',
          apiKey: editingCredential.key,
          userType: ''
        } : null}
        mode={editingCredential ? 'edit' : 'add'}
      />
    </div>
  );
};