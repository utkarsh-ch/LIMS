import React, { useState, useMemo } from "react";
import { AgGridReact } from "ag-grid-react";
import { ColDef } from "ag-grid-community";
import "ag-grid-community/styles/ag-grid.css";
import "ag-grid-community/styles/ag-theme-quartz.css";
import { NCButton, NCPrimaryButton } from "../../../components/base";

interface InviteData {
  organization: string;
  role: string;
  invitedBy: {
    name: string;
    email: string;
    avatar: string;
  };
  dateReceived: string;
}

export const InvitesTab: React.FC = () => {
  const [rowData] = useState([
    {
      organization: "Ohio Processing Plant",
      role: "Viewer",
      invitedBy: {
        name: "Dennis Sullivan",
        email: "dennis@email.com",
        avatar: "https://i.pravatar.cc/40?img=3",
      },
      dateReceived: "5th Feb, 2024",
    },
    {
      organization: "Michigan Cannabis Lab",
      role: "Admin",
      invitedBy: {
        name: "Sarah Johnson",
        email: "sarah@michiganlab.com",
        avatar: "https://i.pravatar.cc/40?img=5",
      },
      dateReceived: "12th Jan, 2024",
    },
    {
      organization: "California Testing Facility",
      role: "Editor",
      invitedBy: {
        name: "Mike Chen",
        email: "mike.chen@catest.com",
        avatar: "https://i.pravatar.cc/40?img=7",
      },
      dateReceived: "28th Dec, 2023",
    },
  ]);

  const ActionCell = () => {
    return (
      <div className="flex items-center gap-2">
        <NCPrimaryButton 
          size="sm" 
          className="bg-lime-200 dark:bg-lime-300 text-gray-800 dark:text-gray-900 hover:bg-lime-300 dark:hover:bg-lime-400 border-lime-200 dark:border-lime-300"
        >
          ✓ Accept
        </NCPrimaryButton>
        <NCButton variant="bordered" size="sm" color="danger">
          ✕ Decline
        </NCButton>
      </div>
    );
  };

  const InvitedByCell = (props: any) => {
    const { name, email, avatar } = props.value;
    return (
      <div className="flex items-center gap-2">
        <img src={avatar} alt="avatar" className="w-8 h-8 rounded-full" />
        <div className="flex flex-col text-sm">
          <span className="font-medium text-foreground">{name}</span>
          <span className="text-default-500 text-xs">{email}</span>
        </div>
      </div>
    );
  };

  const columnDefs = useMemo<ColDef<InviteData>[]>(
    () => [
      { 
        headerName: "Organization", 
        field: "organization", 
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
        headerName: "Invited By",
        field: "invitedBy",
        flex: 1.2,
        cellRenderer: InvitedByCell,
      },
      { 
        headerName: "Date Received", 
        field: "dateReceived", 
        flex: 0.7,
        cellClass: "text-foreground"
      },
      {
        headerName: "Action",
        flex: 1,
        cellRenderer: ActionCell,
        sortable: false,
        filter: false,
      },
    ],
    []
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
        <h2 className="text-xl font-semibold text-foreground mb-2">Invites</h2>
        <p className="text-default-500 text-sm">
          Manage your pending invitations to join organizations. Accept invites to collaborate with teams or decline those you're not interested in.
        </p>
      </div>
      
      <div className="ag-theme-quartz w-full rounded-xl border border-divider overflow-hidden [&_.ag-row]:pt-2 [&_.ag-cell]:flex [&_.ag-cell]:items-center [&_.ag-theme-quartz]:bg-content1 [&_.ag-header]:bg-content2 [&_.ag-row]:bg-content1 dark:[&_.ag-theme-quartz]:bg-content1 dark:[&_.ag-header]:bg-content2 dark:[&_.ag-row]:bg-content1">
        <AgGridReact<InviteData>
          rowData={rowData} 
          columnDefs={columnDefs}
          gridOptions={gridOptions}
          className="text-foreground [&_.ag-root-wrapper]:border-none [&_.ag-header-cell-text]:text-foreground [&_.ag-cell]:text-foreground"
        />
      </div>
      
      {rowData.length === 0 && (
        <div className="text-center py-12">
          <div className="text-4xl mb-4">📬</div>
          <h3 className="text-lg font-medium text-foreground mb-2">No pending invites</h3>
          <p className="text-default-500">You don't have any pending team invitations at the moment.</p>
        </div>
      )}
    </div>
  );
};