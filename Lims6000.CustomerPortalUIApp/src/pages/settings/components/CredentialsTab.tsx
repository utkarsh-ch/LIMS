import React, { useState, useMemo, useRef, useCallback } from 'react';
import { FilePlus, X, ToggleLeft, ToggleRight } from 'lucide-react';
import { AgGridReact } from 'ag-grid-react';
import { ColDef } from 'ag-grid-community';
import { NCButton, NCCard, NCCardHeader, NCCardBody } from '../../../components/base';
import { ApiCredentialModal } from './ApiCredentialModal';

interface ApiCredential {
  id: string;
  name: string;
  apiKey: string;
  apiSecret: string;
  signingEnabled: boolean;
}

interface CredentialsTabProps {}

export const CredentialsTab: React.FC<CredentialsTabProps> = () => {
  const gridRef = useRef<AgGridReact<ApiCredential>>(null);
  const [credentials, setCredentials] = useState<ApiCredential[]>([
    {
      id: '1',
      name: 'Sheets Data Reporting',
      apiKey: 'ac11f963-3576-4a95-9220-e22019ab1fc4',
      apiSecret: 'aff93e1a-a503-429e-94a8-6d0f94c40578',
      signingEnabled: false
    },
    {
      id: '2',
      name: 'Dudley',
      apiKey: 'c7f6b7f6-cf4c-4d5a-92a9-f55711394717',
      apiSecret: '3a1bd7ef-8818-4f01-81da-7af77051e469',
      signingEnabled: false
    },
    {
      id: '3',
      name: 'LIMS5000',
      apiKey: '75a6a2d0-6757-433c-b299-d59f76ddbc83',
      apiSecret: '5fa8b816-a1b1-4a48-9642-92ab01fffb57',
      signingEnabled: false
    },
    {
      id: '4',
      name: 'Utkarsh',
      apiKey: '013a8bd-5040-487a-91fb-e43fb9eaf41f',
      apiSecret: '15bd5ae3-2491-4a25-8813-be2c4841fdfc',
      signingEnabled: false
    },
    {
      id: '5',
      name: 'Dan Morrison Dual Use Ohio',
      apiKey: 'b51e1e0f-e42d-4e61-9def-bd89da9c49d2',
      apiSecret: 'd2c16374-1540-4542-bebf-bfe1634c8749',
      signingEnabled: true
    },
    {
      id: '6',
      name: 'API Credentials',
      apiKey: '306f756a-4042-46e7-8352-4d6aac3a29d4',
      apiSecret: '96cc0cc2-cec8-4c55-a109-50585bb09616',
      signingEnabled: true
    }
  ]);

  const [isModalOpen, setIsModalOpen] = useState(false);
  const [isSaving, setIsSaving] = useState(false);

  const handleGenerateCredentials = () => {
    setIsModalOpen(true);
  };

  const handleSaveCredential = (data: { name: string }) => {
    // Generate new API keys
    const newCredential: ApiCredential = {
      id: Date.now().toString(),
      name: data.name,
      apiKey: crypto.randomUUID ? crypto.randomUUID() : `${Date.now()}-${Math.random().toString(36).substr(2, 9)}`,
      apiSecret: crypto.randomUUID ? crypto.randomUUID() : `${Date.now()}-${Math.random().toString(36).substr(2, 9)}`,
      signingEnabled: false
    };
    
    setCredentials([...credentials, newCredential]);
    setIsSaving(true);
    
    // Simulate saving
    setTimeout(() => {
      setIsSaving(false);
    }, 2000);
  };

  const handleRemoveCredential = (credentialId: string) => {
    if (window.confirm('Are you sure you want to remove this API credential? This action cannot be undone.')) {
      setCredentials(credentials.filter(c => c.id !== credentialId));
      setIsSaving(true);
      
      // Simulate saving
      setTimeout(() => {
        setIsSaving(false);
      }, 2000);
    }
  };

  const handleToggleSigning = (credentialId: string) => {
    setCredentials(credentials.map(c => 
      c.id === credentialId 
        ? { ...c, signingEnabled: !c.signingEnabled }
        : c
    ));
    setIsSaving(true);
    
    // Simulate saving
    setTimeout(() => {
      setIsSaving(false);
    }, 2000);
  };

  // Column definitions for AG-Grid
  const columnDefs = useMemo<ColDef<ApiCredential>[]>(() => [
    { 
      field: 'name', 
      headerName: 'Name', 
      flex: 1,
      minWidth: 180,
      cellClass: 'font-medium text-foreground'
    },
    { 
      field: 'apiKey', 
      headerName: 'API Key', 
      flex: 1.5,
      minWidth: 250,
      cellClass: 'font-mono text-default-600'
    },
    { 
      field: 'apiSecret', 
      headerName: 'API Secret', 
      flex: 1.5,
      minWidth: 250,
      cellClass: 'font-mono text-default-600'
    },
    { 
      headerName: 'Action', 
      flex: 1.2,
      minWidth: 220,
      cellRenderer: (params: any) => {
        const credential = params.data as ApiCredential;
        return (
          <div className="flex items-center gap-2">
            <NCButton
              size="sm"
              color={credential.signingEnabled ? "default" : "primary"}
              variant="flat"
              onPress={() => handleToggleSigning(credential.id)}
              startContent={
                credential.signingEnabled ? 
                  <ToggleRight className="w-4 h-4" /> : 
                  <ToggleLeft className="w-4 h-4" />
              }
            >
              {credential.signingEnabled ? 'Disable Signing' : 'Enable Signing'}
            </NCButton>
            <NCButton
              size="sm"
              color="danger"
              variant="flat"
              onPress={() => handleRemoveCredential(credential.id)}
              startContent={<X className="w-4 h-4" />}
            >
              Remove
            </NCButton>
          </div>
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

  const getRowId = useCallback((params: { data: ApiCredential }) => params.data.id, []);

  return (
    <div className="h-fit bg-transparent">
      <NCCard>
        <NCCardHeader>
          <div className="flex justify-between items-center w-full">
            <h3 className="text-lg font-semibold text-foreground">Credentials</h3>
            <NCButton
              onPress={handleGenerateCredentials}
              endContent={<FilePlus className="w-4 h-4" />}
              className="bg-lime-200 hover:bg-lime-300 text-gray-800 font-medium"
            >
              Add New Credential
            </NCButton>
          </div>
        </NCCardHeader>
        <NCCardBody>

          {isSaving && (
            <p className="text-primary mb-4">Saving Changes...</p>
          )}

          {/* Credentials AG-Grid */}
          <div className="h-80 w-full border border-divider rounded-lg overflow-hidden">
            <div className="ag-theme-quartz h-full w-full [&_.ag-row]:py-3 [&_.ag-cell]:flex [&_.ag-cell]:items-center">
              <AgGridReact<ApiCredential>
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
                      No API credentials configured. Click "Add New Credential" to get started.
                    </span>
                  </div>
                )}
              />
            </div>
          </div>
        </NCCardBody>
      </NCCard>

      {/* Modal for adding new credential */}
      <ApiCredentialModal
        isOpen={isModalOpen}
        onClose={() => setIsModalOpen(false)}
        onSave={handleSaveCredential}
      />
    </div>
  );
};