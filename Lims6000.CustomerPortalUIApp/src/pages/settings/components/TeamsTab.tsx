import React, { useState, useMemo } from "react";
import { AgGridReact } from "ag-grid-react";
import { ColDef } from "ag-grid-community";
import "ag-grid-community/styles/ag-grid.css";
import "ag-grid-community/styles/ag-theme-quartz.css";
import { NCButton, NCSwitch } from "../../../components/base";

interface TeamData {
  name: string;
  role: string;
  organization: string;
  orderEmailsEnabled: boolean;
}

export const TeamsTab: React.FC = () => {
  const [rowData, setRowData] = useState([
    {
      name: "Ohio Processing Plant",
      role: "Viewer",
      organization: "Lab",
      orderEmailsEnabled: true,
    },
    {
      name: "Michigan Cannabis Lab",
      role: "Admin", 
      organization: "Lab",
      orderEmailsEnabled: false,
    },
    {
      name: "California Testing Facility",
      role: "Editor",
      organization: "Lab", 
      orderEmailsEnabled: true,
    },
  ]);

  const ToggleCell = ({ data }: any) => {
    const handleToggle = () => {
      const updated = rowData.map((row) =>
        row.name === data.name
          ? { ...row, orderEmailsEnabled: !row.orderEmailsEnabled }
          : row
      );
      setRowData(updated);
    };

    return (
      <NCSwitch
        isSelected={data.orderEmailsEnabled}
        onValueChange={handleToggle}
        size="sm"
        classNames={{
          wrapper: "group-data-[selected=true]:bg-lime-200 dark:group-data-[selected=true]:bg-lime-300",
          thumb: "group-data-[selected=true]:bg-lime-600 dark:group-data-[selected=true]:bg-lime-700"
        }}
      />
    );
  };

  const ActionCell = () => {
    return (
      <NCButton 
        variant="flat" 
        color="danger" 
        size="sm"
        className="bg-danger-50 dark:bg-danger-900/20 text-danger dark:text-danger-400 hover:bg-danger-100 dark:hover:bg-danger-900/30"
      >
        ✕ Remove
      </NCButton>
    );
  };

  const columnDefs = useMemo<ColDef<TeamData>[]>(
    () => [
      { 
        headerName: "Name", 
        field: "name", 
        flex: 1,
        cellClass: "text-foreground"
      },
      { 
        headerName: "Role", 
        field: "role", 
        flex: 0.5, 
        cellClass: "font-semibold text-foreground"
      },
      { 
        headerName: "Organization", 
        field: "organization", 
        flex: 0.7,
        cellClass: "text-foreground"
      },
      {
        headerName: "Order emails enabled",
        field: "orderEmailsEnabled",
        flex: 0.8,
        cellRenderer: ToggleCell,
        sortable: false,
      },
      {
        headerName: "Action",
        flex: 0.5,
        cellRenderer: ActionCell,
        sortable: false,
        filter: false,
      },
    ],
    [rowData]
  );

  const gridOptions = {
    domLayout: 'autoHeight' as const,
    suppressRowHoverHighlight: false,
    rowHeight: 70,
    headerHeight: 40,
  };

  return (
    <div className="bg-content1 rounded-2xl shadow-sm border border-divider p-10">
      <div className="mb-6">
        <h2 className="text-xl font-semibold text-foreground mb-2">Teams</h2>
        <p className="text-default-500 text-sm">
          Manage your team memberships and notification preferences for each organization.
        </p>
      </div>
      
      <div className="ag-theme-quartz w-full rounded-xl border border-divider overflow-hidden [&_.ag-row]:pt-2 [&_.ag-cell]:flex [&_.ag-cell]:items-center [&_.ag-theme-quartz]:bg-content1 [&_.ag-header]:bg-content2 [&_.ag-row]:bg-content1 dark:[&_.ag-theme-quartz]:bg-content1 dark:[&_.ag-header]:bg-content2 dark:[&_.ag-row]:bg-content1">
        <AgGridReact<TeamData>
          rowData={rowData} 
          columnDefs={columnDefs}
          gridOptions={gridOptions}
          className="text-foreground [&_.ag-root-wrapper]:border-none [&_.ag-header-cell-text]:text-foreground [&_.ag-cell]:text-foreground"
        />
      </div>
      
      {rowData.length === 0 && (
        <div className="text-center py-12">
          <div className="text-4xl mb-4">👥</div>
          <h3 className="text-lg font-medium text-foreground mb-2">No teams yet</h3>
          <p className="text-default-500">You're not part of any teams. Wait for an invitation to join.</p>
        </div>
      )}
    </div>
  );
};